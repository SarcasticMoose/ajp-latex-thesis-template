using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ThesisInit.Config;

namespace ThesisInit.Latex;

/// <summary>
/// Rewrites the known lines of definitions.tex and configuration.tex.
/// Every pattern must match exactly once, so an edited template fails loudly instead of being corrupted.
/// Applying the same config twice gives the same result.
/// </summary>
public static class TexPatcher
{
    private const RegexOptions Options = RegexOptions.Multiline;

    public static string Escape(string value)
    {
        var sb = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            sb.Append(ch switch
            {
                '&' => @"\&",
                '%' => @"\%",
                '$' => @"\$",
                '#' => @"\#",
                '_' => @"\_",
                '{' => @"\{",
                '}' => @"\}",
                '~' => @"\textasciitilde{}",
                '^' => @"\textasciicircum{}",
                _ => ch.ToString(),
            });
        }

        // A line break in the config becomes a LaTeX line break (used for multi-line university names).
        return sb.ToString().Replace("\n", @" \\ ");
    }

    public static string PatchDefinitions(string text, ThesisConfig c)
    {
        text = SetMacro(text, "AutoTitle", Escape(c.Thesis.Title));
        text = SetMacro(text, "AutoAuthor", Escape(c.Thesis.Author));
        text = SetMacro(text, "AutoCollegeName", Escape(c.University.Name));
        text = SetMacro(text, "AutoDepartment", Escape(c.University.Faculty));
        text = SetMacro(text, "AutoNrAlbumuWartosc", Escape(c.Thesis.StudentId));
        text = SetMacro(text, "AutoPolonCode", Escape(c.Thesis.PolonCode));
        text = SetMacro(text, "AutoMajorName", Escape(c.Thesis.Major));
        text = SetMacro(text, "AutoThesisType", Escape(ThesisTypes.Label(c.Thesis.Type.Trim())));
        text = SetMacro(text, "AutoThesisSupervisor", Escape(c.Thesis.Supervisor));
        text = SetMacro(text, "AutoCity", Escape(c.Thesis.City));
        return text;
    }

    public static string PatchConfiguration(string text, ThesisConfig c)
    {
        var m = c.Layout.Margins;

        text = ReplaceOnce(
            text,
            @"^% Margins \(.*\)$",
            _ => "% Margins (set from thesis.yml by thesis-init)",
            "margins comment");

        text = ReplaceOnce(
            text,
            @"^\\usepackage\[inner=[^\]]*\]\{geometry\}$",
            _ => $"\\usepackage[inner={Num(m.Inner)}cm,outer={Num(m.Outer)}cm,top={Num(m.Top)}cm,bottom={Num(m.Bottom)}cm]{{geometry}}",
            "geometry");

        text = ReplaceOnce(
            text,
            @"^\\setlength\{\\parindent\}\{[^}]*\}$",
            _ => $"\\setlength{{\\parindent}}{{{Num(c.Layout.ParagraphIndentCm)}cm}}",
            "paragraph indent");

        text = ReplaceOnce(
            text,
            @"^\\usepackage\[backend=biber, style=[^,]*, sorting=[^,]*, language=polish\]\{biblatex\}$",
            _ => $"\\usepackage[backend=biber, style={c.Layout.BibliographyStyle}, sorting={c.Layout.BibliographySorting}, language=polish]{{biblatex}}",
            "biblatex");

        return text;
    }

    private static string SetMacro(string text, string name, string value)
    {
        var pattern = $@"^\\newcommand\{{\\{Regex.Escape(name)}\}}\{{.*\}}$";
        return ReplaceOnce(text, pattern, _ => $"\\newcommand{{\\{name}}}{{{value}}}", $"macro {name}");
    }

    private static string ReplaceOnce(string text, string pattern, MatchEvaluator evaluator, string description)
    {
        var count = Regex.Matches(text, pattern, Options).Count;
        if (count != 1)
        {
            throw new InvalidOperationException(
                $"Expected exactly one line for {description} in the template, found {count}.");
        }

        return Regex.Replace(text, pattern, evaluator, Options);
    }

    private static string Num(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
