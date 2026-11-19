using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using AstriaXFloat.App.Animations;
using AstriaXFloat.App.Services;
using AstriaXFloat.App.Tray;
using AstriaXFloat.App.ViewModels;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Platform.Backdrop;
using AstriaXFloat.Platform.Native;

namespace AstriaXFloat.App.Views;

public partial class IslandWindow : Window
{
    private readonly IslandViewModel _viewModel;
    private readonly IConfigService _configService;
    private readonly IHotkeyService _hotkeyService;
    private readonly IPowerMonitorService _powerService;
    private readonly Action _openSettingsAction;
    private readonly Action _restartAction;
    private readonly Action _exitAction;

    private HwndSource? _hwndSource;
    private nint _hwnd;
    private SystemTrayController? _trayController;

    public IslandWindow(
        IslandViewModel viewModel,
        IConfigService configService,
        IHotkeyService hotkeyService,
        IPowerMonitorService powerService,
        Action openSettingsAction,
        Action restartAction,
        Action exitAction)
    {
        _viewModel = viewModel;
        _configService = configService;
        _hotkeyService = hotkeyService;
        _powerService = powerService;
        _openSettingsAction = openSettingsAction;
        _restartAction = restartAction;
        _exitAction = exitAction;

        DataContext = _viewModel;
        InitializeComponent();

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        _configService.SettingsChanged += OnConfigSettingsChanged;
        ThemeManager.AppearanceChanged += OnThemeAppearanceChanged;

        Loaded += OnLoaded;
        SourceInitialized += OnSourceInitialized;
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        _hwnd = new WindowInteropHelper(this).Handle;
        _hwndSource = HwndSource.FromHwnd(_hwnd);
        _hwndSource?.AddHook(WndProc);

        ApplyWindowStyles();
        ApplyBackdrop();
        UpdatePosition();

        _hotkeyService.RegisterHotkeys(_hwnd);
        _trayController = new SystemTrayController(
            _hwnd,
            _configService,
            () => _viewModel.ToggleExpanded(),
            _openSettingsAction,
            _restartAction,
            _exitAction);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        AnimateDimensions(_viewModel.TargetWidth, _viewModel.TargetHeight, _viewModel.TargetCornerRadius);
    }

    private void ApplyWindowStyles()
    {
        if (_hwnd == nint.Zero) return;

        int exStyle = (int)User32.GetWindowLongPtr(_hwnd, User32.GWL_EXSTYLE);
        exStyle |= User32.WS_EX_TOOLWINDOW;   // Avoid showing in Alt+Tab
        exStyle |= User32.WS_EX_NOACTIVATE;   // Never steal focus
        exStyle |= User32.WS_EX_LAYERED;      // Enable alpha composition
        User32.SetWindowLongPtr(_hwnd, User32.GWL_EXSTYLE, (nint)exStyle);

        UpdateZOrder(_configService.CurrentSettings.Behavior.AlwaysOnTop, force: true);
    }

    public void UpdateZOrder(bool alwaysOnTop, bool force = false)
    {
        if (_hwnd == nint.Zero) return;
        if (!force && Topmost == alwaysOnTop) return; // Skip Win32 recalculation if already in desired z-order

        Topmost = alwaysOnTop;

        int exStyle = (int)User32.GetWindowLongPtr(_hwnd, User32.GWL_EXSTYLE);
        if (alwaysOnTop)
        {
            exStyle |= User32.WS_EX_TOPMOST;
        }
        else
        {
            exStyle &= ~User32.WS_EX_TOPMOST;
        }

        User32.SetWindowLongPtr(_hwnd, User32.GWL_EXSTYLE, (nint)exStyle);

        var insertAfter = alwaysOnTop ? User32.HWND_TOPMOST : User32.HWND_NOTOPMOST;
        User32.SetWindowPos(_hwnd, insertAfter, 0, 0, 0, 0,
            User32.SWP_NOMOVE | User32.SWP_NOSIZE | User32.SWP_NOACTIVATE | User32.SWP_FRAMECHANGED | User32.SWP_SHOWWINDOW);
    }

