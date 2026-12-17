using System.Globalization;
using System.Text;

namespace Autenticul.Gaming.Application.Common
{
    public static class SlugHelper
    {
        public const int MaxLength = 120;

        /// <summary>
        /// Transformă un text în slug pentru URL: litere mici, fără diacritice, cuvinte despărțite prin cratimă.
        /// Ex: „Primele 40 de zile după naștere” → „primele-40-de-zile-dupa-nastere”.
        /// </summary>
        public static string Generate(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var normalized = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);
            var lastWasDash = true; // nu începem cu cratimă

            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                {
                    continue; // diacriticele, după descompunere
                }

                if (c is >= 'a' and <= 'z' or >= '0' and <= '9')
                {
                    builder.Append(c);
                    lastWasDash = false;
                }
                else if (!lastWasDash)
                {
                    builder.Append('-');
                    lastWasDash = true;
                }
            }

            var slug = builder.ToString().Trim('-');
            if (slug.Length > MaxLength)
            {
                slug = slug[..MaxLength].Trim('-');
            }

            return slug;
        }

        /// <summary>Un slug valid are doar litere mici, cifre și cratime simple între ele.</summary>
        public static bool IsValid(string? slug)
        {
            return !string.IsNullOrEmpty(slug) && slug.Length <= MaxLength && slug == Generate(slug);
        }

        /// <summary>Timp estimat de citire, la aproximativ 200 de cuvinte pe minut. Minimum 1.</summary>
        public static int EstimateReadingMinutes(string? content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return 1;
            }

            var words = content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
            return Math.Max(1, (int)Math.Round(words / 200.0, MidpointRounding.AwayFromZero));
        }
    }
}
