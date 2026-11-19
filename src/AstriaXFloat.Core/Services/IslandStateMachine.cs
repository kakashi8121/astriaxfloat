using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Core.Services;

/// <summary>
/// Priority-arbitrated, thread-safe state machine for the Dynamic Island.
/// Arbitrates between concurrent events and handles automatic collapse timers.
/// </summary>
public sealed class IslandStateMachine : IIslandStateMachine, IDisposable
{
    private readonly object _stateLock = new();
    private IslandState _currentState = IslandState.Idle;
    private StatePriority _currentPriority = StatePriority.Idle;
    private object? _currentContext;
    private bool _isPaused;

    private CancellationTokenSource? _autoCollapseCts;
    private readonly ILogService? _logger;

    public IslandState CurrentState
    {
        get
        {
            lock (_stateLock)
            {
                return _currentState;
            }
        }
    }

    public object? CurrentContext
    {
        get
        {
            lock (_stateLock)
            {
                return _currentContext;
            }
        }
    }

    public bool IsPaused
    {
        get
        {
            lock (_stateLock)
            {
                return _isPaused;
            }
        }
    }

    public event EventHandler<StateChangeEventArgs>? StateChanged;

    public IslandStateMachine(ILogService? logger = null)
    {
        _logger = logger;
    }

    public bool RequestState(IslandState state, StatePriority priority, object? context = null, TimeSpan? autoCollapseDuration = null)
    {
        lock (_stateLock)
        {
            if (_isPaused && state != IslandState.Hidden)
            {
                return false;
            }

            // If the incoming request has lower priority than the active state, decline it
            if (priority < _currentPriority && _currentState != IslandState.Idle)
            {
                _logger?.Debug($"State change request for {state} ({priority}) declined; active state is {_currentState} ({_currentPriority})");
                return false;
            }

            ApplyStateTransition(state, priority, context, autoCollapseDuration);
            return true;
        }
    }

    public void ForceState(IslandState state, object? context = null)
    {
        lock (_stateLock)
        {
            ApplyStateTransition(state, StatePriority.ManualOverride, context, null);
        }
    }

    public void CollapseToIdle()
    {
        lock (_stateLock)
        {
            if (_isPaused)
            {
                return;
            }

            ApplyStateTransition(IslandState.Idle, StatePriority.Idle, null, null);
        }
    }

    public void SetPaused(bool paused)
    {
        lock (_stateLock)
        {
            _isPaused = paused;
            if (paused)
            {
                ApplyStateTransition(IslandState.Hidden, StatePriority.ManualOverride, null, null);
            }
            else
            {
                ApplyStateTransition(IslandState.Idle, StatePriority.Idle, null, null);
            }
        }
    }

    private void ApplyStateTransition(IslandState newState, StatePriority priority, object? context, TimeSpan? autoCollapseDuration)
    {
        // Cancel existing timer
        _autoCollapseCts?.Cancel();
        _autoCollapseCts?.Dispose();
        _autoCollapseCts = null;

        var previousState = _currentState;
        _currentState = newState;
        _currentPriority = priority;
        _currentContext = context;

        _logger?.Debug($"Island state changed: {previousState} -> {newState} [Priority: {priority}]");

        StateChanged?.Invoke(this, new StateChangeEventArgs(previousState, newState, context));

        // If an auto-collapse duration is specified and state is transient, start timer
        if (autoCollapseDuration.HasValue && autoCollapseDuration.Value > TimeSpan.Zero && newState != IslandState.Idle)
        {
            var cts = new CancellationTokenSource();
            _autoCollapseCts = cts;

            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(autoCollapseDuration.Value, cts.Token).ConfigureAwait(false);
                    lock (_stateLock)
                    {
                        if (!cts.IsCancellationRequested && _currentState == newState)
                        {
                            ApplyStateTransition(IslandState.Idle, StatePriority.Idle, null, null);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    // Timer canceled as expected on new state transition
                }
            }, cts.Token);
        }
    }

    public void Dispose()
    {
        lock (_stateLock)
        {
            _autoCollapseCts?.Cancel();
            _autoCollapseCts?.Dispose();
            _autoCollapseCts = null;
        }
    }
}
