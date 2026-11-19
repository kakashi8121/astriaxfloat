namespace AstriaXFloat.Core.Interfaces;

public enum HotkeyAction
{
    ToggleExpanded,
    TogglePlayPause,
    ToggleMicMute,
    ToggleVisibility,
    TogglePerformanceMode
}

public interface IHotkeyService : IDisposable
{
    event EventHandler<HotkeyAction>? HotkeyPressed;

    void RegisterHotkeys(nint windowHandle);
    void UnregisterHotkeys(nint windowHandle);
    void ProcessHotkeyMessage(int hotkeyId);
}
