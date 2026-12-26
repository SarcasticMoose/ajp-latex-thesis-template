using Spectre.Console.Cli;
using ThesisInit.Commands;

var app = new CommandApp();

app.Configure(config =>
{
    config.SetApplicationName("thesis-init");

    config.AddCommand<InitCommand>("init")
        .WithDescription("Create thesis.yml by answering questions (use --sample for the commented sample, --apply to fill the template right away).");

    config.AddCommand<ApplyCommand>("apply")
        .WithDescription("Fill definitions.tex and configuration.tex from thesis.yml.");
});

return await app.RunAsync(args);
