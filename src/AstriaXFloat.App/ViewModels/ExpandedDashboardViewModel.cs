using System.Windows.Input;
using System.Windows.Threading;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Platform.Services;

namespace AstriaXFloat.App.ViewModels;

public sealed class ExpandedDashboardViewModel : ViewModelBase
{
    private readonly IConfigService _configService;
    private readonly IIslandStateMachine _stateMachine;
    private readonly IAudioMonitorService _audioService;
    private readonly IKeepAwakeService _keepAwakeService;
    private readonly Action _openSettingsAction;

    // Pagination
    private int _currentPage = 0; // 0 = Page 1, 1 = Page 2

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

    public int CurrentPage
    {
        get => _currentPage;
        set
        {
            if (SetProperty(ref _currentPage, value))
            {
                OnPropertyChanged(nameof(IsPage1));
                OnPropertyChanged(nameof(IsPage2));
            }
        }
    }

    public bool IsPage1 => CurrentPage == 0;
    public bool IsPage2 => CurrentPage == 1;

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

        // Navigation
        NextPageCommand = new RelayCommand(() => CurrentPage = (CurrentPage + 1) % 2);
        PreviousPageCommand = new RelayCommand(() => CurrentPage = CurrentPage == 0 ? 1 : 0);
        SetPageCommand = new RelayCommand(p =>
        {
            if (p is int page) CurrentPage = page;
            else if (int.TryParse(p?.ToString(), out int parsed)) CurrentPage = parsed;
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

        _audioService.VolumeChanged += (_, _) => OnPropertyChanged(nameof(IsMicMuted));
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
        ClipboardPreview = SystemToolsService.GetClipboardPreview();

        IsCoffeeActive = _keepAwakeService.IsKeepAwakeActive;
    }
}
