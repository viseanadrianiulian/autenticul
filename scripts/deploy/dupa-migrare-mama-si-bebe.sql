-- Rulezi o singură dată pe baza de producție, DUPĂ migrare-dezvoltare-v1.sql (și după backup).
-- Pune adresele curate, imaginile noi, etapa (eticheta) și timpul de citire pentru cele 42 de articole din Mama și Bebe,
-- identificate după Id (Id-urile sunt aceleași ca pe vechiul site).
-- Imaginile sunt în frontend: public/images/articole/{slug}.webp.
-- Dacă nu găsește exact 42 de articole, nu schimbă nimic.
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;

DECLARE @Nou TABLE (Id uniqueidentifier PRIMARY KEY, Slug nvarchar(120) NOT NULL, ImagePath nvarchar(500) NOT NULL, Tags nvarchar(max) NOT NULL, ReadingMinutes int NOT NULL);
INSERT INTO @Nou (Id, Slug, ImagePath, Tags, ReadingMinutes) VALUES
  ('99965107-13c3-4de2-530e-08ddb55b5537', N'adaptarea-acasa-cu-nou-nascutul', N'/images/articole/adaptarea-acasa-cu-nou-nascutul.webp', N'["Nou-născut"]', 1),
  ('843fd136-945f-4b34-52f8-08ddb55b5537', N'alimentatia-in-primul-trimestru', N'/images/articole/alimentatia-in-primul-trimestru.webp', N'["Trimestrul 1"]', 2),
  ('8ed1dcc7-6878-4440-5303-08ddb55b5537', N'bucurii-din-trimestrul-2', N'/images/articole/bucurii-din-trimestrul-2.webp', N'["Trimestrul 2"]', 3),
  ('99ed8bdb-681c-45ec-52fd-08ddb55b5537', N'ce-investigatii-se-fac-in-semestrul-2', N'/images/articole/ce-investigatii-se-fac-in-semestrul-2.webp', N'["Trimestrul 2"]', 1),
  ('c258c102-79fc-4016-52ff-08ddb55b5537', N'ce-schimbari-traieste-mama-in-trimestrul-2', N'/images/articole/ce-schimbari-traieste-mama-in-trimestrul-2.webp', N'["Trimestrul 2"]', 1),
  ('8afd4445-2e52-4b07-52ef-08ddb55b5537', N'conceperea-copilului', N'/images/articole/conceperea-copilului.webp', N'["Înainte de sarcină"]', 1),
  ('13427881-937c-4940-52f5-08ddb55b5537', N'confirmarea-sarcinii-si-prima-programare-medicala', N'/images/articole/confirmarea-sarcinii-si-prima-programare-medicala.webp', N'["Trimestrul 1"]', 1),
  ('a3ce448f-256d-44e9-52fe-08ddb55b5537', N'cum-se-dezvolta-bebelusul-in-saptamanile-13-17', N'/images/articole/cum-se-dezvolta-bebelusul-in-saptamanile-13-17.webp', N'["Trimestrul 2"]', 1),
  ('030e82b1-c199-4900-52f6-08ddb55b5537', N'cum-se-schimba-corpul-tau-in-primul-trimestru', N'/images/articole/cum-se-schimba-corpul-tau-in-primul-trimestru.webp', N'["Trimestrul 1"]', 2),
  ('36fb2230-ee54-4d8e-52f1-08ddb55b5537', N'educatie-si-informare', N'/images/articole/educatie-si-informare.webp', N'["Înainte de sarcină"]', 2),
  ('ec66ec46-7299-43df-5313-08ddb55b5537', N'emotiile-mamei-in-primele-saptamani', N'/images/articole/emotiile-mamei-in-primele-saptamani.webp', N'["Nou-născut"]', 1),
  ('129f443b-bbe9-4c3f-52fa-08ddb55b5537', N'emotiile-sarcinii-de-la-bucurie-la-teama', N'/images/articole/emotiile-sarcinii-de-la-bucurie-la-teama.webp', N'["Trimestrul 1"]', 2),
  ('c651ce46-7041-43cf-52f0-08ddb55b5537', N'fereastra-fertila', N'/images/articole/fereastra-fertila.webp', N'["Înainte de sarcină"]', 1),
  ('57008311-567a-4c97-52f9-08ddb55b5537', N'fundatia-unei-sarcini-sanatoase', N'/images/articole/fundatia-unei-sarcini-sanatoase.webp', N'["Trimestrul 1"]', 1),
  ('2c01be59-87eb-4c8b-52ed-08ddb55b5537', N'ganduri-si-planificare', N'/images/articole/ganduri-si-planificare.webp', N'["Înainte de sarcină"]', 2),
  ('c3266761-d761-4e22-f508-08ddb4fa58fa', N'ghid-viitori-parinti', N'/images/articole/ghid-viitori-parinti.webp', N'["Înainte de sarcină"]', 2),
  ('3941112d-fc62-4ab5-530f-08ddb55b5537', N'hranirea-nou-nascutului', N'/images/articole/hranirea-nou-nascutului.webp', N'["Nou-născut"]', 1),
  ('c0b765b5-8c1c-4f4c-5311-08ddb55b5537', N'ingrijirea-nou-nascutului', N'/images/articole/ingrijirea-nou-nascutului.webp', N'["Nou-născut"]', 2),
  ('aa1bd0b7-4dbb-4d11-5306-08ddb55b5537', N'investigatii-importante-in-trimestrul-3', N'/images/articole/investigatii-importante-in-trimestrul-3.webp', N'["Trimestrul 3"]', 2),
  ('f2e35def-aa07-45e4-52fb-08ddb55b5537', N'mituri-si-adevaruri-despre-sarcina', N'/images/articole/mituri-si-adevaruri-despre-sarcina.webp', N'["Trimestrul 1"]', 1),
  ('292824eb-d5f2-46d2-5304-08ddb55b5537', N'mituri-si-adevaruri-despre-sarcina-2', N'/images/articole/mituri-si-adevaruri-despre-sarcina-2.webp', N'["Trimestrul 2"]', 2),
  ('83798aab-9810-4141-530d-08ddb55b5537', N'nou-nascutul-inceputul-lumii-in-3-kilograme', N'/images/articole/nou-nascutul-inceputul-lumii-in-3-kilograme.webp', N'["Nou-născut"]', 1),
  ('3c2fc5d7-5b3b-4ece-5302-08ddb55b5537', N'organizare-si-planificare-in-trimestrul-2', N'/images/articole/organizare-si-planificare-in-trimestrul-2.webp', N'["Trimestrul 2"]', 2),
  ('8cbe25e2-aff4-434c-5312-08ddb55b5537', N'plansul-si-colicile', N'/images/articole/plansul-si-colicile.webp', N'["Nou-născut"]', 2),
  ('b4670a47-5153-49d6-530b-08ddb55b5537', N'planul-de-nastere', N'/images/articole/planul-de-nastere.webp', N'["Trimestrul 3"]', 1),
  ('ca6a285c-023c-4782-5307-08ddb55b5537', N'pozitia-bebelusului-in-trimestrul-3', N'/images/articole/pozitia-bebelusului-in-trimestrul-3.webp', N'["Trimestrul 3"]', 1),
  ('6feecbe3-add4-45ea-5308-08ddb55b5537', N'pregatirea-pentru-nastere', N'/images/articole/pregatirea-pentru-nastere.webp', N'["Trimestrul 3"]', 1),
  ('1876f66f-f483-4f37-52f2-08ddb55b5537', N'pregatirea-psihologica', N'/images/articole/pregatirea-psihologica.webp', N'["Înainte de sarcină"]', 2),
  ('8e074cff-2ac0-4b55-52ee-08ddb55b5537', N'pregatiri-inainte-de-conceptie', N'/images/articole/pregatiri-inainte-de-conceptie.webp', N'["Înainte de sarcină"]', 1),
  ('d245b050-b553-4ea7-5315-08ddb55b5537', N'primele-controale-medicale', N'/images/articole/primele-controale-medicale.webp', N'["Nou-născut"]', 2),
  ('1f30ae4f-bfbd-4fb9-52f4-08ddb55b5537', N'primele-semne-ale-sarcinii', N'/images/articole/primele-semne-ale-sarcinii.webp', N'["Trimestrul 1"]', 1),
  ('b2a42ec0-fddd-490f-530a-08ddb55b5537', N'relatia-cu-partenerul-in-finalul-sarcinii', N'/images/articole/relatia-cu-partenerul-in-finalul-sarcinii.webp', N'["Trimestrul 3"]', 1),
  ('40483882-56ec-4d92-52fc-08ddb55b5537', N'respiram-adanc-incepem-sa-ne-bucuram', N'/images/articole/respiram-adanc-incepem-sa-ne-bucuram.webp', N'["Trimestrul 2"]', 1),
  ('99e3c766-bd97-49ce-5309-08ddb55b5537', N'semnele-travaliului', N'/images/articole/semnele-travaliului.webp', N'["Trimestrul 3"]', 2),
  ('fca73552-e5f8-41e5-5310-08ddb55b5537', N'somnul-nou-nascutului', N'/images/articole/somnul-nou-nascutului.webp', N'["Nou-născut"]', 2),
  ('b8207aa0-81e7-4a72-52f7-08ddb55b5537', N'sprijinul-partenerului', N'/images/articole/sprijinul-partenerului.webp', N'["Trimestrul 1"]', 2),
  ('25e05490-ad1c-494d-5300-08ddb55b5537', N'sprijinul-partenerului-in-trimestrul-2', N'/images/articole/sprijinul-partenerului-in-trimestrul-2.webp', N'["Trimestrul 2"]', 1),
  ('22f177f6-6d9b-4d29-5301-08ddb55b5537', N'stil-de-viata-in-trimestrul-2', N'/images/articole/stil-de-viata-in-trimestrul-2.webp', N'["Trimestrul 2"]', 1),
  ('1f4be0a2-cad3-4b4a-5314-08ddb55b5537', N'taticul-de-nou-nascut', N'/images/articole/taticul-de-nou-nascut.webp', N'["Nou-născut"]', 1),
  ('8f6748d7-f6fe-44c0-52f3-08ddb55b5537', N'trimestrul-1-inceputul-unei-calatorii-incredibile', N'/images/articole/trimestrul-1-inceputul-unei-calatorii-incredibile.webp', N'["Trimestrul 1"]', 2),
  ('67aa6e47-18a0-43aa-5305-08ddb55b5537', N'trimestrul-3-pregatirea-cea-mare-incepe', N'/images/articole/trimestrul-3-pregatirea-cea-mare-incepe.webp', N'["Trimestrul 3"]', 1),
  ('ad5d82c1-c306-493c-530c-08ddb55b5537', N'ultimele-saptamani', N'/images/articole/ultimele-saptamani.webp', N'["Trimestrul 3"]', 1);

DECLARE @Gasite int = (SELECT COUNT(*) FROM Articles a JOIN @Nou n ON n.Id = a.Id);
IF @Gasite <> 42
BEGIN
  ROLLBACK TRANSACTION;
  RAISERROR(N'Am găsit %d din 42 de articole. Nu am schimbat nimic.', 16, 1, @Gasite);
  RETURN;
END

-- Întâi adresele temporare, ca să nu se ciocnească cu indexul unic pe Slug.
UPDATE a SET a.Slug = N'tmp-' + LOWER(LEFT(CONVERT(nvarchar(36), a.Id), 8)) + N'-' + LEFT(a.Slug, 100)
FROM Articles a JOIN @Nou n ON n.Id = a.Id WHERE a.Slug <> n.Slug;

UPDATE a SET a.Slug = n.Slug, a.ImagePath = n.ImagePath, a.Tags = n.Tags, a.ReadingMinutes = n.ReadingMinutes
FROM Articles a JOIN @Nou n ON n.Id = a.Id;

COMMIT TRANSACTION;
PRINT N'Gata: 42 de articole au adresa, imaginea, etapa și timpul de citire noi.';