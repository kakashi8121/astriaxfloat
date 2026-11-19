using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Platform.Native;

namespace AstriaXFloat.App.Tray;

public sealed class SystemTrayController : IDisposable
{
    private const int NIM_ADD = 0x00000000;
    private const int NIM_MODIFY = 0x00000001;
    private const int NIM_DELETE = 0x00000002;

    private const int NIF_MESSAGE = 0x00000001;
    private const int NIF_ICON = 0x00000002;
    private const int NIF_TIP = 0x00000004;

    public const int WM_TRAYICON = 0x8000 + 100; // WM_USER + 100
    private const int WM_LBUTTONUP = 0x0202;
    private const int WM_RBUTTONUP = 0x0205;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NOTIFYICONDATA
    {
        public int cbSize;
        public nint hWnd;
        public int uID;
        public int uFlags;
        public int uCallbackMessage;
        public nint hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string szTip;
        public int dwState;
        public int dwStateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
        public string szInfo;
        public int uTimeoutOrVersion;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string szInfoTitle;
        public int dwInfoFlags;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool Shell_NotifyIcon(int dwMessage, ref NOTIFYICONDATA lpData);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern nint LoadIcon(nint hInstance, nint lpIconName);

    [DllImport("shell32.dll", CharSet = CharSet.Auto)]
    private static extern int ExtractIconEx(string lpszFile, int nIconIndex, out nint phiconLarge, out nint phiconSmall, int nIcons);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern nint LoadImage(nint hInst, string lpszName, uint uType, int cxDesired, int cyDesired, uint fuLoad);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(nint hIcon);

    private readonly nint _hwnd;
    private readonly IConfigService _configService;
    private readonly Action _toggleIslandAction;
    private readonly Action _openSettingsAction;
    private readonly Action _restartAction;
    private readonly Action _exitAction;

    private bool _isAdded;
    private NOTIFYICONDATA _nid;

    public SystemTrayController(
        nint hwnd,
        IConfigService configService,
        Action toggleIslandAction,
        Action openSettingsAction,
        Action restartAction,
        Action exitAction)
    {
        _hwnd = hwnd;
        _configService = configService;
        _toggleIslandAction = toggleIslandAction;
        _openSettingsAction = openSettingsAction;
        _restartAction = restartAction;
        _exitAction = exitAction;

        InitializeTrayIcon();
    }

    private void InitializeTrayIcon()
    {
        if (_hwnd == nint.Zero) return;

        nint hIcon = nint.Zero;
        try
        {
            string? procPath = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(procPath) && System.IO.File.Exists(procPath))
            {
                if (ExtractIconEx(procPath, 0, out _, out nint hSmall, 1) > 0 && hSmall != nint.Zero)
                {
                    hIcon = hSmall;
                }
            }

            if (hIcon == nint.Zero)
            {
                string icoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "app.ico");
                if (System.IO.File.Exists(icoPath))
                {
                    hIcon = LoadImage(nint.Zero, icoPath, 1 /* IMAGE_ICON */, 16, 16, 0x00000010 /* LR_LOADFROMFILE */);
                }
            }
        }
        catch
        {
        }

        if (hIcon == nint.Zero)
        {
            hIcon = LoadIcon(nint.Zero, (nint)32512 /* IDI_APPLICATION */);
        }

        _nid = new NOTIFYICONDATA
        {
            cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
            hWnd = _hwnd,
            uID = 1001,
            uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
            uCallbackMessage = WM_TRAYICON,
            hIcon = hIcon,
            szTip = "AstriaXFloat — Dynamic Windows Experience"
        };

        _isAdded = Shell_NotifyIcon(NIM_ADD, ref _nid);
    }

    public void ProcessTrayMessage(nint lParam)
    {
        int msg = (int)lParam;
        if (msg == WM_LBUTTONUP)
        {
            _toggleIslandAction();
        }
        else if (msg == WM_RBUTTONUP)
        {
            ShowTrayContextMenu();
        }
    }

    private void ShowTrayContextMenu()
    {
        var menu = new ContextMenu();

        var headerItem = new MenuItem
        {
            Header = "AstriaXFloat — Active",
            IsEnabled = false,
            FontWeight = FontWeights.Bold
        };

        var toggleItem = new MenuItem { Header = "🏝 Toggle Dynamic Island" };
        toggleItem.Click += (_, _) => _toggleIslandAction();

        var settingsItem = new MenuItem { Header = "⚙ Settings" };
        settingsItem.Click += (_, _) => _openSettingsAction();

        bool isTopmost = _configService.CurrentSettings.Behavior.AlwaysOnTop;
        var zOrderItem = new MenuItem
        {
            Header = isTopmost ? "📌 Always on Top [✓]" : "🖥 Display Only (Desktop) [✓]",
            ToolTip = isTopmost
                ? "Click to switch to Display Only (stays on desktop behind open apps)"
                : "Click to switch to Always on Top (floats above all apps)"
        };
        zOrderItem.Click += (_, _) =>
        {
            var current = _configService.CurrentSettings;
            var updated = current with
            {
                Behavior = current.Behavior with { AlwaysOnTop = !isTopmost }
            };
            _ = _configService.SaveSettingsAsync(updated);
        };

        var profileMenu = new MenuItem { Header = "🎯 Profile" };
        AddProfileSubItem(profileMenu, "Minimal", ProfileType.Minimal);
        AddProfileSubItem(profileMenu, "Gaming", ProfileType.Gaming);
        AddProfileSubItem(profileMenu, "Work", ProfileType.Work);
        AddProfileSubItem(profileMenu, "Battery Saver", ProfileType.BatterySaver);
        AddProfileSubItem(profileMenu, "Custom", ProfileType.Custom);

        var perfItem = new MenuItem { Header = "🚀 Toggle Performance Mode" };
        perfItem.Click += (_, _) =>
        {
            var perf = _configService.CurrentSettings.Performance;
            var updated = _configService.CurrentSettings with
            {
                Performance = perf with { PerformanceMode = !perf.PerformanceMode }
            };
            _configService.SaveSettingsAsync(updated);
        };

        var restartItem = new MenuItem { Header = "🔄 Restart" };
        restartItem.Click += (_, _) => _restartAction();

        var exitItem = new MenuItem { Header = "✕ Exit" };
        exitItem.Click += (_, _) => _exitAction();

        menu.Items.Add(headerItem);
        menu.Items.Add(new Separator());
        menu.Items.Add(toggleItem);
        menu.Items.Add(settingsItem);
        menu.Items.Add(zOrderItem);
        menu.Items.Add(profileMenu);
        menu.Items.Add(perfItem);
        menu.Items.Add(new Separator());
        menu.Items.Add(restartItem);
        menu.Items.Add(exitItem);

        User32.SetForegroundWindow(_hwnd);
        menu.IsOpen = true;
    }

    private void AddProfileSubItem(MenuItem parent, string name, ProfileType profile)
    {
        var item = new MenuItem { Header = name };
        item.Click += (_, _) =>
        {
            var updated = _configService.CurrentSettings with { ActiveProfile = profile };
            _configService.SaveSettingsAsync(updated);
        };
        parent.Items.Add(item);
    }

    public void Dispose()
    {
        if (_isAdded)
        {
            Shell_NotifyIcon(NIM_DELETE, ref _nid);
            _isAdded = false;
        }
    }
}
