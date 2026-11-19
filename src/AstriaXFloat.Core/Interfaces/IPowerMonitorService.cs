namespace AstriaXFloat.Core.Interfaces;

public sealed record PowerStatusChangedEventArgs(
    int BatteryPercent,
    bool IsCharging,
    bool IsBatterySaver
);

public interface IPowerMonitorService : IDisposable
{
    int BatteryPercent { get; }
    bool IsCharging { get; }
    bool HasBattery { get; }

    event EventHandler<PowerStatusChangedEventArgs>? PowerStatusChanged;

    void Start();
    void Stop();
}
