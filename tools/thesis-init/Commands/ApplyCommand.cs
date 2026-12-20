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

    [CommandOption("-t|--template <DIR>")]
    public string Template { get; set; } = "template";

    [CommandOption("-o|--output <DIR>")]
    public string Output { get; set; } = "output";
}

public sealed class ApplyCommand : Command<ApplySettings>
{
    public override int Execute(CommandContext context, ApplySettings settings)
    {
        ThesisConfig config;
        try
        {
            config = ConfigLoader.Load(settings.File);
        }
        catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
            return 1;
        }

        var templateRoot = Path.GetFullPath(settings.Template);
        var outputRoot = Path.GetFullPath(settings.Output);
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
