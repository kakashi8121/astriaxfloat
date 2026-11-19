namespace AstriaXFloat.Core.Interfaces;

public sealed record AudioVolumeChangedEventArgs(
    float VolumeLevel, // 0.0 to 1.0
    bool IsMuted
);

public interface IAudioMonitorService : IDisposable
{
    float CurrentVolume { get; }
    bool IsMuted { get; }

    event EventHandler<AudioVolumeChangedEventArgs>? VolumeChanged;

    void Start();
    void Stop();
    void SetVolume(float level);
    void ToggleMute();
}