    public void ApplyBackdrop(AppearanceSettings? customAppearance = null)
    {
        if (_hwnd == nint.Zero) return;
        var appearance = customAppearance ?? _configService.CurrentSettings.Appearance;
        bool isDark = !ThemeManager.IsEffectiveLightTheme(appearance);
        DwmBackdropHelper.ApplyBackdrop(_hwnd, appearance.Backdrop, isDark);
    }

    private void OnConfigSettingsChanged(object? sender, AppSettings s) => Dispatcher.InvokeAsync(() =>
    {
        UpdateZOrder(s.Behavior.AlwaysOnTop);
        OnSettingsUpdated(s.Appearance);
    });
    private void OnThemeAppearanceChanged(AppearanceSettings appearance) => Dispatcher.InvokeAsync(() => OnSettingsUpdated(appearance));

    private void OnSettingsUpdated(AppearanceSettings appearance)
    {
        UpdatePosition();
        ApplyBackdrop(appearance);
        if (_viewModel.IsExpanded)
        {
            AnimateDimensions(_viewModel.TargetWidth, _viewModel.TargetHeight, appearance.CornerRadius);
        }
    }

    public void UpdatePosition()
    {
        try
        {
            var behavior = _configService.CurrentSettings.Behavior;
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;

            double left = ((screenWidth - Width) / 2.0) + behavior.HorizontalOffset;
            double top = behavior.VerticalOffset;

            Left = left;
            Top = top;
        }
        catch
        {
            // Position fallback
        }
    }

    private nint WndProc(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        switch (msg)
        {
            case User32.WM_NCHITTEST:
                // Hit test pass-through: if cursor is not over IslandBorder, click passes through
                Point cursorScreenPoint = PointFromLParam(lParam);
                Point windowLocalPoint = PointFromScreen(cursorScreenPoint);

                if (!IsPointInsideIsland(windowLocalPoint))
                {
                    handled = true;
                    return (nint)User32.HTTRANSPARENT; // Let mouse events pass right through!
                }
                break;

            case User32.WM_HOTKEY:
                int hotkeyId = wParam.ToInt32();
                _hotkeyService.ProcessHotkeyMessage(hotkeyId);
                handled = true;
                break;

            case SystemTrayController.WM_TRAYICON:
                _trayController?.ProcessTrayMessage(lParam);
                handled = true;
                break;

            case User32.WM_POWERBROADCAST:
                if (wParam.ToInt32() == User32.PBT_APMPOWERSTATUSCHANGE)
                {
                    if (_powerService is AstriaXFloat.Platform.Services.WindowsPowerMonitor wpm)
                    {
                        wpm.HandlePowerBroadcast();
                    }
                }
                break;

            case User32.WM_DISPLAYCHANGE:
            case User32.WM_DPICHANGED:
                UpdatePosition();
                break;
        }

        return nint.Zero;
    }

    private bool IsPointInsideIsland(Point localPoint)
    {
        if (_viewModel.IsHidden) return false;

        var islandBounds = new Rect(
            (Width - IslandBorder.ActualWidth) / 2.0,
            0,
            IslandBorder.ActualWidth,
            IslandBorder.ActualHeight);

        return islandBounds.Contains(localPoint);
    }

