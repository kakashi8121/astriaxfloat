using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using AstriaXFloat.App.Services;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;
using AstriaXFloat.Platform.Services;

namespace AstriaXFloat.App.ViewModels;

public sealed class ExpandedDashboardViewModel : ViewModelBase
{
    private readonly IConfigService _configService;
    private readonly IIslandStateMachine _stateMachine;
    private readonly IAudioMonitorService _audioService;
    private readonly IKeepAwakeService _keepAwakeService;
    private readonly Action _openSettingsAction;

    // Pagination (0 = Page 1, 1 = Page 2, 2 = Page 3: Plugins)
    private int _currentPage = 0;

    // Dynamic Hover Name Banner
    private string _hoveredOptionName = string.Empty;
    private string _hoveredOptionDescription = string.Empty;
    private bool _isOptionHovered;

    // Page 1: To-Do, Counter, Storage, Calendar
    private int _todoCount = 2;
    private string _todoTitle = "Ship the d...";
    private double _diskFreeGb = 220;
    private double _diskUsedPercent = 77;
    private int _counterValue = 3;
    private string _dayOfWeekShort = DateTime.Now.ToString("ddd").ToUpperInvariant();
    private string _dayOfMonth = DateTime.Now.ToString("dd");

    // Page 2: Pomodoro Timer, Coffee Keep-Awake, Clipboard, Notes
    private TimeSpan _timerRemaining = TimeSpan.FromMinutes(25);
    private bool _isTimerRunning;
    private readonly DispatcherTimer _pomodoroTimer;

    private bool _isCoffeeActive;
    private string _clipboardPreview = "Copy something";
    private string _notesText = "Write something";

    // Page 3: Enabled Plugins & Tools
    private ObservableCollection<PluginItem> _enabledPlugins = new();

    public int CurrentPage
    {
        get => _currentPage;
        set
        {
            int clamped = Math.Clamp(value, 0, 2);
            if (SetProperty(ref _currentPage, clamped))
            {
                OnPropertyChanged(nameof(IsPage1));
                OnPropertyChanged(nameof(IsPage2));
                OnPropertyChanged(nameof(IsPage3));
                OnPropertyChanged(nameof(ActiveBannerText));
            }
        }
    }

    public bool IsPage1 => CurrentPage == 0;
    public bool IsPage2 => CurrentPage == 1;
    public bool IsPage3 => CurrentPage == 2;

    // Hover Banner Properties
    public string HoveredOptionName
    {
        get => _hoveredOptionName;
        private set => SetProperty(ref _hoveredOptionName, value);
    }

    public string HoveredOptionDescription
    {
        get => _hoveredOptionDescription;
        private set => SetProperty(ref _hoveredOptionDescription, value);
    }

    public bool IsOptionHovered
    {
        get => _isOptionHovered;
        private set => SetProperty(ref _isOptionHovered, value);
    }

    public string ActiveBannerText
    {
        get
        {
            if (IsOptionHovered && !string.IsNullOrWhiteSpace(HoveredOptionName))
            {
                return string.IsNullOrWhiteSpace(HoveredOptionDescription)
                    ? HoveredOptionName
                    : $"{HoveredOptionName} · {HoveredOptionDescription}";
            }

            return CurrentPage switch
            {
                1 => "Media · title, art and controls for what is playing",
                2 => "Plugins · browse, launch, and customize all 45 tools",
                _ => "System & Workspace · quick controls, counters and calendar"
            };
        }
    }

    public ObservableCollection<PluginItem> EnabledPlugins
    {
        get => _enabledPlugins;
        private set => SetProperty(ref _enabledPlugins, value);
    }

    // Page 1 Properties
    public int TodoCount
    {
        get => _todoCount;
        set => SetProperty(ref _todoCount, value);
    }

    public string TodoTitle
    {
        get => _todoTitle;
        set => SetProperty(ref _todoTitle, value);
    }

    public double DiskFreeGb
    {
        get => _diskFreeGb;
        set => SetProperty(ref _diskFreeGb, value);
    }

    public double DiskUsedPercent
    {
        get => _diskUsedPercent;
        set => SetProperty(ref _diskUsedPercent, value);
    }

    public int CounterValue
    {
        get => _counterValue;
        set => SetProperty(ref _counterValue, value);
    }

    public string DayOfWeekShort
    {
        get => _dayOfWeekShort;
        set => SetProperty(ref _dayOfWeekShort, value);
    }

    public string DayOfMonth
    {
        get => _dayOfMonth;
        set => SetProperty(ref _dayOfMonth, value);
    }

    public bool IsMicMuted => _audioService.IsMuted;

    // Page 2 Properties
    public string TimerDisplay => $"{_timerRemaining.Minutes:D2}:{_timerRemaining.Seconds:D2}";

    public bool IsTimerRunning
    {
        get => _isTimerRunning;
        set => SetProperty(ref _isTimerRunning, value);
    }

    public bool IsCoffeeActive
    {
        get => _isCoffeeActive;
        set => SetProperty(ref _isCoffeeActive, value);
    }

