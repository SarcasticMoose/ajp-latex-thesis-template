namespace ThesisInit.Config;

/// <summary>Study mode switch. Keys are stored in thesis.yml; labels are printed on the title page.</summary>
public static class StudyModes
{
    public const string FullTime = "full-time";
    public const string PartTime = "part-time";

    public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>
    {
        [FullTime] = "studia stacjonarne",
        [PartTime] = "studia niestacjonarne",
    };

    public static IReadOnlyList<string> Available => Labels.Keys.ToList();

    public static string Label(string key) => Labels[key];
}
