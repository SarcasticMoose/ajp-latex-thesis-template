namespace ThesisInit.Config;

/// <summary>Data read from thesis.yml. Property names map to camelCase keys in YAML.</summary>
public sealed class ThesisConfig
{
    public ThesisInfo Thesis { get; set; } = new();
    public UniversityInfo University { get; set; } = new();
    public LayoutInfo Layout { get; set; } = new();
}

public sealed class ThesisInfo
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string StudentId { get; set; } = "";
    public string Major { get; set; } = "";
    /// <summary>Key from <see cref="StudyModes"/>, e.g. "full-time".</summary>
    public string StudyMode { get; set; } = StudyModes.FullTime;
    public string PolonCode { get; set; } = "";
    /// <summary>Key from <see cref="ThesisTypes"/>, e.g. "master".</summary>
    public string Type { get; set; } = ThesisTypes.Master;
    public string Supervisor { get; set; } = "";
}

/// <summary>University name, faculty and city are fixed in the template's definitions.tex.</summary>
public sealed class UniversityInfo
{
    /// <summary>Optional path to a PDF logo, relative to the thesis root. Empty means keep the current logo.</summary>
    public string Logo { get; set; } = "";
}

public sealed class LayoutInfo
{
    public MarginsInfo Margins { get; set; } = new();
    public double ParagraphIndentCm { get; set; } = 0.75;
    public string BibliographyStyle { get; set; } = "numeric-comp";
    public string BibliographySorting { get; set; } = "nyt";
}

public sealed class MarginsInfo
{
    public double Inner { get; set; } = 3.5;
    public double Outer { get; set; } = 2.5;
    public double Top { get; set; } = 2.5;
    public double Bottom { get; set; } = 2.5;
}
