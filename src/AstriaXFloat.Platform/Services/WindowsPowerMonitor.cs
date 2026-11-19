using System.Runtime.InteropServices;
using AstriaXFloat.Core.Interfaces;

namespace AstriaXFloat.Platform.Services;

public sealed class WindowsPowerMonitor : IPowerMonitorService
{
    [StructLayout(LayoutKind.Sequential)]
    private struct SYSTEM_POWER_STATUS
    {
        public byte ACLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte SystemStatusFlag;
        public uint BatteryLifeTime;
        public uint BatteryFullLifeTime;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS lpSystemPowerStatus);

    private readonly ILogService? _logger;
    private bool _hasBattery;

    public int BatteryPercent { get; private set; } = 100;
    public bool IsCharging { get; private set; }
    public bool HasBattery => _hasBattery;

    public event EventHandler<PowerStatusChangedEventArgs>? PowerStatusChanged;

    public WindowsPowerMonitor(ILogService? logger = null)
    {
        _logger = logger;
        QueryStatus();
    }

    public void Start()
    {
        QueryStatus();
    }

    public void Stop()
    {
        // Zero continuous timers used
    }

    /// <summary>
    /// Invoked when WM_POWERBROADCAST message is received by the main window message pump.
    /// </summary>
    public void HandlePowerBroadcast()
    {
        QueryStatus();
    }

    public void QueryStatus()
    {
        try
        {
            if (GetSystemPowerStatus(out var status))
            {
                // BatteryFlag: 128 means no system battery (desktop PC)
                _hasBattery = (status.BatteryFlag != 128) && (status.BatteryLifePercent <= 100);
                int percent = status.BatteryLifePercent <= 100 ? status.BatteryLifePercent : 100;
                bool isCharging = status.ACLineStatus == 1;

                if (percent != BatteryPercent || isCharging != IsCharging)
                {
                    BatteryPercent = percent;
                    IsCharging = isCharging;
                    bool isLowBattery = _hasBattery && percent <= 20 && !isCharging;
                    PowerStatusChanged?.Invoke(this, new PowerStatusChangedEventArgs(percent, isCharging, isLowBattery));
                }
            }
        }
        catch (Exception ex)
        {
            _logger?.Debug("GetSystemPowerStatus exception: " + ex.Message);
        }
    }

    public void Dispose()
    {
    }
}
