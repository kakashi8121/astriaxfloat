using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Platform.Native;

namespace AstriaXFloat.Platform.Services;

public sealed class Win32HotkeyService : IHotkeyService
{
    public const int HOTKEY_EXPANDED = 9001;
    public const int HOTKEY_PLAYPAUSE = 9002;
    public const int HOTKEY_MICMUTE = 9003;
    public const int HOTKEY_VISIBILITY = 9004;
    public const int HOTKEY_PERFORMANCE = 9005;

    private readonly ILogService? _logger;
    private nint _registeredHwnd;
    private readonly object _lock = new();

    public event EventHandler<HotkeyAction>? HotkeyPressed;

    public Win32HotkeyService(ILogService? logger = null)
    {
        _logger = logger;
    }

    public void RegisterHotkeys(nint windowHandle)
    {
        lock (_lock)
        {
            if (windowHandle == nint.Zero) return;
            _registeredHwnd = windowHandle;

            // Win + Alt + Space -> Toggle Expanded
            User32.RegisterHotKey(windowHandle, HOTKEY_EXPANDED, User32.MOD_WIN | User32.MOD_ALT | User32.MOD_NOREPEAT, 0x20 /* VK_SPACE */);

            // Win + Alt + Up -> Media Play/Pause
            User32.RegisterHotKey(windowHandle, HOTKEY_PLAYPAUSE, User32.MOD_WIN | User32.MOD_ALT | User32.MOD_NOREPEAT, 0x26 /* VK_UP */);

            // Win + Alt + M -> Mic Mute
            User32.RegisterHotKey(windowHandle, HOTKEY_MICMUTE, User32.MOD_WIN | User32.MOD_ALT | User32.MOD_NOREPEAT, 0x4D /* 'M' */);

            // Win + Alt + H -> Toggle Visibility
            User32.RegisterHotKey(windowHandle, HOTKEY_VISIBILITY, User32.MOD_WIN | User32.MOD_ALT | User32.MOD_NOREPEAT, 0x48 /* 'H' */);

            // Win + Alt + P -> Toggle Performance Mode
            User32.RegisterHotKey(windowHandle, HOTKEY_PERFORMANCE, User32.MOD_WIN | User32.MOD_ALT | User32.MOD_NOREPEAT, 0x50 /* 'P' */);

            _logger?.Info("Global hotkeys registered successfully.");
        }
    }

    public void UnregisterHotkeys(nint windowHandle)
    {
        lock (_lock)
        {
            if (windowHandle == nint.Zero) return;

            User32.UnregisterHotKey(windowHandle, HOTKEY_EXPANDED);
            User32.UnregisterHotKey(windowHandle, HOTKEY_PLAYPAUSE);
            User32.UnregisterHotKey(windowHandle, HOTKEY_MICMUTE);
            User32.UnregisterHotKey(windowHandle, HOTKEY_VISIBILITY);
            User32.UnregisterHotKey(windowHandle, HOTKEY_PERFORMANCE);

            _registeredHwnd = nint.Zero;
            _logger?.Info("Global hotkeys unregistered.");
        }
    }

    public void ProcessHotkeyMessage(int hotkeyId)
    {
        HotkeyAction? action = hotkeyId switch
        {
            HOTKEY_EXPANDED => HotkeyAction.ToggleExpanded,
            HOTKEY_PLAYPAUSE => HotkeyAction.TogglePlayPause,
            HOTKEY_MICMUTE => HotkeyAction.ToggleMicMute,
            HOTKEY_VISIBILITY => HotkeyAction.ToggleVisibility,
            HOTKEY_PERFORMANCE => HotkeyAction.TogglePerformanceMode,
            _ => null
        };

        if (action.HasValue)
        {
            HotkeyPressed?.Invoke(this, action.Value);
        }
    }

    public void Dispose()
    {
        if (_registeredHwnd != nint.Zero)
        {
            UnregisterHotkeys(_registeredHwnd);
        }
    }
}
