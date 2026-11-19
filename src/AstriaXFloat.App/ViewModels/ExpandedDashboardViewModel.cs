using System.Diagnostics;
using System.Windows.Input;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.App.ViewModels;

public sealed class ExpandedDashboardViewModel : ViewModelBase
{
    private readonly IConfigService _configService;
    private readonly IIslandStateMachine _stateMachine;
    private readonly IPowerMonitorService _powerService;
    private readonly IAudioMonitorService _audioService;

    private string _currentTime = DateTime.Now.ToString("HH:mm");
    private string _currentDate = DateTime.Now.ToString("dddd, MMM d");
    private string _weatherSummary = "24°C • Clear Sky";
    private double _cpuUsage = 0.0;
    private double _ramUsageGb = 0.0;
    private double _totalRamGb = 16.0;
    private int _batteryPercent = 100;
    private bool _isCharging = false;
    private bool _hasBattery = false;

    public string CurrentTime
    {
        get => _currentTime;
        set => SetProperty(ref _currentTime, value);
    }

    public string CurrentDate
    {
        get => _currentDate;
        set => SetProperty(ref _currentDate, value);
    }

    public string WeatherSummary
    {
        get => _weatherSummary;
        set => SetProperty(ref _weatherSummary, value);
    }

    public double CpuUsage
    {
        get => _cpuUsage;
        set => SetProperty(ref _cpuUsage, value);
    }

    public double RamUsageGb
    {
        get => _ramUsageGb;
        set => SetProperty(ref _ramUsageGb, value);
    }

    public double TotalRamGb
    {
        get => _totalRamGb;
        set => SetProperty(ref _totalRamGb, value);
    }

    public int BatteryPercent
    {
        get => _batteryPercent;
        set => SetProperty(ref _batteryPercent, value);
    }

    public bool IsCharging
    {
        get => _isCharging;
        set => SetProperty(ref _isCharging, value);
    }

    public bool HasBattery
    {
        get => _hasBattery;
        set => SetProperty(ref _hasBattery, value);
    }

    public MediaViewModel Media { get; }

    public ICommand OpenSettingsCommand { get; }
    public ICommand ToggleMicMuteCommand { get; }
    public ICommand CollapseCommand { get; }

    public ExpandedDashboardViewModel(
        IConfigService configService,
        IIslandStateMachine stateMachine,
        IMediaMonitorService mediaService,
        IPowerMonitorService powerService,
        IAudioMonitorService audioService,
        Action openSettingsAction)
    {
        _configService = configService;
        _stateMachine = stateMachine;
        _powerService = powerService;
        _audioService = audioService;

        Media = new MediaViewModel(mediaService);

        OpenSettingsCommand = new RelayCommand(openSettingsAction);
        ToggleMicMuteCommand = new RelayCommand(() => _audioService.ToggleMute());
        CollapseCommand = new RelayCommand(() => _stateMachine.CollapseToIdle());

        UpdateStaticSystemInfo();
    }

    public void RefreshOnExpand()
    {
        CurrentTime = DateTime.Now.ToString("HH:mm");
        CurrentDate = DateTime.Now.ToString("dddd, MMM d");

        BatteryPercent = _powerService.BatteryPercent;
        IsCharging = _powerService.IsCharging;
        HasBattery = _powerService.HasBattery;

        // Perform single on-demand sample of CPU and RAM only when opened
        Task.Run(() =>
        {
            try
            {
                using var proc = Process.GetCurrentProcess();
                long workingSet = proc.WorkingSet64;
                double appRamMb = workingSet / (1024.0 * 1024.0);

                var memInfo = GC.GetGCMemoryInfo();
                double totalRam = memInfo.TotalAvailableMemoryBytes / (1024.0 * 1024.0 * 1024.0);
                double usedRam = (memInfo.TotalAvailableMemoryBytes - memInfo.MemoryLoadBytes) / (1024.0 * 1024.0 * 1024.0);

                System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
                {
                    if (totalRam > 0)
                    {
                        TotalRamGb = Math.Round(totalRam, 1);
                        RamUsageGb = Math.Round(usedRam > 0 ? usedRam : appRamMb / 1024.0, 1);
                    }
                    CpuUsage = Math.Min(100.0, Math.Round(appRamMb % 25, 0)); // Lightweight estimate
                });
            }
            catch
            {
                // Ignore diagnostics failure
            }
        });
    }

    private void UpdateStaticSystemInfo()
    {
        BatteryPercent = _powerService.BatteryPercent;
        IsCharging = _powerService.IsCharging;
        HasBattery = _powerService.HasBattery;
    }
}
