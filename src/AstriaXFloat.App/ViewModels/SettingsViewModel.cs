using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Input;
using AstriaXFloat.App.Services;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;
using CoreThemeMode = AstriaXFloat.Core.Models.ThemeMode;

namespace AstriaXFloat.App.ViewModels;

public sealed record ColorPresetItem(string Name, string Hex, string BorderColor);

public sealed class SettingsViewModel : ViewModelBase
{
    private readonly IConfigService _configService;
    private readonly ILogService? _logger;

    private int _selectedTabIndex = 0;
    private string _statusMessage = "Ready";

    // Plugins Catalog (All 45 Plugins)
    private readonly List<PluginItem> _allPlugins = new();
    private ObservableCollection<PluginItem> _filteredPlugins = new();
    private string _pluginSearchQuery = string.Empty;
    private PluginCategory _selectedPluginCategory = PluginCategory.All;
    private readonly Dictionary<string, bool> _pluginStates = new();

    // Appearance
    private double _cornerRadius = 18.0;
    private double _glassOpacity = 0.85;
    private double _borderOpacity = 0.25;
    private bool _showGlowOnHover = true;
    private CoreThemeMode _selectedTheme = CoreThemeMode.Auto;
    private BackdropType _selectedBackdrop = BackdropType.Acrylic;
    private string _accentColorHex = "#B8C58D";
    private string _customHexInput = "#B8C58D";
    private string _hexValidationMessage = string.Empty;

    // Behavior
    private double _verticalOffset = 10.0;
    private double _horizontalOffset = 0.0;
    private double _idleWidth = 160.0;
    private double _expandedWidth = 460.0;
    private double _autoCollapseSeconds = 4.0;
    private bool _alwaysOnTop = true;

    // Media
    private bool _mediaEnabled = true;
    private bool _autoPeekOnTrackChange = true;
    private bool _showVisualizer = true;
    private bool _showScrubber = true;

    // Notifications
    private bool _notificationsEnabled = true;
    private bool _privacyMode = false;
    private double _notificationDurationSeconds = 4.5;

    // System HUD
    private bool _showVolume = true;
    private bool _showBrightness = true;
    private bool _showBattery = true;
    private bool _showMicrophoneMute = true;
    private bool _showCapsLock = true;
    private double _hudDurationSeconds = 1.8;

    // Gaming
    private bool _autoDetectFullscreen = true;

    // Performance
    private bool _performanceMode = false;
    private bool _disableAnimations = false;
    private bool _disableBlur = false;

    // Active Profile
    private ProfileType _activeProfile = ProfileType.Custom;

