using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ThesisInit.Config;

public static class ConfigLoader
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    private static readonly ISerializer Serializer = new SerializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    /// <summary>Commented starting file written by <c>thesis-init init</c>.</summary>
    public const string SampleYaml = """
        # thesis.yml - data for the thesis template.
        # Run `thesis-init apply` to write these values into definitions.tex and configuration.tex.

        thesis:
          title: "Title of your thesis"
          author: "First Last"
          studentId: "00000"
          major: "Field of study, full-time"
          polonCode: "00000"
          type: master                # master (available); engineer is not supported yet
          supervisor: "dr hab. First Last"
          city: "City"

        university:
          name: "University name"
          faculty: "Faculty name"
          logo: ""                  # optional path to a PDF logo; empty keeps the current logo

        layout:
          margins:                  # in centimetres
            inner: 3.5
            outer: 2.5
            top: 2.5
            bottom: 2.5
          paragraphIndentCm: 0.75
          bibliographyStyle: numeric-comp
          bibliographySorting: nyt
        """;

    public static ThesisConfig Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Configuration file not found: {path}. Run 'thesis-init init' first.", path);
        }

        var config = Deserializer.Deserialize<ThesisConfig?>(File.ReadAllText(path)) ?? new ThesisConfig();

        var problems = Validate(config);
        if (problems.Count > 0)
        {
            throw new InvalidDataException("Invalid configuration:\n- " + string.Join("\n- ", problems));
        }

        return config;
    }

    public static string Serialize(ThesisConfig config) => Serializer.Serialize(config);

    public static IReadOnlyList<string> Validate(ThesisConfig c)
    {
        var rules = new (string Key, string? Error)[]
        {
            ("thesis.title", FieldRules.Title(c.Thesis.Title)),
            ("thesis.author", FieldRules.Author(c.Thesis.Author)),
            ("thesis.studentId", FieldRules.StudentId(c.Thesis.StudentId)),
            ("thesis.major", FieldRules.Required(c.Thesis.Major, "Field of study")),
            ("thesis.polonCode", FieldRules.PolonCode(c.Thesis.PolonCode)),
            ("thesis.type", FieldRules.ThesisType(c.Thesis.Type)),
            ("thesis.supervisor", FieldRules.Supervisor(c.Thesis.Supervisor)),
            ("thesis.city", FieldRules.City(c.Thesis.City)),
            ("university.name", FieldRules.Required(c.University.Name, "University name")),
            ("university.faculty", FieldRules.Required(c.University.Faculty, "Faculty name")),
            ("university.logo", FieldRules.PdfPath(c.University.Logo)),
            ("layout.bibliographyStyle", FieldRules.BibliographyStyle(c.Layout.BibliographyStyle)),
            ("layout.bibliographySorting", FieldRules.BibliographySorting(c.Layout.BibliographySorting)),
            ("layout.margins.inner", FieldRules.Centimetres(c.Layout.Margins.Inner, "Inner margin", 1, 10)),
            ("layout.margins.outer", FieldRules.Centimetres(c.Layout.Margins.Outer, "Outer margin", 1, 10)),
            ("layout.margins.top", FieldRules.Centimetres(c.Layout.Margins.Top, "Top margin", 1, 10)),
            ("layout.margins.bottom", FieldRules.Centimetres(c.Layout.Margins.Bottom, "Bottom margin", 1, 10)),
            ("layout.paragraphIndentCm", FieldRules.Centimetres(c.Layout.ParagraphIndentCm, "Paragraph indent", 0, 3)),
        };

        return rules
            .Where(rule => rule.Error is not null)
            .Select(rule => $"{rule.Key}: {rule.Error}")
            .ToList();
    }
}
