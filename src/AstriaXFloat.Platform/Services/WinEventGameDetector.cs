using System.Diagnostics;
using System.Text;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Platform.Native;

namespace AstriaXFloat.Platform.Services;

public sealed class WinEventGameDetector : IFullscreenDetector
{
    private readonly ILogService? _logger;
    private nint _hookHandle;
    private User32.WinEventDelegate? _hookDelegate;
    private readonly object _lock = new();

    public bool IsFullscreenRunning { get; private set; }

    public event EventHandler<FullscreenChangedEventArgs>? FullscreenChanged;

    public WinEventGameDetector(ILogService? logger = null)
    {
        _logger = logger;
    }

    public void Start()
    {
        lock (_lock)
        {
            if (_hookHandle != nint.Zero) return;

            _hookDelegate = OnWinEvent;
            _hookHandle = User32.SetWinEventHook(
                User32.EVENT_SYSTEM_FOREGROUND,
                User32.EVENT_SYSTEM_FOREGROUND,
                nint.Zero,
                _hookDelegate,
                0,
                0,
                User32.WINEVENT_OUTOFCONTEXT | User32.WINEVENT_SKIPOWNPROCESS);

            if (_hookHandle != nint.Zero)
            {
                _logger?.Info("Fullscreen/Game WinEvent hook installed successfully.");
            }
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            if (_hookHandle != nint.Zero)
            {
                User32.UnhookWinEvent(_hookHandle);
                _hookHandle = nint.Zero;
                _hookDelegate = null;
            }
        }
    }

    private void OnWinEvent(
        nint hWinEventHook,
        uint eventType,
        nint hwnd,
        int idObject,
        int idChild,
        uint dwEventThread,
        uint dwmsEventTime)
    {
        if (hwnd == nint.Zero) return;

        Task.Run(() => CheckWindowFullscreen(hwnd));
    }

    private void CheckWindowFullscreen(nint hwnd)
    {
        try
        {
            nint hMonitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
            if (hMonitor == nint.Zero) return;

            var monitorInfo = new User32.MONITORINFO { cbSize = System.Runtime.InteropServices.Marshal.SizeOf<User32.MONITORINFO>() };
            if (!User32.GetMonitorInfo(hMonitor, ref monitorInfo)) return;

            if (!User32.GetWindowRect(hwnd, out var windowRect)) return;

            // Check if window bounds cover the entire monitor
            bool coversMonitor = windowRect.Left <= monitorInfo.rcMonitor.Left &&
                                 windowRect.Top <= monitorInfo.rcMonitor.Top &&
                                 windowRect.Right >= monitorInfo.rcMonitor.Right &&
                                 windowRect.Bottom >= monitorInfo.rcMonitor.Bottom;

            int style = (int)User32.GetWindowLongPtr(hwnd, User32.GWL_STYLE);
            bool hasCaption = (style & User32.WS_CAPTION) == User32.WS_CAPTION;

            // Only borderless windows without standard captions are true fullscreen games/videos
            bool isFull = coversMonitor && !hasCaption;

            // Filter out desktop shell, taskbar, and our own app
            var titleBuilder = new StringBuilder(256);
            User32.GetWindowText(hwnd, titleBuilder, 256);
            string title = titleBuilder.ToString();

            string? processName = null;
            User32.GetWindowThreadProcessId(hwnd, out uint pid);
            if (pid > 0)
            {
                try
                {
                    using var proc = Process.GetProcessById((int)pid);
                    processName = proc.ProcessName;
                }
                catch
                {
                    // Ignore process lookup failure
                }
            }

            if (processName is "explorer" or "Progman" or "Shell_TrayWnd" or "AstriaXFloat")
            {
                isFull = false;
            }

            if (isFull != IsFullscreenRunning)
            {
                IsFullscreenRunning = isFull;
                _logger?.Debug($"Fullscreen state changed: {isFull} (App: {processName}, Title: {title})");
                FullscreenChanged?.Invoke(this, new FullscreenChangedEventArgs(isFull, title, processName));
            }
        }
        catch (Exception ex)
        {
            _logger?.Debug("Fullscreen detection error: " + ex.Message);
        }
    }

    public void Dispose()
    {
        Stop();
    }
}
