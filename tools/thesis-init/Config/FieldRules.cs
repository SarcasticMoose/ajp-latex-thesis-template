using System.Text.RegularExpressions;

namespace ThesisInit.Config;

/// <summary>
/// Validation rules shared by the interactive prompts and the YAML loader.
/// Each rule returns an error message, or null when the value is valid.
/// </summary>
public static class FieldRules
{
    private static readonly string[] BibliographyStyles =
    {
        "numeric", "numeric-comp", "numeric-verbose", "alphabetic", "authoryear", "authortitle", "verbose",
    };

    private static readonly string[] BibliographySortings =
    {
        "nty", "nyt", "nyvt", "anyt", "anyvt", "ynt", "ydnt", "none",
    };

    // Letters, dots, hyphens and apostrophes; optional academic title such as "dr hab.".
    private static readonly Regex PersonName = new(@"^\p{L}[\p{L}.\-' ]*\p{L}$");

    // Two or more words, each starting with a letter (first name and last name).
    private static readonly Regex AuthorName = new(@"^\p{L}[\p{L}\-']*(\s+\p{L}[\p{L}\-']*)+$");

    private static readonly Regex Place = new(@"^\p{L}[\p{L}\- ]*\p{L}$");

    public static string? Required(string value, string label) =>
        string.IsNullOrWhiteSpace(value) ? $"{label} is required." : null;

    public static string? Title(string value)
    {
        var length = value.Trim().Length;
        if (length == 0)
        {
            return "Title is required.";
        }

        return length is < 3 or > 300 ? "Title must be 3 to 300 characters." : null;
    }

    public static string? Author(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "Author is required.";
        }

        return AuthorName.IsMatch(value.Trim())
            ? null
            : "Enter first and last name, e.g. Jan Kowalski (letters, hyphens and apostrophes only).";
    }

    public static string? Supervisor(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "Supervisor is required.";
        }

        var trimmed = value.Trim();
        return PersonName.IsMatch(trimmed) && trimmed.Contains(' ')
            ? null
            : "Enter the supervisor as on the title page, e.g. dr hab. Jan Kowalski.";
    }

    public static string? City(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "City is required.";
        }

        return Place.IsMatch(value.Trim()) ? null : "City may contain only letters, spaces and hyphens.";
    }

    /// <summary>Student ID (nr albumu): digits only.</summary>
    public static string? StudentId(string value) => Digits(value, 4, 10, "Student ID (nr albumu)");

    /// <summary>POL-on field of study code: digits only.</summary>
    public static string? PolonCode(string value) => Digits(value, 4, 10, "POL-on code");

    public static string? Digits(string value, int min, int max, string label)
    {
        var trimmed = value.Trim();
        if (trimmed.Length == 0)
        {
            return $"{label} is required.";
        }

        return Regex.IsMatch(trimmed, $@"^\d{{{min},{max}}}$")
            ? null
            : $"{label} must contain only digits (0-9), {min} to {max} of them.";
    }

    public static string? ThesisType(string value)
    {
        var key = value.Trim();
        if (ThesisTypes.Available.Contains(key, StringComparer.Ordinal))
        {
            return null;
        }

        return ThesisTypes.Labels.ContainsKey(key)
            ? "Engineering theses are not available yet. Use: master."
            : $"Type of thesis must be one of: {string.Join(", ", ThesisTypes.Available)}.";
    }

    public static string? OneOf(string value, IEnumerable<string> allowed, string label)
    {
        var options = allowed.ToArray();
        return options.Contains(value.Trim(), StringComparer.Ordinal)
            ? null
            : $"{label} must be one of: {string.Join(", ", options)}.";
    }

    public static string? BibliographyStyle(string value) =>
        OneOf(value, BibliographyStyles, "Bibliography style");

    public static string? BibliographySorting(string value) =>
        OneOf(value, BibliographySortings, "Bibliography sorting");

    public static string? Centimetres(double value, string label, double min, double max) =>
        value >= min && value <= max ? null : $"{label} must be between {min} and {max} cm.";

    public static string? PdfPath(string value) =>
        string.IsNullOrWhiteSpace(value) || value.Trim().EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
            ? null
            : "Logo must be a PDF file (.pdf).";
}
