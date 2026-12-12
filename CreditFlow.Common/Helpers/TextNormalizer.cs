using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace CreditFlow.Common.Helpers
{
    public static class TextNormalizer
    {
        public static string NormalizeName(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var clean = string.Join(" ", input.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(clean.ToLower());
        }

        public static string NormalizeDocument(string document)
        {
            if (string.IsNullOrWhiteSpace(document)) return string.Empty;
            return new string(document.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        }

        public static bool EqualsNormalized(string a, string b)
        {
            return string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
