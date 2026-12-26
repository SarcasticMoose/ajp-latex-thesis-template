using System.Collections.Immutable;
using Spectre.Console;
using Spectre.Console.Cli;
using Spectre.Console.Rendering;
using ThesisInit.Apply;
using ThesisInit.Config;
using ThesisInit.Progress;

namespace ThesisInit.Commands;

public sealed class ApplySettings : CommandSettings
{
    [CommandOption("-f|--file <PATH>")]
    public string File { get; set; } = "thesis.yml";

    /// <summary>Empty: ./template if it exists, otherwise the template shipped with the tool.</summary>
    [CommandOption("-t|--template <DIR>")]
    public string? Template { get; set; }

    [CommandOption("-o|--output <DIR>")]
    public string Output { get; set; } = "output";
}

public sealed class ApplyCommand : Command<ApplySettings>
{
    public override int Execute(CommandContext context, ApplySettings settings) =>
        Run(settings.File, settings.Template, settings.Output);

    /// <summary>Loads the config, copies the template to the output directory and fills it. Also used by init --apply.</summary>
    public static int Run(string file, string? template, string output)
    {
        ThesisConfig config;
        try
        {
            config = ConfigLoader.Load(file);
        }
        catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
            return 1;
        }

        var templateRoot = ResolveTemplate(template);
        var outputRoot = Path.GetFullPath(output);
        var hub = new ProgressHub();
        var succeeded = false;

        AnsiConsole.Live(Render(ImmutableList<StepState>.Empty))
            .AutoClear(false)
            .Start(live =>
            {
                using var subscription = hub.States.Subscribe(states =>
                {
                    live.UpdateTarget(Render(states));
                    live.Refresh();
                });

                succeeded = new ThesisApplier(templateRoot, outputRoot, config, hub).Run();
            });

        AnsiConsole.WriteLine();
        if (succeeded)
        {
            AnsiConsole.MarkupLine($"[green]Done.[/] Build the thesis in [bold]{Markup.Escape(outputRoot)}[/] with [bold]make build[/] (or latexmk).");
            return 0;
        }

        AnsiConsole.MarkupLine("[red]Stopped at the first failed step. Fix the problem and run apply again.[/]");
        return 1;
    }

    /// <summary>
    /// The template directory: the one given with --template, else ./template in the current
    /// directory, else the copy shipped next to the tool (so apply works from any directory).
    /// </summary>
    private static string ResolveTemplate(string? option)
    {
        if (!string.IsNullOrWhiteSpace(option))
        {
            return Path.GetFullPath(option);
        }

        var local = Path.GetFullPath("template");
        return Directory.Exists(local)
            ? local
            : Path.Combine(AppContext.BaseDirectory, "template");
    }

    private static IRenderable Render(IEnumerable<StepState> states)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold]thesis-init apply[/]")
            .AddColumn("Step")
            .AddColumn("Status")
            .AddColumn("Details");

        foreach (var state in states)
        {
            table.AddRow(
                Markup.Escape(state.Title),
                Badge(state.Status),
                Markup.Escape(state.Detail));
        }

        return table;
    }

    private static string Badge(StepStatus status) => status switch
    {
        StepStatus.Pending => "[grey]waiting[/]",
        StepStatus.Running => "[yellow]running[/]",
        StepStatus.Done => "[green]done[/]",
        StepStatus.Skipped => "[grey]skipped[/]",
        StepStatus.Failed => "[red]failed[/]",
        _ => string.Empty,
    };
}
