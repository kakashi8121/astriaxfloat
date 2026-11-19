namespace AstriaXFloat.Core.Models;

public enum NotificationPriority
{
    Low,
    Normal,
    High,
    Urgent
}

public sealed record NotificationItem
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string AppId { get; init; } = string.Empty;
    public string AppName { get; init; } = "Windows";
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public byte[]? AppIconBytes { get; init; }
    public NotificationPriority Priority { get; init; } = NotificationPriority.Normal;
    public double TimeoutSeconds { get; init; } = 4.5;
}
