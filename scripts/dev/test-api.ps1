# Test de capăt la capăt pentru API, pe o bază locală.
# Pornește API-ul (cd Api; dotnet run --launch-profile http), apoi:
#   powershell -File scripts\dev\test-api.ps1 [-BaseUrl http://localhost:5080] [-User admin] [-Password admin]
# Scriptul creează și modifică articole de test (titluri care încep cu „Test API”).
param(
    [string]$BaseUrl = 'http://localhost:5080',
    [string]$User = 'admin',
    [string]$Password = 'admin'
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Net.Http
$client = New-Object System.Net.Http.HttpClient
$script:failures = 0
$script:passes = 0

function Invoke-Api {
    param([string]$Method, [string]$Path, $Body = $null, [string]$Token = $null, [hashtable]$Form = $null)
    $req = New-Object System.Net.Http.HttpRequestMessage ([System.Net.Http.HttpMethod]::new($Method)), ($BaseUrl + $Path)
    if ($Token) { $req.Headers.Authorization = New-Object System.Net.Http.Headers.AuthenticationHeaderValue 'Bearer', $Token }
    if ($Form) {
        $pairs = New-Object 'System.Collections.Generic.List[System.Collections.Generic.KeyValuePair[string,string]]'
        foreach ($k in $Form.Keys) { $pairs.Add((New-Object 'System.Collections.Generic.KeyValuePair[string,string]' $k, $Form[$k])) }
        $req.Content = New-Object System.Net.Http.FormUrlEncodedContent (, $pairs)
    } elseif ($null -ne $Body) {
        $json = $Body | ConvertTo-Json -Depth 6
        $req.Content = New-Object System.Net.Http.StringContent $json, ([Text.Encoding]::UTF8), 'application/json'
    }
    $res = $client.SendAsync($req).GetAwaiter().GetResult()
    $text = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult()
    $data = $null
    if ($text) { try { $data = $text | ConvertFrom-Json } catch { $data = $text } }
    [pscustomobject]@{ Status = [int]$res.StatusCode; Data = $data; Text = $text }
}

function Check([string]$Name, [bool]$Condition, [string]$Detail = '') {
    if ($Condition) { $script:passes++; Write-Host "  OK   $Name" -ForegroundColor Green }
    else { $script:failures++; Write-Host "  FAIL $Name $Detail" -ForegroundColor Red }
}

Write-Host "Public"
$r = Invoke-Api GET '/api/blog/categories'
Check 'categorii: 200' ($r.Status -eq 200)
$dez = $r.Data | Where-Object { $_.slug -eq 'dezvoltare' }
Check 'categorii: Dezvoltare are 5 subcategorii' ($dez -and @($dez.children).Count -eq 5)
Check 'categorii: Recomandări Firme e ascunsă' (-not ($r.Data | Where-Object { $_.slug -eq 'firme' }))
$mamaId = ($dez.children | Where-Object { $_.slug -eq 'mama-si-bebe' }).id

$r = Invoke-Api GET '/api/blog/categories/dezvoltare'
Check 'categoria dezvoltare: 200 cu subcategorii' ($r.Status -eq 200 -and @($r.Data.children).Count -eq 5)
$r = Invoke-Api GET '/api/blog/categories/mama-si-bebe'
Check 'subcategoria mama-si-bebe: părinte dezvoltare' ($r.Status -eq 200 -and $r.Data.parentSlug -eq 'dezvoltare')
Check 'categorie inexistentă: 404' ((Invoke-Api GET '/api/blog/categories/nu-exista').Status -eq 404)
Check 'categorie inactivă (firme): 404' ((Invoke-Api GET '/api/blog/categories/firme').Status -eq 404)

$r = Invoke-Api GET '/api/blog/articles?category=dezvoltare&sort=recent&take=5'
Check 'articole recente: 200' ($r.Status -eq 200)
Check 'articole: au total' ($null -ne $r.Data.total)
$r = Invoke-Api GET '/api/blog/articles?category=mama-si-bebe&sort=popular&skip=0&take=100'
Check 'take peste limită se limitează (<=50)' ($r.Status -eq 200 -and @($r.Data.items).Count -le 50)
Check 'articole din categorie inexistentă: 404' ((Invoke-Api GET '/api/blog/articles?category=nu-exista').Status -eq 404)
Check 'articol inexistent: 404' ((Invoke-Api GET '/api/blog/articles/nu-exista').Status -eq 404)
Check 'view pentru Id inexistent: 404' ((Invoke-Api POST ("/api/blog/articles/" + [guid]::NewGuid() + "/view")).Status -eq 404)

Write-Host "Securitate admin"
Check 'admin fără token: 401' ((Invoke-Api GET '/api/blog/admin/articles').Status -eq 401)
Check 'creare fără token: 401' ((Invoke-Api POST '/api/blog/admin/articles' @{ title = 'x' }).Status -eq 401)
Check 'token fals: 401' ((Invoke-Api GET '/api/blog/admin/articles' -Token 'abc.def.ghi').Status -eq 401)
Check 'login greșit: 401' ((Invoke-Api POST '/api/user/login' -Form @{ UserName = $User; Password = 'parola-gresita' }).Status -eq 401)
Check 'login gol: 400/401' ((Invoke-Api POST '/api/user/login' -Form @{ UserName = ''; Password = '' }).Status -in 400, 401)

$r = Invoke-Api POST '/api/user/login' -Form @{ UserName = $User; Password = $Password }
Check 'login corect: 200 + token + isAdmin' ($r.Status -eq 200 -and $r.Data.jwtToken -and $r.Data.isAdmin)
$token = $r.Data.jwtToken
if (-not $token) { Write-Host "Fără token, opresc."; exit 1 }

Write-Host "Flux admin"
$stamp = Get-Date -Format 'HHmmss'
$draft = @{
    title = "Test API ciornă $stamp"; description = 'Rezumat de test.'; content = ''; author = 'Echipa Autenticul'
    categoryId = $mamaId; isPublished = $false
}
$r = Invoke-Api POST '/api/blog/admin/articles' $draft $token
Check 'creare ciornă: 201' ($r.Status -eq 201) $r.Text
$draftId = $r.Data.id
Check 'slug generat fără diacritice' ($r.Data.slug -eq "test-api-ciorna-$stamp") $r.Data.slug
Check 'ciorna nu are dată de publicare' ($null -eq $r.Data.publishedDate)
Check 'ciorna nu apare public' ((Invoke-Api GET "/api/blog/articles/$($r.Data.slug)").Status -eq 404)

$bad = $draft.Clone(); $bad.isPublished = $true
$r = Invoke-Api POST '/api/blog/admin/articles' $bad $token
Check 'publicare fără conținut și surse: 400' ($r.Status -eq 400 -and @($r.Data.errors).Count -ge 2) $r.Text

$bad = $draft.Clone(); $bad.title = ''; $bad.description = ''
Check 'fără titlu/rezumat: 400' ((Invoke-Api POST '/api/blog/admin/articles' $bad $token).Status -eq 400)
$bad = $draft.Clone(); $bad.slug = 'Slug Invalid!'
Check 'slug invalid: 400' ((Invoke-Api POST '/api/blog/admin/articles' $bad $token).Status -eq 400)
$bad = $draft.Clone(); $bad.categoryId = (Invoke-Api GET '/api/blog/categories').Data[0].id
Check 'categorie principală (nu subcategorie): 400' ((Invoke-Api POST '/api/blog/admin/articles' $bad $token).Status -eq 400)
$bad = $draft.Clone(); $bad.slug = "test-api-ciorna-$stamp"
Check 'slug duplicat: 400' ((Invoke-Api POST '/api/blog/admin/articles' $bad $token).Status -eq 400)

$pub = @{
    title = "Test API publicat $stamp"; description = 'Rezumat.'; author = 'Echipa Autenticul'; reviewedBy = 'Specialist de test'
    content = "## Titlu`n`nUn paragraf de test."; sources = "Sursa 1`r`n`r`nSursa 2  "; tags = @('test', ' test ', '')
    categoryId = $mamaId; isPublished = $true
}
$r = Invoke-Api PUT "/api/blog/admin/articles/$draftId" $pub $token
Check 'editare + publicare: 200' ($r.Status -eq 200) $r.Text
Check 'publicare: are dată' ($null -ne $r.Data.publishedDate)
Check 'surse normalizate (2 linii)' ($r.Data.sources -eq "Sursa 1`nSursa 2") $r.Data.sources
Check 'etichete curățate (1)' (@($r.Data.tags).Count -eq 1)
$slug = $r.Data.slug
$firstPublished = $r.Data.publishedDate

$r = Invoke-Api GET "/api/blog/articles/$slug"
Check 'articol publicat vizibil public' ($r.Status -eq 200 -and $r.Data.category.parentSlug -eq 'dezvoltare' -and @($r.Data.sources).Count -eq 2)
$views = $r.Data.viewCount
Check 'contor citiri: 204' ((Invoke-Api POST "/api/blog/articles/$draftId/view").Status -eq 204)
Check 'contor citiri crește' ((Invoke-Api GET "/api/blog/articles/$slug").Data.viewCount -eq $views + 1)

$pub.isPublished = $false
$r = Invoke-Api PUT "/api/blog/admin/articles/$draftId" $pub $token
Check 'retragere la ciornă: dispare public' ($r.Status -eq 200 -and (Invoke-Api GET "/api/blog/articles/$slug").Status -eq 404)
Check 'contor citiri pe ciornă: 404' ((Invoke-Api POST "/api/blog/articles/$draftId/view").Status -eq 404)
$r = Invoke-Api GET '/api/blog/admin/articles' -Token $token
Check 'listă admin include ciornele' ($r.Status -eq 200 -and @($r.Data | Where-Object { -not $_.isPublished }).Count -ge 1)
$pub.isPublished = $true
$r = Invoke-Api PUT "/api/blog/admin/articles/$draftId" $pub $token
Check 'republicare păstrează prima dată' ($r.Data.publishedDate -eq $firstPublished)

Check 'articol admin după Id' ((Invoke-Api GET "/api/blog/admin/articles/$draftId" -Token $token).Status -eq 200)
Check 'articol admin inexistent: 404' ((Invoke-Api GET ("/api/blog/admin/articles/" + [guid]::NewGuid()) -Token $token).Status -eq 404)
Check 'PUT pe Id inexistent: 404' ((Invoke-Api PUT ("/api/blog/admin/articles/" + [guid]::NewGuid()) $pub $token).Status -eq 404)

Check 'filtru după etichetă necunoscută: 0' ((Invoke-Api GET '/api/blog/articles?category=mama-si-bebe&tag=nu-exista-eticheta').Data.total -eq 0)

# Curățenie: articolele de test nu rămân în baza locală (doar LocalDB, niciodată pe un server).
if (Get-Command sqlcmd -ErrorAction SilentlyContinue) {
    sqlcmd -S '(localdb)\MSSQLLocalDB' -E -d AutenticulDev -b -I -Q "DELETE FROM Articles WHERE Title LIKE N'Test API %'" | Out-Null
}

Write-Host ""
Write-Host "Trecute: $script:passes, picate: $script:failures"
if ($script:failures -gt 0) { exit 1 }