    public string ClipboardPreview
    {
        get => _clipboardPreview;
        set => SetProperty(ref _clipboardPreview, value);
    }

    public string NotesText
    {
        get => _notesText;
        set => SetProperty(ref _notesText, value);
    }

    public MediaViewModel Media { get; }

    // Commands
    public ICommand NextPageCommand { get; }
    public ICommand PreviousPageCommand { get; }
    public ICommand SetPageCommand { get; }

    public ICommand HoverOptionCommand { get; }
    public ICommand LeaveOptionCommand { get; }
    public ICommand RunPluginCommand { get; }

    public ICommand IncrementCounterCommand { get; }
    public ICommand DecrementCounterCommand { get; }
    public ICommand ToggleTodoCommand { get; }

    public ICommand ToggleTimerCommand { get; }
    public ICommand AddTimerMinuteCommand { get; }
    public ICommand SubtractTimerMinuteCommand { get; }

    public ICommand ToggleCoffeeCommand { get; }
    public ICommand OpenSettingsCommand { get; }
    public ICommand ToggleMicMuteCommand { get; }
    public ICommand CollapseCommand { get; }

    public ICommand LaunchCalculatorCommand { get; }
    public ICommand LaunchSnippingToolCommand { get; }
    public ICommand LaunchNotepadCommand { get; }
    public ICommand LaunchTaskManagerCommand { get; }
    public ICommand LaunchPasswordGeneratorCommand { get; }
    public ICommand LaunchDiceCommand { get; }
    public ICommand LaunchPingCheckCommand { get; }
    public ICommand LaunchDisplayModeCommand { get; }
    public ICommand LaunchDesktopsCommand { get; }

    public ExpandedDashboardViewModel(
        IConfigService configService,
        IIslandStateMachine stateMachine,
        MediaViewModel mediaViewModel,
        IAudioMonitorService audioService,
        IKeepAwakeService keepAwakeService,
        Action openSettingsAction)
    {
        _configService = configService;
        _stateMachine = stateMachine;
        _audioService = audioService;
        _keepAwakeService = keepAwakeService;
        _openSettingsAction = openSettingsAction;
        Media = mediaViewModel;

        // Pomodoro Timer
        _pomodoroTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _pomodoroTimer.Tick += OnPomodoroTick;

        // Navigation across 3 pages
        NextPageCommand = new RelayCommand(() => CurrentPage = (CurrentPage + 1) % 3);
        PreviousPageCommand = new RelayCommand(() => CurrentPage = CurrentPage == 0 ? 2 : CurrentPage - 1);
        SetPageCommand = new RelayCommand(p =>
        {
            if (p is int page) CurrentPage = page;
            else if (int.TryParse(p?.ToString(), out int parsed)) CurrentPage = parsed;
        });

        // Hover Context Banners
        HoverOptionCommand = new RelayCommand(p =>
        {
            if (p is string str)
            {
                var parts = str.Split('|');
                SetHover(parts[0], parts.Length > 1 ? parts[1] : string.Empty);
            }
        });
        LeaveOptionCommand = new RelayCommand(ClearHover);

        // Plugin Execution
        RunPluginCommand = new RelayCommand(p =>
        {
            if (p is PluginItem plugin)
            {
                string res = PluginLauncherService.ExecutePlugin(plugin);
                SetHover(plugin.Name, res);
            }
        });

        // Widget Actions
        IncrementCounterCommand = new RelayCommand(() => CounterValue++);
        DecrementCounterCommand = new RelayCommand(() => CounterValue = Math.Max(0, CounterValue - 1));
        ToggleTodoCommand = new RelayCommand(() =>
        {
            TodoCount = TodoCount > 0 ? TodoCount - 1 : 3;
            TodoTitle = TodoCount == 0 ? "All completed!" : "Ship the d...";
        });

        ToggleTimerCommand = new RelayCommand(() =>
        {
            if (IsTimerRunning)
            {
                _pomodoroTimer.Stop();
                IsTimerRunning = false;
            }
            else
            {
                _pomodoroTimer.Start();
                IsTimerRunning = true;
            }
        });

        AddTimerMinuteCommand = new RelayCommand(() =>
        {
            _timerRemaining = _timerRemaining.Add(TimeSpan.FromMinutes(5));
            OnPropertyChanged(nameof(TimerDisplay));
        });

        SubtractTimerMinuteCommand = new RelayCommand(() =>
        {
            if (_timerRemaining.TotalMinutes > 5)
            {
                _timerRemaining = _timerRemaining.Subtract(TimeSpan.FromMinutes(5));
                OnPropertyChanged(nameof(TimerDisplay));
            }
        });

        ToggleCoffeeCommand = new RelayCommand(() =>
        {
            _keepAwakeService.Toggle();
            IsCoffeeActive = _keepAwakeService.IsKeepAwakeActive;
        });

        OpenSettingsCommand = new RelayCommand(_openSettingsAction);
        ToggleMicMuteCommand = new RelayCommand(() =>
        {
            _audioService.ToggleMute();
            OnPropertyChanged(nameof(IsMicMuted));
        });
        CollapseCommand = new RelayCommand(() => _stateMachine.CollapseToIdle());

        // System tool launchers
        LaunchCalculatorCommand = new RelayCommand(SystemToolsService.LaunchCalculator);
        LaunchSnippingToolCommand = new RelayCommand(SystemToolsService.LaunchSnippingTool);
        LaunchNotepadCommand = new RelayCommand(SystemToolsService.LaunchNotepad);
        LaunchTaskManagerCommand = new RelayCommand(SystemToolsService.LaunchTaskManager);

        // Quick interactive plugins
        LaunchPasswordGeneratorCommand = new RelayCommand(() =>
        {
            string pwd = PluginLauncherService.GenerateSecurePassword(16);
            PluginLauncherService.TrySetClipboard(pwd);
            SetHover("Password Generator", $"Generated & copied: {pwd}");
        });

        LaunchDiceCommand = new RelayCommand(() =>
        {
            var p = PluginCatalogService.GetAllPlugins().FirstOrDefault(x => x.Id == "dice");
            string result = p != null ? PluginLauncherService.ExecutePlugin(p) : "Rolled dice";
            SetHover("Dice Roll", $"{result} (Click again to re-roll)");
        });

        LaunchPingCheckCommand = new RelayCommand(() =>
        {
            string pingRes = PluginLauncherService.CheckPingLatency("8.8.8.8");
            SetHover("Ping Monitor", pingRes);
        });

        LaunchDisplayModeCommand = new RelayCommand(() =>
        {
            var p = PluginCatalogService.GetAllPlugins().FirstOrDefault(x => x.Id == "display_mode");
            string res = p != null ? PluginLauncherService.ExecutePlugin(p) : "Opened Windows Projection Menu";
            SetHover("Display Mode", res);
        });

        LaunchDesktopsCommand = new RelayCommand(() =>
        {
            var p = PluginCatalogService.GetAllPlugins().FirstOrDefault(x => x.Id == "desktops");
            string res = p != null ? PluginLauncherService.ExecutePlugin(p) : "Switched to Task View / Desktops";
            SetHover("Desktops", res);
        });

        _audioService.VolumeChanged += (_, _) => OnPropertyChanged(nameof(IsMicMuted));

        // Keep Page 3 in sync when plugins are enabled/disabled in Settings
        _configService.SettingsChanged += (_, s) =>
        {
            var plugins = PluginCatalogService.GetPluginsWithSettings(s.PluginStates ?? new());
            EnabledPlugins = new ObservableCollection<PluginItem>(plugins.Where(p => p.IsEnabled));
        };
    }

