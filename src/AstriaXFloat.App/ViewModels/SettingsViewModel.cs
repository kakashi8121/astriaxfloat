using System.Diagnostics;
using System.Windows.Input;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.App.ViewModels;

public sealed class SettingsViewModel : ViewModelBase
{
    private readonly IConfigService _configService;
    private readonly ILogService? _logger;

    private int _selectedTabIndex = 0;
    private AppSettings _workingSettings;
    private string _statusMessage = "Ready";

    // Diagnostics properties
    private double _processMemoryMb;
    private string _uptimeString = "00:00:00";
    private readonly DateTime _startTime = DateTime.UtcNow;

    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => SetProperty(ref _selectedTabIndex, value);
    }

    public AppSettings WorkingSettings
    {
        get => _workingSettings;
        set => SetProperty(ref _workingSettings, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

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

    public ICommand SaveCommand { get; }
    public ICommand ResetDefaultsCommand { get; }
    public ICommand ApplyProfileCommand { get; }
    public ICommand RefreshDiagnosticsCommand { get; }

    public SettingsViewModel(IConfigService configService, ILogService? logger = null)
    {
        _configService = configService;
        _logger = logger;
        _workingSettings = _configService.CurrentSettings;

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

    public async Task SaveSettingsAsync()
    {
        bool success = await _configService.SaveSettingsAsync(WorkingSettings);
        StatusMessage = success ? "Settings saved successfully!" : "Failed to save settings.";
        _logger?.Info("Settings saved from Settings UI.");
    }

    public void ResetDefaults()
    {
        WorkingSettings = _configService.ResetToDefaults();
        StatusMessage = "Reset to default settings.";
    }

    public void ApplyProfile(ProfileType profileType)
    {
        WorkingSettings = profileType switch
        {
            ProfileType.Minimal => WorkingSettings with
            {
                ActiveProfile = ProfileType.Minimal,
                Behavior = WorkingSettings.Behavior with { IdleWidth = 130, IdleHeight = 28 },
                Media = WorkingSettings.Media with { Enabled = false },
                Performance = WorkingSettings.Performance with { PerformanceMode = false }
            },
            ProfileType.Gaming => WorkingSettings with
            {
                ActiveProfile = ProfileType.Gaming,
                Gaming = WorkingSettings.Gaming with { AutoDetectFullscreen = true, Action = FullscreenAction.Hide },
                Performance = WorkingSettings.Performance with { PerformanceMode = true, DisableAnimations = true },
                Notifications = WorkingSettings.Notifications with { Enabled = false }
            },
            ProfileType.Work => WorkingSettings with
            {
                ActiveProfile = ProfileType.Work,
                Behavior = WorkingSettings.Behavior with { IdleWidth = 170, IdleHeight = 34 },
                Media = WorkingSettings.Media with { Enabled = true },
                Notifications = WorkingSettings.Notifications with { Enabled = true, PrivacyMode = true }
            },
            ProfileType.BatterySaver => WorkingSettings with
            {
                ActiveProfile = ProfileType.BatterySaver,
                Appearance = WorkingSettings.Appearance with { Backdrop = BackdropType.TranslucentSolid },
                Performance = WorkingSettings.Performance with { PerformanceMode = true, DisableBlur = true, DisableAnimations = true }
            },
            _ => WorkingSettings with { ActiveProfile = ProfileType.Custom }
        };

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
