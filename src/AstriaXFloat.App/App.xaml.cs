using System.Diagnostics;
using System.Threading;
using System.Windows;
using AstriaXFloat.App.Services;
using AstriaXFloat.App.ViewModels;
using AstriaXFloat.App.Views;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;
using AstriaXFloat.Platform.Services;

namespace AstriaXFloat.App;

public partial class App : System.Windows.Application
{
    private static Mutex? _singleInstanceMutex;
    private static bool _ownsMutex;
    private const string MutexName = "AstriaXFloat_SingleInstance_Mutex_sriharee";

    private ILogService? _logger;
    private IConfigService? _configService;
    private IIslandStateMachine? _stateMachine;
    private IMediaMonitorService? _mediaService;
    private IAudioMonitorService? _audioService;
    private IPowerMonitorService? _powerService;
    private IFullscreenDetector? _fullscreenDetector;
    private IHotkeyService? _hotkeyService;
    private IKeepAwakeService? _keepAwakeService;

    private IslandViewModel? _islandViewModel;
    private IslandWindow? _islandWindow;
    private SettingsViewModel? _settingsViewModel;
    private SettingsWindow? _settingsWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 1. Initialize Logger & Global Exception Handling first so nothing is lost
        _logger = new FileLoggerService();
        _logger.Info("Starting AstriaXFloat (Dynamic Windows Experience)...");

        AppDomain.CurrentDomain.UnhandledException += (s, args) =>
        {
            _logger.Error("Unhandled AppDomain Exception", args.ExceptionObject as Exception);
        };
        DispatcherUnhandledException += (s, args) =>
        {
            _logger.Error("Unhandled Dispatcher Exception", args.Exception);
            args.Handled = true; // Prevent app crash
        };

        // 2. Single Instance Check with abandoned mutex resilience
        try
        {
            _singleInstanceMutex = new Mutex(true, MutexName, out bool isNewInstance);
            _ownsMutex = isNewInstance;
            if (!isNewInstance)
            {
                try
                {
                    _ownsMutex = _singleInstanceMutex.WaitOne(TimeSpan.FromMilliseconds(500), false);
                }
                catch (AbandonedMutexException)
                {
                    _ownsMutex = true;
                }

                if (!_ownsMutex)
                {
                    _logger.Warning("Another instance is already running; shutting down this instance.");
                    MessageBox.Show(
                        "AstriaXFloat is already running in the background. Check your system tray.",
                        "AstriaXFloat",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    Shutdown();
                    return;
                }
            }
        }
        catch (AbandonedMutexException)
        {
            _ownsMutex = true;
        }

        // 3. Initialize Core Services
        _configService = new ResilientConfigService(logger: _logger);
        _stateMachine = new IslandStateMachine(_logger);

        // Apply saved theme, accent color, and glass opacity to resources
        ThemeManager.ApplyAppearance(_configService.CurrentSettings.Appearance);

        // 4. Initialize Platform Services
        _mediaService = new WinRtMediaMonitorService(_logger);
        _audioService = new CoreAudioVolumeMonitor(_logger);
        _powerService = new WindowsPowerMonitor(_logger);
        _fullscreenDetector = new WinEventGameDetector(_logger);
        _hotkeyService = new Win32HotkeyService(_logger);
        _keepAwakeService = new KeepAwakeService(_logger);

        // 5. Initialize Settings View & Model
        _settingsViewModel = new SettingsViewModel(_configService, _logger);
        _settingsWindow = new SettingsWindow(_settingsViewModel);

        // 6. Initialize Main Island View & Model
        _islandViewModel = new IslandViewModel(
            _configService,
            _stateMachine,
            _mediaService,
            _powerService,
            _audioService,
            _keepAwakeService,
            OpenSettings,
            _logger);

        _islandWindow = new IslandWindow(
            _islandViewModel,
            _configService,
            _hotkeyService,
            _powerService,
            OpenSettings,
            RestartApplication,
            ExitApplication);

        // 7. Wire Event Pipeline (Zero Polling Architecture)
        WireEventPipeline();

        // 8. Start Background Watchers
        _ = _mediaService.StartAsync();
        _audioService.Start();
        _powerService.Start();
        _fullscreenDetector.Start();

        // 9. Show Island Window
        _islandWindow.Show();

        // 10. Smooth Welcome Peek so user immediately sees the Dynamic Island anchored at the top
        _stateMachine.RequestState(
            IslandState.HoverPeek,
            StatePriority.HoverPeek,
            null,
            TimeSpan.FromSeconds(2.8));

        _logger.Info("AstriaXFloat initialized and displayed successfully.");
    }