    public void SetHover(string name, string description)
    {
        HoveredOptionName = name;
        HoveredOptionDescription = description;
        IsOptionHovered = true;
        OnPropertyChanged(nameof(ActiveBannerText));
    }

    public void ClearHover()
    {
        IsOptionHovered = false;
        HoveredOptionName = string.Empty;
        HoveredOptionDescription = string.Empty;
        OnPropertyChanged(nameof(ActiveBannerText));
    }

    private void OnPomodoroTick(object? sender, EventArgs e)
    {
        if (_timerRemaining.TotalSeconds > 0)
        {
            _timerRemaining = _timerRemaining.Subtract(TimeSpan.FromSeconds(1));
            OnPropertyChanged(nameof(TimerDisplay));
        }
        else
        {
            _pomodoroTimer.Stop();
            IsTimerRunning = false;
            _timerRemaining = TimeSpan.FromMinutes(25);
            OnPropertyChanged(nameof(TimerDisplay));
        }
    }

    public void RefreshOnExpand()
    {
        DayOfWeekShort = DateTime.Now.ToString("ddd").ToUpperInvariant();
        DayOfMonth = DateTime.Now.ToString("dd");

        // Query disk space on C: safely on demand
        var (freeGb, usedPercent) = SystemToolsService.GetDriveCSpace();
        DiskFreeGb = freeGb;
        DiskUsedPercent = usedPercent;

        // Sample clipboard snippet safely
        ClipboardPreview = GetSafeClipboardPreview();

        IsCoffeeActive = _keepAwakeService.IsKeepAwakeActive;

        // Refresh enabled plugins for Page 3
        var settings = _configService.CurrentSettings;
        var plugins = PluginCatalogService.GetPluginsWithSettings(settings.PluginStates ?? new());
        EnabledPlugins = new ObservableCollection<PluginItem>(plugins.Where(p => p.IsEnabled));
    }

    private static string GetSafeClipboardPreview()
    {
        try
        {
            if (System.Windows.Clipboard.ContainsText())
            {
                string text = System.Windows.Clipboard.GetText().Trim();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Length > 28 ? text.Substring(0, 25) + "..." : text;
                }
            }
        }
        catch
        {
        }

        return "Copy something";
    }
}
