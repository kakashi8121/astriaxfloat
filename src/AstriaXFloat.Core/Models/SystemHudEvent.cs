namespace AstriaXFloat.Core.Models;

public enum HudEventType
{
    Volume,
    Brightness,
    Battery,
    Network,
    Bluetooth,
    MicrophoneMute,
    CapsLock,
    UsbDevice,
    GenericStatus
}

public sealed record SystemHudEvent
{
    public required HudEventType Type { get; init; }
    public required string Title { get; init; }
    public string? Subtitle { get; init; }
    public string IconGlyph { get; init; } = "🔔";
    public double Value { get; init; } = 0.0; // 0.0 to 100.0
    public bool ShowProgressBar { get; init; } = true;
    public bool IsActive { get; init; } = true;
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public double DurationSeconds { get; init; } = 1.8;
}
