using System.Text;
using ThesisInit.Config;
using ThesisInit.Latex;
using ThesisInit.Progress;

namespace ThesisInit.Apply;

/// <summary>Runs the steps that write thesis data into the template. Stops at the first failing step.</summary>
public sealed class ThesisApplier
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private readonly string _templateRoot;
    private readonly string _outputRoot;
    private readonly ThesisConfig _config;
    private readonly ProgressHub _hub;

    public ThesisApplier(string templateRoot, string outputRoot, ThesisConfig config, ProgressHub hub)
    {
        _templateRoot = templateRoot;
        _outputRoot = outputRoot;
        _config = config;
        _hub = hub;
    }

    public bool Run()
    {
        var steps = new (string Id, string Title, Func<string> Action)[]
        {
            ("copy", "Copy template to output", CopyTemplate),
            ("definitions", "Fill definitions.tex",
                () => PatchFile("definitions.tex", text => TexPatcher.PatchDefinitions(text, _config))),
            ("configuration", "Fill configuration.tex",
                () => PatchFile("configuration.tex", text => TexPatcher.PatchConfiguration(text, _config))),
            ("logo", "Copy university logo", CopyLogo),
        };

        foreach (var step in steps)
        {
            _hub.Report(step.Id, step.Title, StepStatus.Pending);
        }

        foreach (var step in steps)
        {
            _hub.Report(step.Id, step.Title, StepStatus.Running);

            try
            {
                var detail = step.Action();
                var status = detail.StartsWith("skipped", StringComparison.Ordinal)
                    ? StepStatus.Skipped
                    : StepStatus.Done;
                _hub.Report(step.Id, step.Title, status, detail);
            }
            catch (Exception ex)
            {
                _hub.Report(step.Id, step.Title, StepStatus.Failed, ex.Message);
                return false;
            }
        }

        return true;
    }

    private string PatchFile(string relativePath, Func<string, string> transform)
    {
        var path = Path.Combine(_outputRoot, relativePath);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Template file not found: {relativePath}", path);
        }

        var original = File.ReadAllText(path);
        var updated = transform(original);

        if (updated == original)
        {
            return "already up to date";
        }

        File.WriteAllText(path, updated, Utf8NoBom);
        return "updated";
    }

    private string CopyLogo()
    {
        if (string.IsNullOrWhiteSpace(_config.University.Logo))
        {
            return "skipped: no logo set in thesis.yml";
        }

        var source = Path.GetFullPath(Path.Combine(_templateRoot, _config.University.Logo));
        if (!File.Exists(source))
        {
            throw new FileNotFoundException($"Logo file not found: {_config.University.Logo}", source);
        }

        var target = Path.Combine(_outputRoot, "graphics", "university-logo.pdf");
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(source, target, overwrite: true);
        return "copied to graphics/university-logo.pdf";
    }

    /// <summary>Copies every file of the template into the output directory, leaving the template untouched.</summary>
    private string CopyTemplate()
    {
        if (!Directory.Exists(_templateRoot))
        {
            throw new DirectoryNotFoundException($"Template directory not found: {_templateRoot}");
        }

        var count = 0;
        foreach (var file in Directory.EnumerateFiles(_templateRoot, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(_outputRoot, Path.GetRelativePath(_templateRoot, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, overwrite: true);
            count++;
        }

        return $"copied {count} files to {_outputRoot}";
    }
}