    private static Point PointFromLParam(nint lParam)
    {
        int x = unchecked((short)(long)lParam);
        int y = unchecked((short)((long)lParam >> 16));
        return new Point(x, y);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(IslandViewModel.TargetWidth) or
            nameof(IslandViewModel.TargetHeight) or
            nameof(IslandViewModel.TargetCornerRadius))
        {
            Dispatcher.InvokeAsync(() =>
            {
                AnimateDimensions(_viewModel.TargetWidth, _viewModel.TargetHeight, _viewModel.TargetCornerRadius);
            });
        }
    }

    private void AnimateDimensions(double targetWidth, double targetHeight, double targetRadius)
    {
        var settings = _configService.CurrentSettings;
        bool disableAnimations = settings.Performance.DisableAnimations || settings.Performance.PerformanceMode;

        TimeSpan duration = disableAnimations ? TimeSpan.FromMilliseconds(40) : TimeSpan.FromMilliseconds(260);

        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };

        var widthAnim = new DoubleAnimation(IslandBorder.Width, targetWidth, duration) { EasingFunction = ease };
        var heightAnim = new DoubleAnimation(IslandBorder.Height, targetHeight, duration) { EasingFunction = ease };
        var radiusAnim = new CornerRadiusAnimation(IslandBorder.CornerRadius, new CornerRadius(targetRadius), duration) { EasingFunction = ease };

        IslandBorder.BeginAnimation(WidthProperty, widthAnim);
        IslandBorder.BeginAnimation(HeightProperty, heightAnim);
        IslandBorder.BeginAnimation(Border.CornerRadiusProperty, radiusAnim);
    }

    private void IslandBorder_MouseEnter(object sender, MouseEventArgs e)
    {
        if (_configService.CurrentSettings.Appearance.ShowGlowOnHover)
        {
            var haloColor = ThemeManager.DeriveAccentPalette(_configService.CurrentSettings.Appearance.AccentColorHex).Halo;
            IslandBorder.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = 36,
                Color = haloColor,
                Opacity = 0.55,
                ShadowDepth = 2,
                Direction = 270
            };
        }
        _viewModel.OnMouseEnter();
    }

    private void IslandBorder_MouseLeave(object sender, MouseEventArgs e)
    {
        if (_configService.CurrentSettings.Appearance.ShowGlowOnHover)
        {
            IslandBorder.SetResourceReference(EffectProperty, "IslandShadowEffect");
        }
        _viewModel.OnMouseLeave();
    }

    private void IslandBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _viewModel.OnIslandClicked();
        e.Handled = true;
    }

    protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseRightButtonUp(e);
        ShowIslandContextMenu();
        e.Handled = true;
    }

    private void ShowIslandContextMenu()
    {
        var menu = new ContextMenu();

        var openSettingsItem = new MenuItem { Header = "⚙ Settings" };
        openSettingsItem.Click += (_, _) => _openSettingsAction();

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

        var profileMenu = new MenuItem { Header = "🎯 Profiles" };
        AddProfileMenuItem(profileMenu, "Minimal", ProfileType.Minimal);
        AddProfileMenuItem(profileMenu, "Gaming", ProfileType.Gaming);
        AddProfileMenuItem(profileMenu, "Work", ProfileType.Work);
        AddProfileMenuItem(profileMenu, "Battery Saver", ProfileType.BatterySaver);
        AddProfileMenuItem(profileMenu, "Custom", ProfileType.Custom);

        var pauseItem = new MenuItem { Header = "⏸ Pause Island" };
        pauseItem.Click += (_, _) => _viewModel.SetVisibility(false);

        var restartItem = new MenuItem { Header = "🔄 Restart UI" };
        restartItem.Click += (_, _) => _restartAction();

        var exitItem = new MenuItem { Header = "✕ Exit AstriaXFloat" };
        exitItem.Click += (_, _) => _exitAction();

        menu.Items.Add(openSettingsItem);
        menu.Items.Add(zOrderItem);
        menu.Items.Add(profileMenu);
        menu.Items.Add(new Separator());
        menu.Items.Add(pauseItem);
        menu.Items.Add(restartItem);
        menu.Items.Add(new Separator());
        menu.Items.Add(exitItem);

        menu.IsOpen = true;
    }

    private void AddProfileMenuItem(MenuItem parent, string name, ProfileType profile)
    {
        var item = new MenuItem { Header = name };
        item.Click += (_, _) =>
        {
            var updated = _configService.CurrentSettings with { ActiveProfile = profile };
            _configService.SaveSettingsAsync(updated);
        };
        parent.Items.Add(item);
    }

    protected override void OnClosed(EventArgs e)
    {
        _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        _configService.SettingsChanged -= OnConfigSettingsChanged;
        ThemeManager.AppearanceChanged -= OnThemeAppearanceChanged;
        _trayController?.Dispose();
        _hotkeyService.UnregisterHotkeys(_hwnd);
        _hwndSource?.RemoveHook(WndProc);
        _hwnd = nint.Zero;
        base.OnClosed(e);
    }
}