    private void WireEventPipeline()
    {
        if (_audioService != null)
        {
            _audioService.VolumeChanged += (s, args) =>
            {
                var settings = _configService?.CurrentSettings;
                if (settings?.SystemHud.ShowVolume != true) return;

                var hudEvent = new SystemHudEvent
                {
                    Type = HudEventType.Volume,
                    Title = args.IsMuted ? "Volume Muted" : "Volume",
                    Subtitle = args.IsMuted ? "Muted" : $"{args.VolumeLevel * 100:F0}%",
                    IconGlyph = args.IsMuted ? "🔇" : (args.VolumeLevel > 0.5f ? "🔊" : "🔉"),
                    Value = args.VolumeLevel * 100.0,
                    ShowProgressBar = !args.IsMuted,
                    DurationSeconds = settings.SystemHud.HudDurationSeconds
                };

                _stateMachine?.RequestState(
                    IslandState.SystemHud,
                    StatePriority.SystemHud,
                    hudEvent,
                    TimeSpan.FromSeconds(hudEvent.DurationSeconds));
            };
        }

        if (_powerService != null)
        {
            _powerService.PowerStatusChanged += (s, args) =>
            {
                var settings = _configService?.CurrentSettings;
                if (settings?.SystemHud.ShowBattery != true) return;

                var hudEvent = new SystemHudEvent
                {
                    Type = HudEventType.Battery,
                    Title = args.IsCharging ? "Battery Charging" : "Battery",
                    Subtitle = $"{args.BatteryPercent}%",
                    IconGlyph = args.IsCharging ? "⚡" : "🔋",
                    Value = args.BatteryPercent,
                    ShowProgressBar = true,
                    DurationSeconds = settings.SystemHud.HudDurationSeconds
                };

                _stateMachine?.RequestState(
                    IslandState.SystemHud,
                    StatePriority.SystemHud,
                    hudEvent,
                    TimeSpan.FromSeconds(hudEvent.DurationSeconds));
            };
        }

        if (_mediaService != null)
        {
            _mediaService.TrackChanged += (s, track) =>
            {
                var settings = _configService?.CurrentSettings;
                if (settings?.Media.Enabled != true) return;

                if (track.IsPlaying && settings.Media.AutoPeekOnTrackChange)
                {
                    if (_stateMachine?.CurrentState == IslandState.Idle)
                    {
                        _stateMachine.RequestState(
                            IslandState.Media,
                            StatePriority.Media,
                            track,
                            TimeSpan.FromSeconds(3.5));
                    }
                }
            };
        }

        if (_fullscreenDetector != null)
        {
            _fullscreenDetector.FullscreenChanged += (s, args) =>
            {
                var settings = _configService?.CurrentSettings;
                if (settings?.Gaming.AutoDetectFullscreen != true) return;

                Dispatcher.InvokeAsync(() =>
                {
                    if (args.IsFullscreen)
                    {
                        if (settings.Gaming.Action == FullscreenAction.Hide)
                        {
                            _islandViewModel?.SetVisibility(false);
                        }
                    }
                    else
                    {
                        _islandViewModel?.SetVisibility(true);
                    }
                });
            };
        }

        if (_hotkeyService != null)
        {
            _hotkeyService.HotkeyPressed += (s, action) =>
            {
                Dispatcher.InvokeAsync(() =>
                {
                    switch (action)
                    {
                        case HotkeyAction.ToggleExpanded:
                            _islandViewModel?.ToggleExpanded();
                            break;
                        case HotkeyAction.TogglePlayPause:
                            _ = _mediaService?.PlayPauseAsync();
                            break;
                        case HotkeyAction.ToggleMicMute:
                            _audioService?.ToggleMute();
                            break;
                        case HotkeyAction.ToggleVisibility:
                            if (_islandViewModel != null)
                            {
                                _islandViewModel.SetVisibility(!_islandViewModel.IsHidden);
                            }
                            break;
                        case HotkeyAction.TogglePerformanceMode:
                            if (_configService != null)
                            {
                                var perf = _configService.CurrentSettings.Performance;
                                var updated = _configService.CurrentSettings with
                                {
                                    Performance = perf with { PerformanceMode = !perf.PerformanceMode }
                                };
                                _ = _configService.SaveSettingsAsync(updated);
                            }
                            break;
                    }
                });
            };
        }
    }

    public void OpenSettings()
    {
        Dispatcher.InvokeAsync(() =>
        {
            if (_settingsWindow == null || _settingsViewModel == null)
            {
                _settingsViewModel = new SettingsViewModel(_configService!, _logger);
                _settingsWindow = new SettingsWindow(_settingsViewModel);
                _settingsWindow.Closed += (_, _) =>
                {
                    _settingsWindow = null;
                    _settingsViewModel = null;
                };
            }

            if (_configService != null)
            {
                _settingsViewModel.LoadFromSettings(_configService.CurrentSettings);
            }

            _settingsWindow.Show();
            _settingsWindow.Activate();
            if (_settingsWindow.WindowState == WindowState.Minimized)
            {
                _settingsWindow.WindowState = WindowState.Normal;
            }
        });
    }

    public void RestartApplication()
    {
        try
        {
            string? exe = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(exe))
            {
                Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            _logger?.Error("Failed to restart application", ex);
        }
        finally
        {
            ExitApplication();
        }
    }

    public void ExitApplication()
    {
        _logger?.Info("AstriaXFloat exiting cleanly.");
        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        try
        {
            _fullscreenDetector?.Dispose();
            _audioService?.Dispose();
            _powerService?.Dispose();
            _hotkeyService?.Dispose();
            if (_mediaService != null)
            {
                _mediaService.DisposeAsync().AsTask().Wait(1000);
            }
            if (_stateMachine is IDisposable smd)
            {
                smd.Dispose();
            }
            if (_ownsMutex && _singleInstanceMutex != null)
            {
                _singleInstanceMutex.ReleaseMutex();
            }
            _singleInstanceMutex?.Dispose();
        }
        catch
        {
            // Ignore exit disposal exceptions
        }

        base.OnExit(e);
    }
}
