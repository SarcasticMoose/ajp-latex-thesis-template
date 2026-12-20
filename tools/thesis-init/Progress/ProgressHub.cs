using System.Collections.Immutable;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace ThesisInit.Progress;

public enum StepStatus
{
    Pending,
    Running,
    Done,
    Skipped,
    Failed,
}

public sealed record StepState(string Id, string Title, StepStatus Status, string Detail);

/// <summary>
/// Holds the current state of all steps as an observable stream.
/// The live console view subscribes to <see cref="States"/> and redraws on every change.
/// </summary>
public sealed class ProgressHub
{
    private readonly BehaviorSubject<ImmutableList<StepState>> _states =
        new(ImmutableList<StepState>.Empty);

    public IObservable<ImmutableList<StepState>> States => _states.AsObservable();

    public void Report(string id, string title, StepStatus status, string detail = "")
    {
        var current = _states.Value;
        var index = current.FindIndex(s => s.Id == id);
        var state = new StepState(id, title, status, detail);

        _states.OnNext(index < 0 ? current.Add(state) : current.SetItem(index, state));
    }
}
