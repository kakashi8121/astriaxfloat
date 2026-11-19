using System.Windows.Threading;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.App.ViewModels;

public sealed class IslandViewModel : ViewModelBase, IDisposable
{
    private readonly IConfigService _configService;
    private readonly IIslandStateMachine _stateMachine;
    private readonly ILogService? _logger;

    private IslandState _currentState = IslandState.Idle;
    private double _targetWidth = 160.0;
    private double _targetHeight = 32.0;
    private double _targetCornerRadius = 16.0;
    private string _compactTime = DateTime.Now.ToString("HH:mm");
    private string _compactDate = DateTime.Now.ToString("ddd, MMM d");
    private bool _isHovered;
    private bool _isVisible = true;
    private AppearanceSettings _currentAppearance;

    private readonly DispatcherTimer _clockTimer;
    private readonly DispatcherTimer _leaveDebounceTimer;

    public IslandState CurrentState
    {
        get => _currentState;
        private set
        {
            if (SetProperty(ref _currentState, value))
            {
                OnPropertyChanged(nameof(IsIdle));
                OnPropertyChanged(nameof(IsHoverPeek));
                OnPropertyChanged(nameof(IsMedia));
                OnPropertyChanged(nameof(IsSystemHud));
                OnPropertyChanged(nameof(IsNotification));
                OnPropertyChanged(nameof(IsExpanded));
                OnPropertyChanged(nameof(IsHidden));
                UpdateDimensionsForCurrentState();
            }
        }
    }

    public bool IsIdle => CurrentState == IslandState.Idle;
    public bool IsHoverPeek => CurrentState == IslandState.HoverPeek;
    public bool IsMedia => CurrentState == IslandState.Media;
    public bool IsSystemHud => CurrentState == IslandState.SystemHud;
    public bool IsNotification => CurrentState == IslandState.Notification;
    public bool IsExpanded => CurrentState == IslandState.Expanded;
    public bool IsHidden => CurrentState == IslandState.Hidden || !_isVisible;

    public double TargetWidth
    {
        get => _targetWidth;
        private set => SetProperty(ref _targetWidth, value);
    }

    public double TargetHeight
    {
        get => _targetHeight;
        private set => SetProperty(ref _targetHeight, value);
    }

    public double TargetCornerRadius
    {
        get => _targetCornerRadius;
        private set => SetProperty(ref _targetCornerRadius, value);
    }

    public string CompactTime
    {
        get => _compactTime;
        private set => SetProperty(ref _compactTime, value);
    }

    public string CompactDate
    {
        get => _compactDate;
        private set => SetProperty(ref _compactDate, value);
    }

    public bool IsHovered
    {
        get => _isHovered;
        set => SetProperty(ref _isHovered, value);
    }

    public MediaViewModel Media { get; }
    public SystemHudViewModel SystemHud { get; }
    public NotificationViewModel Notification { get; }
    public ExpandedDashboardViewModel ExpandedDashboard { get; }

    public IslandViewModel(
        IConfigService configService,
        IIslandStateMachine stateMachine,
        IMediaMonitorService mediaService,
        IPowerMonitorService powerService,
        IAudioMonitorService audioService,
        IKeepAwakeService keepAwakeService,
        Action openSettingsAction,
        ILogService? logger = null)
    {
        _configService = configService;
        _stateMachine = stateMachine;
        _logger = logger;

        Media = new MediaViewModel(mediaService);
        SystemHud = new SystemHudViewModel();
        Notification = new NotificationViewModel(onDismiss: () => _stateMachine.CollapseToIdle());
        ExpandedDashboard = new ExpandedDashboardViewModel(
            configService,
            stateMachine,
            Media,
            audioService,
            keepAwakeService,
            openSettingsAction);

        _stateMachine.StateChanged += OnStateMachineChanged;
        _configService.SettingsChanged += OnSettingsChanged;
        AstriaXFloat.App.Services.ThemeManager.AppearanceChanged += OnAppearanceChanged;

        _currentAppearance = configService.CurrentSettings.Appearance;

        // True 0% Idle CPU clock timer: Aligns to exact minute boundary
        _clockTimer = new DispatcherTimer(DispatcherPriority.Background);
        _clockTimer.Tick += OnClockTimerTick;
        ScheduleNextMinuteClockTick();

        // 220ms grace period debounce for hover exit
        _leaveDebounceTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(220) };
        _leaveDebounceTimer.Tick += OnLeaveDebounceTick;

