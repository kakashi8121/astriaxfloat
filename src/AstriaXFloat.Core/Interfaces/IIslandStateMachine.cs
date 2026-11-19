using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Core.Interfaces;

public sealed record StateChangeEventArgs(
    IslandState PreviousState,
    IslandState NewState,
    object? ContextData
);

public interface IIslandStateMachine
{
    IslandState CurrentState { get; }
    object? CurrentContext { get; }
    bool IsPaused { get; }

    event EventHandler<StateChangeEventArgs>? StateChanged;

    bool RequestState(IslandState state, StatePriority priority, object? context = null, TimeSpan? autoCollapseDuration = null);
    void ForceState(IslandState state, object? context = null);
    void CollapseToIdle();
    void SetPaused(bool paused);
}
