namespace AstriaXFloat.Core.Models;

public enum ThemeMode
{
    Auto,
    Dark,
    Light
}

public enum BackdropType
{
    Mica,
    Acrylic,
    FrostedShader,
    TranslucentSolid
}

public enum AnimationSpeed
{
    Snappy = 180,
    Balanced = 280,
    Smooth = 400
}

public enum FullscreenAction
{
    Hide,
    MinimalPill,
    Ignore
}

public sealed record AppearanceSettings
{
    public ThemeMode Theme { get; init; } = ThemeMode.Auto;
    public BackdropType Backdrop { get; init; } = BackdropType.Acrylic;
    public double CornerRadius { get; init; } = 18.0;
    public double GlassOpacity { get; init; } = 0.85;
    public double BorderOpacity { get; init; } = 0.25;
    public double ScaleFactor { get; init; } = 1.0;
    public bool ShowGlowOnHover { get; init; } = true;
    public string AccentColorHex { get; init; } = "#3B82F6"; // Electric blue default
}

public sealed record BehaviorSettings
{
    public int SelectedMonitorIndex { get; init; } = 0; // 0 = Primary monitor
    public double VerticalOffset { get; init; } = 10.0;
    public double HorizontalOffset { get; init; } = 0.0;
    public double IdleWidth { get; init; } = 160.0;
    public double IdleHeight { get; init; } = 32.0;
    public double HoverWidth { get; init; } = 220.0;
    public double HoverHeight { get; init; } = 36.0;
    public double ExpandedWidth { get; init; } = 460.0;
    public double ExpandedHeight { get; init; } = 180.0;
    public double AutoCollapseSeconds { get; init; } = 4.0;
    public AnimationSpeed Speed { get; init; } = AnimationSpeed.Balanced;
    public bool AlwaysOnTop { get; init; } = true; // When true, stays above all windows; when false, stays on desktop display behind open apps
}

public sealed record MediaSettings
{
    public bool Enabled { get; init; } = true;
    public bool AutoPeekOnTrackChange { get; init; } = true;
    public bool ShowVisualizer { get; init; } = true;
    public bool ShowScrubber { get; init; } = true;
    public List<string> ExcludedApps { get; init; } = new();
}

public sealed record NotificationSettings
{
    public bool Enabled { get; init; } = true;
    public double DisplayDurationSeconds { get; init; } = 4.5;
    public bool PrivacyMode { get; init; } = false; // Hide body message
    public List<string> ExcludedApps { get; init; } = new();
}

public sealed record SystemHudSettings
{
    public bool ShowVolume { get; init; } = true;
    public bool ShowBrightness { get; init; } = true;
    public bool ShowBattery { get; init; } = true;
    public bool ShowMicrophoneMute { get; init; } = true;
    public bool ShowCapsLock { get; init; } = true;
    public double HudDurationSeconds { get; init; } = 1.8;
}

public sealed record GamingSettings
{
    public bool AutoDetectFullscreen { get; init; } = true;
    public FullscreenAction Action { get; init; } = FullscreenAction.Hide;
}

public sealed record PerformanceSettings
{
    public bool PerformanceMode { get; init; } = false;
    public bool DisableAnimations { get; init; } = false;
    public bool DisableBlur { get; init; } = false;
    public bool UltraLowResourceMode { get; init; } = false;
}

public sealed record HotkeySettings
{
    public string ToggleExpandedHotkey { get; init; } = "Win+Alt+Space";
    public string TogglePlayPauseHotkey { get; init; } = "Win+Alt+Up";
    public string ToggleMicMuteHotkey { get; init; } = "Win+Alt+M";
    public string ToggleVisibilityHotkey { get; init; } = "Win+Alt+H";
}

public sealed record WeatherSettings
{
    public bool Enabled { get; init; } = true;
    public string Location { get; init; } = "Auto";
    public bool UseCelsius { get; init; } = true;
    public int UpdateIntervalMinutes { get; init; } = 30;
}

public sealed record AppSettings
{
    public int SchemaVersion { get; init; } = 1;
    public ProfileType ActiveProfile { get; init; } = ProfileType.Custom;
    public bool StartWithWindows { get; init; } = false;
    public AppearanceSettings Appearance { get; init; } = new();
    public BehaviorSettings Behavior { get; init; } = new();
    public MediaSettings Media { get; init; } = new();
    public NotificationSettings Notifications { get; init; } = new();
    public SystemHudSettings SystemHud { get; init; } = new();
    public GamingSettings Gaming { get; init; } = new();
    public PerformanceSettings Performance { get; init; } = new();
    public HotkeySettings Hotkeys { get; init; } = new();
    public WeatherSettings Weather { get; init; } = new();
    public Dictionary<string, bool> PluginStates { get; init; } = new();
}
