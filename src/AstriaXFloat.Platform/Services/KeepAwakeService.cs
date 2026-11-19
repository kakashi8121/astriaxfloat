using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Platform.Native;

namespace AstriaXFloat.Platform.Services;

public sealed class KeepAwakeService : IKeepAwakeService
{
    private readonly ILogService? _logger;
    private bool _isKeepAwakeActive;
    private readonly object _lock = new();

    public bool IsKeepAwakeActive
    {
        get
        {
            lock (_lock)
            {
                return _isKeepAwakeActive;
            }
        }
        private set
        {
            lock (_lock)
            {
                _isKeepAwakeActive = value;
            }
        }
    }

    public KeepAwakeService(ILogService? logger = null)
    {
        _logger = logger;
    }

    public void SetKeepAwake(bool active)
    {
        lock (_lock)
        {
            if (_isKeepAwakeActive == active) return;

            if (active)
            {
                Kernel32.SetThreadExecutionState(
                    Kernel32.EXECUTION_STATE.ES_CONTINUOUS |
                    Kernel32.EXECUTION_STATE.ES_SYSTEM_REQUIRED |
                    Kernel32.EXECUTION_STATE.ES_DISPLAY_REQUIRED);
                _isKeepAwakeActive = true;
                _logger?.Info("Coffee Keep-Awake mode enabled: Display & System sleep prevented.");
            }
            else
            {
                Kernel32.SetThreadExecutionState(Kernel32.EXECUTION_STATE.ES_CONTINUOUS);
                _isKeepAwakeActive = false;
                _logger?.Info("Coffee Keep-Awake mode disabled: Default power profile restored.");
            }
        }
    }

    public void Toggle() => SetKeepAwake(!IsKeepAwakeActive);
}
