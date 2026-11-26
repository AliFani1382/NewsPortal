using System.Text.RegularExpressions;

namespace NewsPortal.Application.Common.Helpers;

/// <summary>
/// The single slug implementation of the project (news, categories, cities).
/// Keeps letters and digits of any script, normalizes Arabic variants of
/// Persian letters, and joins words with a single dash.
/// </summary>
public static class SlugHelper
{
    public static string GenerateSlug(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = text.Trim().ToLowerInvariant();

        text = NormalizePersianCharacters(text);

        text = Regex.Replace(text, @"[^\p{L}\p{Nd}\s-]", string.Empty);
        text = Regex.Replace(text, @"[\s-]+", "-");

        return text.Trim('-');
    }

    private static string NormalizePersianCharacters(string value)
    {
        return value
            .Replace('ي', 'ی')
            .Replace('ى', 'ی')
            .Replace('ك', 'ک')
            .Replace('ۀ', 'ه')
            .Replace('ة', 'ه');
    }
}
