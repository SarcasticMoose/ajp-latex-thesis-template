namespace ThesisInit.Config;

/// <summary>
/// Thesis type switch. Keys are stored in thesis.yml; labels are printed on the title page.
/// Only <see cref="Master"/> is offered for now; <see cref="Engineer"/> is reserved until it is enabled.
/// </summary>
public static class ThesisTypes
{
    public const string Master = "master";
    public const string Engineer = "engineer";

    /// <summary>Fixed part of the title-page label; only the kind changes.</summary>
    public const string Prefix = "Praca dyplomowa";

    /// <summary>Kind of thesis, appended to <see cref="Prefix"/>.</summary>
    public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>
    {
        [Master] = "magisterska",
        [Engineer] = "inżynierska",
    };

    /// <summary>Keys the user can select now.</summary>
    public static readonly IReadOnlyList<string> Available = new[] { Master };

    public static string Label(string key) => $"{Prefix} {Labels[key]}";
}
