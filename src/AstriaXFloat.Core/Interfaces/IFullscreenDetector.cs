namespace AstriaXFloat.Core.Interfaces;

public sealed record FullscreenChangedEventArgs(
    bool IsFullscreen,
    string? WindowTitle,
    string? ProcessName
);

public interface IFullscreenDetector : IDisposable
{
    bool IsFullscreenRunning { get; }

    event EventHandler<FullscreenChangedEventArgs>? FullscreenChanged;

    void Start();
    void Stop();
}