        UpdateDimensionsForCurrentState();
    }

    private void ScheduleNextMinuteClockTick()
    {
        var now = DateTime.Now;
        CompactTime = now.ToString("HH:mm");
        CompactDate = now.ToString("ddd, MMM d");

        int secondsRemaining = 60 - now.Second;
        int msRemaining = 1000 - now.Millisecond;
        var initialDelay = TimeSpan.FromSeconds(secondsRemaining).Add(TimeSpan.FromMilliseconds(msRemaining));

        _clockTimer.Interval = initialDelay;
        _clockTimer.Start();
    }

    private void OnClockTimerTick(object? sender, EventArgs e)
    {
        CompactTime = DateTime.Now.ToString("HH:mm");
        CompactDate = DateTime.Now.ToString("ddd, MMM d");
        _clockTimer.Interval = TimeSpan.FromMinutes(1);
    }

    private void OnStateMachineChanged(object? sender, StateChangeEventArgs e)
    {
        System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            CurrentState = e.NewState;

            if (e.NewState == IslandState.SystemHud && e.ContextData is SystemHudEvent hudEvent)
            {
                SystemHud.UpdateFromEvent(hudEvent);
            }
            else if (e.NewState == IslandState.Notification && e.ContextData is NotificationItem item)
            {
                Notification.UpdateFromNotification(item, _configService.CurrentSettings.Notifications.PrivacyMode);
            }
            else if (e.NewState == IslandState.Expanded)
            {
                ExpandedDashboard.RefreshOnExpand();
            }
        });
    }

    private void OnSettingsChanged(object? sender, AppSettings e)
    {
        _currentAppearance = e.Appearance;
        System.Windows.Application.Current?.Dispatcher.InvokeAsync(UpdateDimensionsForCurrentState);
    }

    private void OnAppearanceChanged(AppearanceSettings e)
    {
        _currentAppearance = e;
        System.Windows.Application.Current?.Dispatcher.InvokeAsync(UpdateDimensionsForCurrentState);
    }

    public void OnMouseEnter()
    {
        _leaveDebounceTimer.Stop();
        IsHovered = true;

        // Hover directly expands into the full widget board!
        if (CurrentState is IslandState.Idle or IslandState.HoverPeek or IslandState.Media)
        {
            _stateMachine.RequestState(IslandState.Expanded, StatePriority.Expanded);
        }
    }

    public void OnMouseLeave()
    {
        IsHovered = false;
        // Start debounce timer to close smoothly when mouse moves away
        _leaveDebounceTimer.Start();
    }

    private void OnLeaveDebounceTick(object? sender, EventArgs e)
    {
        _leaveDebounceTimer.Stop();
        if (!IsHovered && CurrentState == IslandState.Expanded)
        {
            _stateMachine.CollapseToIdle();
        }
    }

    public void OnIslandClicked()
    {
        if (CurrentState is IslandState.Idle or IslandState.HoverPeek or IslandState.Media)
        {
            _stateMachine.RequestState(IslandState.Expanded, StatePriority.Expanded);
        }
        else if (CurrentState == IslandState.Expanded)
        {
            _stateMachine.CollapseToIdle();
        }
    }

    public void ToggleExpanded()
    {
        if (CurrentState == IslandState.Expanded)
        {
            _stateMachine.CollapseToIdle();
        }
        else
        {
            _stateMachine.RequestState(IslandState.Expanded, StatePriority.Expanded);
        }
    }

    public void SetVisibility(bool visible)
    {
        _isVisible = visible;
        if (!visible)
        {
            _clockTimer.Stop();
        }
        else
        {
            ScheduleNextMinuteClockTick();
        }
        OnPropertyChanged(nameof(IsHidden));
    }

    private void UpdateDimensionsForCurrentState()
    {
        var behavior = _configService.CurrentSettings.Behavior;

        (TargetWidth, TargetHeight, TargetCornerRadius) = CurrentState switch
        {
            IslandState.Idle => (behavior.IdleWidth, behavior.IdleHeight, behavior.IdleHeight / 2.0),
            IslandState.HoverPeek => (behavior.HoverWidth, behavior.HoverHeight, behavior.HoverHeight / 2.0),
            IslandState.Media => (280.0, 38.0, 19.0),
            IslandState.SystemHud => (240.0, 44.0, 22.0),
            IslandState.Notification => (380.0, 64.0, 20.0),
            // Multi-widget board matching photos
            IslandState.Expanded => (710.0, 250.0, _currentAppearance.CornerRadius),
            IslandState.Hidden => (0.0, 0.0, 0.0),
            _ => (behavior.IdleWidth, behavior.IdleHeight, behavior.IdleHeight / 2.0)
        };
    }

    public void Dispose()
    {
        _stateMachine.StateChanged -= OnStateMachineChanged;
        _configService.SettingsChanged -= OnSettingsChanged;
        AstriaXFloat.App.Services.ThemeManager.AppearanceChanged -= OnAppearanceChanged;
        _clockTimer.Stop();
        _leaveDebounceTimer.Stop();
    }
}