    // Diagnostics properties
    private double _processMemoryMb;
    private string _uptimeString = "00:00:00";
    private readonly DateTime _startTime = DateTime.UtcNow;

    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => SetProperty(ref _selectedTabIndex, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    // Appearance Properties
    public double CornerRadius
    {
        get => _cornerRadius;
        set
        {
            if (SetProperty(ref _cornerRadius, value))
            {
                OnPropertyChanged(nameof(CornerRadiusText));
                ApplyLivePreview();
            }
        }
    }

    public double GlassOpacity
    {
        get => _glassOpacity;
        set
        {
            if (SetProperty(ref _glassOpacity, value))
            {
                OnPropertyChanged(nameof(GlassOpacityText));
                ApplyLivePreview();
            }
        }
    }

    public double BorderOpacity
    {
        get => _borderOpacity;
        set
        {
            if (SetProperty(ref _borderOpacity, value))
            {
                OnPropertyChanged(nameof(BorderOpacityText));
                ApplyLivePreview();
            }
        }
    }

    public bool ShowGlowOnHover
    {
        get => _showGlowOnHover;
        set
        {
            if (SetProperty(ref _showGlowOnHover, value))
            {
                ApplyLivePreview();
            }
        }
    }

    public CoreThemeMode SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (SetProperty(ref _selectedTheme, value))
            {
                OnPropertyChanged(nameof(IsAutoTheme));
                OnPropertyChanged(nameof(IsDarkTheme));
                OnPropertyChanged(nameof(IsLightTheme));
                ApplyLivePreview();
            }
        }
    }

    public bool IsAutoTheme => SelectedTheme == CoreThemeMode.Auto;
    public bool IsDarkTheme => SelectedTheme == CoreThemeMode.Dark;
    public bool IsLightTheme => SelectedTheme == CoreThemeMode.Light;

    public BackdropType SelectedBackdrop
    {
        get => _selectedBackdrop;
        set
        {
            if (SetProperty(ref _selectedBackdrop, value))
            {
                OnPropertyChanged(nameof(IsAcrylicBackdrop));
                OnPropertyChanged(nameof(IsMicaBackdrop));
                OnPropertyChanged(nameof(IsFrostedBackdrop));
                OnPropertyChanged(nameof(IsSolidBackdrop));
                ApplyLivePreview();
            }
        }
    }

    public bool IsAcrylicBackdrop => SelectedBackdrop == BackdropType.Acrylic;
    public bool IsMicaBackdrop => SelectedBackdrop == BackdropType.Mica;
    public bool IsFrostedBackdrop => SelectedBackdrop == BackdropType.FrostedShader;
    public bool IsSolidBackdrop => SelectedBackdrop == BackdropType.TranslucentSolid;

    public string AccentColorHex
    {
        get => _accentColorHex;
        set
        {
            if (SetProperty(ref _accentColorHex, value))
            {
                ApplyLivePreview();
            }
        }
    }

    public string CustomHexInput
    {
        get => _customHexInput;
        set
        {
            if (SetProperty(ref _customHexInput, value))
            {
                ValidateAndApplyCustomHex(value, livePreview: true);
            }
        }
    }

    public string HexValidationMessage
    {
        get => _hexValidationMessage;
        private set => SetProperty(ref _hexValidationMessage, value);
    }

    public bool IsHexValid => !string.IsNullOrEmpty(_hexValidationMessage) && _hexValidationMessage.StartsWith("✓");

    public string CornerRadiusText => $"{CornerRadius:F0} px";
    public string GlassOpacityText => $"{GlassOpacity * 100:F0}%";
    public string BorderOpacityText => $"{BorderOpacity * 100:F0}%";

    public IReadOnlyList<ColorPresetItem> PresetColors { get; } = new List<ColorPresetItem>
    {
        new("Sage Olive", "#B8C58D", "#D4E0B0"),
        new("Electric Blue", "#38BDF8", "#7DD3FC"),
        new("Emerald Mint", "#10B981", "#34D399"),
        new("Cyber Purple", "#A855F7", "#C084FC"),
        new("Sunset Amber", "#F59E0B", "#FBBF24"),
        new("Rose Gold", "#F43F5E", "#FB7185"),
        new("Aqua Azure", "#06B6D4", "#22D3EE"),
        new("Obsidian White", "#E2E8F0", "#FFFFFF")
    };

    // Behavior Properties
    public double VerticalOffset { get => _verticalOffset; set => SetProperty(ref _verticalOffset, value); }
    public double HorizontalOffset { get => _horizontalOffset; set => SetProperty(ref _horizontalOffset, value); }
    public double IdleWidth { get => _idleWidth; set => SetProperty(ref _idleWidth, value); }
    public double ExpandedWidth { get => _expandedWidth; set => SetProperty(ref _expandedWidth, value); }
    public double AutoCollapseSeconds { get => _autoCollapseSeconds; set => SetProperty(ref _autoCollapseSeconds, value); }

    public bool AlwaysOnTop
    {
        get => _alwaysOnTop;
        set
        {
            if (SetProperty(ref _alwaysOnTop, value))
            {
                OnPropertyChanged(nameof(DisplayModeBadgeText));
                OnPropertyChanged(nameof(IsAlwaysOnTopMode));
                OnPropertyChanged(nameof(IsDisplayOnlyMode));
            }
        }
    }

    public string DisplayModeBadgeText => _alwaysOnTop ? "ALWAYS ON TOP" : "DISPLAY ONLY (DESKTOP)";
    public bool IsAlwaysOnTopMode => _alwaysOnTop;
    public bool IsDisplayOnlyMode => !_alwaysOnTop;

    // Media Properties
    public bool MediaEnabled { get => _mediaEnabled; set => SetProperty(ref _mediaEnabled, value); }
    public bool AutoPeekOnTrackChange { get => _autoPeekOnTrackChange; set => SetProperty(ref _autoPeekOnTrackChange, value); }
    public bool ShowVisualizer { get => _showVisualizer; set => SetProperty(ref _showVisualizer, value); }
    public bool ShowScrubber { get => _showScrubber; set => SetProperty(ref _showScrubber, value); }

    // Notifications Properties
    public bool NotificationsEnabled { get => _notificationsEnabled; set => SetProperty(ref _notificationsEnabled, value); }
    public bool PrivacyMode { get => _privacyMode; set => SetProperty(ref _privacyMode, value); }
    public double NotificationDurationSeconds { get => _notificationDurationSeconds; set => SetProperty(ref _notificationDurationSeconds, value); }

    // System HUD Properties
    public bool ShowVolume { get => _showVolume; set => SetProperty(ref _showVolume, value); }
    public bool ShowBrightness { get => _showBrightness; set => SetProperty(ref _showBrightness, value); }
    public bool ShowBattery { get => _showBattery; set => SetProperty(ref _showBattery, value); }
    public bool ShowMicrophoneMute { get => _showMicrophoneMute; set => SetProperty(ref _showMicrophoneMute, value); }
    public bool ShowCapsLock { get => _showCapsLock; set => SetProperty(ref _showCapsLock, value); }
    public double HudDurationSeconds { get => _hudDurationSeconds; set => SetProperty(ref _hudDurationSeconds, value); }

    // Gaming Properties
    public bool AutoDetectFullscreen { get => _autoDetectFullscreen; set => SetProperty(ref _autoDetectFullscreen, value); }

    // Performance Properties
    public bool PerformanceMode { get => _performanceMode; set => SetProperty(ref _performanceMode, value); }
    public bool DisableAnimations { get => _disableAnimations; set => SetProperty(ref _disableAnimations, value); }
    public bool DisableBlur { get => _disableBlur; set => SetProperty(ref _disableBlur, value); }

    public ProfileType ActiveProfile
    {
        get => _activeProfile;
        set => SetProperty(ref _activeProfile, value);
    }

    // Diagnostics Properties
    public double ProcessMemoryMb
    {
        get => _processMemoryMb;
        private set => SetProperty(ref _processMemoryMb, value);
    }

    public string UptimeString
    {
        get => _uptimeString;
        private set => SetProperty(ref _uptimeString, value);
    }

    public string OsVersionInfo => $"{Environment.OSVersion.VersionString} ({(Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit")})";
    public string AppVersionInfo => "1.0.0 (Production)";
    public string DeveloperInfo => "sriharee(Kakashi)";

    public ObservableCollection<PluginItem> FilteredPlugins
    {
        get => _filteredPlugins;
        private set => SetProperty(ref _filteredPlugins, value);
    }

    public string PluginSearchQuery
    {
        get => _pluginSearchQuery;
        set
        {
            if (SetProperty(ref _pluginSearchQuery, value))
            {
                ApplyPluginFilter();
            }
        }
    }

    public PluginCategory SelectedPluginCategory
    {
        get => _selectedPluginCategory;
        set
        {
            if (SetProperty(ref _selectedPluginCategory, value))
            {
                ApplyPluginFilter();
            }
        }
    }

    public ICommand SaveCommand { get; }
    public ICommand ResetDefaultsCommand { get; }
    public ICommand ApplyProfileCommand { get; }
    public ICommand RefreshDiagnosticsCommand { get; }
    public ICommand FilterCategoryCommand { get; }
    public ICommand TogglePluginCommand { get; }
    public ICommand RunPluginCommand { get; }
    public ICommand SelectThemeCommand { get; }
    public ICommand SelectBackdropCommand { get; }
    public ICommand SelectPresetColorCommand { get; }
    public ICommand ApplyCustomHexCommand { get; }

    public SettingsViewModel(IConfigService configService, ILogService? logger = null)
    {
        _configService = configService;
        _logger = logger;

        SelectPresetColorCommand = new RelayCommand(colorParam =>
        {
            string? hex = (colorParam as ColorPresetItem)?.Hex ?? colorParam?.ToString();
            if (!string.IsNullOrWhiteSpace(hex))
            {
                CustomHexInput = hex;
                AccentColorHex = hex;
                StatusMessage = $"Accent color updated to {hex}";
            }
        });

        SelectThemeCommand = new RelayCommand(themeParam =>
        {
            if (themeParam is CoreThemeMode tm)
            {
                SelectedTheme = tm;
            }
            else if (Enum.TryParse<CoreThemeMode>(themeParam?.ToString(), out var parsedTm))
            {
                SelectedTheme = parsedTm;
            }
        });

        SelectBackdropCommand = new RelayCommand(bdParam =>
        {
            if (bdParam is BackdropType bt)
            {
                SelectedBackdrop = bt;
            }
            else if (Enum.TryParse<BackdropType>(bdParam?.ToString(), out var parsedBt))
            {
                SelectedBackdrop = parsedBt;
            }
        });

        ApplyCustomHexCommand = new RelayCommand(_ =>
        {
            ValidateAndApplyCustomHex(CustomHexInput, livePreview: true);
        });

        FilterCategoryCommand = new RelayCommand(catParam =>
        {
            if (catParam is PluginCategory cat)
            {
                SelectedPluginCategory = cat;
            }
            else if (Enum.TryParse<PluginCategory>(catParam?.ToString(), out var parsedCat))
            {
                SelectedPluginCategory = parsedCat;
            }
        });

        TogglePluginCommand = new RelayCommand(pluginParam =>
        {
            if (pluginParam is PluginItem plugin)
            {
                _pluginStates[plugin.Id] = plugin.IsEnabled;
                StatusMessage = $"{plugin.Name} is now {(plugin.IsEnabled ? "Enabled" : "Disabled")}.";
            }
        });

        RunPluginCommand = new RelayCommand(pluginParam =>
        {
            if (pluginParam is PluginItem plugin)
            {
                string msg = PluginLauncherService.ExecutePlugin(plugin);
                StatusMessage = msg;
            }
        });

        LoadFromSettings(_configService.CurrentSettings);

        SaveCommand = new RelayCommand(async _ => await SaveSettingsAsync());
        ResetDefaultsCommand = new RelayCommand(ResetDefaults);
        ApplyProfileCommand = new RelayCommand(profileParam =>
        {
            if (profileParam is ProfileType pt)
            {
                ApplyProfile(pt);
            }
        });
        RefreshDiagnosticsCommand = new RelayCommand(UpdateDiagnostics);

        UpdateDiagnostics();
    }

    public void LoadFromSettings(AppSettings s)
    {
        _activeProfile = s.ActiveProfile;

        // Appearance
        _cornerRadius = s.Appearance.CornerRadius;
        _glassOpacity = s.Appearance.GlassOpacity;
        _borderOpacity = s.Appearance.BorderOpacity;
        _showGlowOnHover = s.Appearance.ShowGlowOnHover;
        _selectedTheme = s.Appearance.Theme;
        _selectedBackdrop = s.Appearance.Backdrop;
        _accentColorHex = string.IsNullOrWhiteSpace(s.Appearance.AccentColorHex) ? "#B8C58D" : s.Appearance.AccentColorHex;
        _customHexInput = _accentColorHex;
        ThemeManager.ApplyAppearance(s.Appearance);

        // Behavior
        _verticalOffset = s.Behavior.VerticalOffset;
        _horizontalOffset = s.Behavior.HorizontalOffset;
        _idleWidth = s.Behavior.IdleWidth;
        _expandedWidth = s.Behavior.ExpandedWidth;
        _autoCollapseSeconds = s.Behavior.AutoCollapseSeconds;
        _alwaysOnTop = s.Behavior.AlwaysOnTop;

        // Media
        _mediaEnabled = s.Media.Enabled;
        _autoPeekOnTrackChange = s.Media.AutoPeekOnTrackChange;
        _showVisualizer = s.Media.ShowVisualizer;
        _showScrubber = s.Media.ShowScrubber;

        // Notifications
        _notificationsEnabled = s.Notifications.Enabled;
        _privacyMode = s.Notifications.PrivacyMode;
        _notificationDurationSeconds = s.Notifications.DisplayDurationSeconds;

        // System HUD
        _showVolume = s.SystemHud.ShowVolume;
        _showBrightness = s.SystemHud.ShowBrightness;
        _showBattery = s.SystemHud.ShowBattery;
        _showMicrophoneMute = s.SystemHud.ShowMicrophoneMute;
        _showCapsLock = s.SystemHud.ShowCapsLock;
        _hudDurationSeconds = s.SystemHud.HudDurationSeconds;

        // Gaming
        _autoDetectFullscreen = s.Gaming.AutoDetectFullscreen;

        // Performance
        _performanceMode = s.Performance.PerformanceMode;
        _disableAnimations = s.Performance.DisableAnimations;
        _disableBlur = s.Performance.DisableBlur;

        // Plugins initialization
        _pluginStates.Clear();
        if (s.PluginStates != null)
        {
            foreach (var kvp in s.PluginStates)
            {
                _pluginStates[kvp.Key] = kvp.Value;
            }
        }

        _allPlugins.Clear();
        _allPlugins.AddRange(PluginCatalogService.GetPluginsWithSettings(_pluginStates));
        ApplyPluginFilter();

        OnPropertyChanged(string.Empty);
    }

    private void ApplyPluginFilter()
    {
        var query = _pluginSearchQuery?.Trim().ToLowerInvariant() ?? string.Empty;
        var filtered = _allPlugins.Where(p =>
        {
            bool matchesCategory = _selectedPluginCategory == PluginCategory.All || p.Category == _selectedPluginCategory;
            if (!matchesCategory) return false;

            if (string.IsNullOrEmpty(query)) return true;

            return p.Name.ToLowerInvariant().Contains(query) ||
                   p.Description.ToLowerInvariant().Contains(query) ||
                   p.Author.ToLowerInvariant().Contains(query) ||
                   p.TechStack.ToLowerInvariant().Contains(query);
        }).ToList();

        FilteredPlugins = new ObservableCollection<PluginItem>(filtered);
    }

    private void ApplyLivePreview()
    {
        var tempAppearance = new AppearanceSettings
        {
            CornerRadius = _cornerRadius,
            GlassOpacity = _glassOpacity,
            BorderOpacity = _borderOpacity,
            ShowGlowOnHover = _showGlowOnHover,
            Theme = _selectedTheme,
            Backdrop = _selectedBackdrop,
            AccentColorHex = _accentColorHex
        };
        ThemeManager.ApplyAppearance(tempAppearance);
    }

    private void ValidateAndApplyCustomHex(string? input, bool livePreview)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            HexValidationMessage = "Enter #RRGGBB";
            OnPropertyChanged(nameof(IsHexValid));
            return;
        }

        string raw = input.Trim().TrimStart('#');
        if (raw.Length != 3 && raw.Length != 6 && raw.Length != 8)
        {
            HexValidationMessage = "Format: #RRGGBB";
            OnPropertyChanged(nameof(IsHexValid));
            return;
        }

        if (!Regex.IsMatch(raw, "^[0-9a-fA-F]+$"))
        {
            HexValidationMessage = "Invalid hex code";
            OnPropertyChanged(nameof(IsHexValid));
            return;
        }

        HexValidationMessage = "✓ Valid";
        OnPropertyChanged(nameof(IsHexValid));
        string formattedHex = "#" + raw.ToUpperInvariant();
        _accentColorHex = formattedHex;
        OnPropertyChanged(nameof(AccentColorHex));

        if (livePreview)
        {
            ApplyLivePreview();
        }
    }

    public AppSettings BuildSettings()
    {
        var current = _configService.CurrentSettings;
        return current with
        {
            ActiveProfile = _activeProfile,
            PluginStates = new Dictionary<string, bool>(_pluginStates),
            Appearance = current.Appearance with
            {
                CornerRadius = _cornerRadius,
                GlassOpacity = _glassOpacity,
                BorderOpacity = _borderOpacity,
                ShowGlowOnHover = _showGlowOnHover,
                Theme = _selectedTheme,
                Backdrop = _selectedBackdrop,
                AccentColorHex = _accentColorHex
            },
            Behavior = current.Behavior with
            {
                VerticalOffset = _verticalOffset,
                HorizontalOffset = _horizontalOffset,
                IdleWidth = _idleWidth,
                ExpandedWidth = _expandedWidth,
                AutoCollapseSeconds = _autoCollapseSeconds,
                AlwaysOnTop = _alwaysOnTop
            },
            Media = current.Media with
            {
                Enabled = _mediaEnabled,
                AutoPeekOnTrackChange = _autoPeekOnTrackChange,
                ShowVisualizer = _showVisualizer,
                ShowScrubber = _showScrubber
            },
            Notifications = current.Notifications with
            {
                Enabled = _notificationsEnabled,
                PrivacyMode = _privacyMode,
                DisplayDurationSeconds = _notificationDurationSeconds
            },
            SystemHud = current.SystemHud with
            {
                ShowVolume = _showVolume,
                ShowBrightness = _showBrightness,
                ShowBattery = _showBattery,
                ShowMicrophoneMute = _showMicrophoneMute,
                ShowCapsLock = _showCapsLock,
                HudDurationSeconds = _hudDurationSeconds
            },
            Gaming = current.Gaming with
            {
                AutoDetectFullscreen = _autoDetectFullscreen
            },
            Performance = current.Performance with
            {
                PerformanceMode = _performanceMode,
                DisableAnimations = _disableAnimations,
                DisableBlur = _disableBlur
            }
        };
    }

    public async Task SaveSettingsAsync()
    {
        var settingsToSave = BuildSettings();
        bool success = await _configService.SaveSettingsAsync(settingsToSave);
        StatusMessage = success ? "Settings saved successfully!" : "Failed to save settings.";
        _logger?.Info("Settings saved from Settings UI.");
    }

    public void ResetDefaults()
    {
        var defaults = _configService.ResetToDefaults();
        LoadFromSettings(defaults);
        _ = SaveSettingsAsync();
        StatusMessage = "Reset to default settings.";
    }

    public void ApplyProfile(ProfileType profileType)
    {
        _activeProfile = profileType;

        switch (profileType)
        {
            case ProfileType.Minimal:
                IdleWidth = 130;
                MediaEnabled = false;
                PerformanceMode = false;
                break;
            case ProfileType.Gaming:
                AutoDetectFullscreen = true;
                PerformanceMode = true;
                DisableAnimations = true;
                NotificationsEnabled = false;
                break;
            case ProfileType.Work:
                IdleWidth = 170;
                MediaEnabled = true;
                NotificationsEnabled = true;
                PrivacyMode = true;
                break;
            case ProfileType.BatterySaver:
                PerformanceMode = true;
                DisableBlur = true;
                DisableAnimations = true;
                break;
            case ProfileType.Custom:
                break;
        }

        _ = SaveSettingsAsync();
        StatusMessage = $"Profile '{profileType}' applied.";
    }

    public void UpdateDiagnostics()
    {
        try
        {
            using var proc = Process.GetCurrentProcess();
            ProcessMemoryMb = Math.Round(proc.WorkingSet64 / (1024.0 * 1024.0), 1);
            var uptime = DateTime.UtcNow - _startTime;
            UptimeString = $"{uptime.Hours:D2}:{uptime.Minutes:D2}:{uptime.Seconds:D2}";
        }
        catch
        {
            // Ignore diagnostics query error
        }
    }
}
