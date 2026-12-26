using System.Text;
using Spectre.Console;
using Spectre.Console.Cli;
using ThesisInit.Config;

namespace ThesisInit.Commands;

public sealed class InitSettings : CommandSettings
{
    [CommandOption("-f|--file <PATH>")]
    public string File { get; set; } = "thesis.yml";

    [CommandOption("-s|--sample")]
    public bool Sample { get; set; }

    [CommandOption("--force")]
    public bool Force { get; set; }

    /// <summary>Run apply right after writing the file.</summary>
    [CommandOption("-a|--apply")]
    public bool Apply { get; set; }

    /// <summary>Used with --apply; see <see cref="ApplySettings.Template"/>.</summary>
    [CommandOption("-t|--template <DIR>")]
    public string? Template { get; set; }

    /// <summary>Used with --apply.</summary>
    [CommandOption("-o|--output <DIR>")]
    public string Output { get; set; } = "output";
}

/// <summary>University data offered as prompt defaults. Name, faculty and city are fixed in the template.</summary>
public static class UniversityDefaults
{
    /// <summary>Logo shipped with the template; resolved relative to the template directory.</summary>
    public const string Logo = "graphics/university-logo.pdf";
}

public sealed class InitCommand : Command<InitSettings>
{
    public override int Execute(CommandContext context, InitSettings settings)
    {
        if (System.IO.File.Exists(settings.File) && !settings.Force)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(settings.File)} already exists. Use --force to overwrite it.[/]");
            return 1;
        }

        if (!settings.Sample && !AnsiConsole.Profile.Capabilities.Interactive)
        {
            AnsiConsole.MarkupLine("[red]No interactive terminal detected. Use --sample to write the sample file.[/]");
            return 1;
        }

        var yaml = settings.Sample
            ? ConfigLoader.SampleYaml
            : ConfigLoader.Serialize(Ask());

        System.IO.File.WriteAllText(settings.File, yaml, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        if (settings.Apply)
        {
            AnsiConsole.MarkupLine($"[green]Written[/] {Markup.Escape(settings.File)}.");
            return ApplyCommand.Run(settings.File, settings.Template, settings.Output);
        }

        AnsiConsole.MarkupLine($"[green]Written[/] {Markup.Escape(settings.File)}. Edit it, then run [bold]thesis-init apply[/].");
        return 0;
    }

    private static ThesisConfig Ask()
    {
        var config = new ThesisConfig();

        AnsiConsole.MarkupLine("[bold]Thesis data[/]");
        config.Thesis.Title = Prompt("Title", "Title of your thesis", FieldRules.Title);
        config.Thesis.Author = Prompt("Author (first and last name)", "Jan Kowalski", FieldRules.Author);
        config.Thesis.StudentId = Prompt("Student ID (nr albumu, digits only)", "00000", FieldRules.StudentId);
        config.Thesis.Major = Prompt("Field of study", "Informatyka",
            v => FieldRules.Required(v, "Field of study"));
        config.Thesis.StudyMode = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Study mode")
                .AddChoices(StudyModes.Available)
                .UseConverter(StudyModes.Label));
        config.Thesis.PolonCode = Prompt("POL-on field code (digits only)", "00000", FieldRules.PolonCode);
        config.Thesis.Type = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Type of thesis")
                .AddChoices(ThesisTypes.Available)
                .UseConverter(key => ThesisTypes.Label(key)));
        config.Thesis.Supervisor = Prompt("Supervisor", "dr hab. Jan Kowalski", FieldRules.Supervisor);

        AnsiConsole.MarkupLine("[bold]University[/]");
        config.University.Logo = AnsiConsole.Prompt(
            new TextPrompt<string>("Path to a PDF logo, relative to template/ (leave empty to keep the current one)")
                .DefaultValue(UniversityDefaults.Logo)
                .AllowEmpty()
                .Validate(v => Result(FieldRules.PdfPath(v))));

        return config;
    }

    private static string Prompt(string label, string defaultValue, Func<string, string?> rule) =>
        AnsiConsole.Prompt(new TextPrompt<string>(label)
            .DefaultValue(defaultValue)
            .Validate(v => Result(rule(v))));

    private static ValidationResult Result(string? error) =>
        error is null ? ValidationResult.Success() : ValidationResult.Error(error);
}
