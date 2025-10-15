using System.Text.RegularExpressions;

namespace MVCApp.Helper;

public static class StringHelpers
{
    public static string TruncateWords(this string? text, int wordLimit)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        if (wordLimit <= 0)
        {
            return string.Empty;
        }

        try
        {
            var cleanText = text.Trim();

            if (cleanText.Length > 100)
            {
                return string.Concat(cleanText.AsSpan(0, 100), "...");
            }

            var words = cleanText.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries);

            if (words.Length <= wordLimit)
            {
                return cleanText;
            }

            return string.Join(" ", words.Take(wordLimit)) + "...";
        }
        catch
        {
            var fallback = text ?? string.Empty;
            return fallback.Length > 100 ? string.Concat(fallback.AsSpan(0, 100), "...") : fallback;
        }
    }
}
