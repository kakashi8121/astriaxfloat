using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Core.Interfaces;

public interface IMediaMonitorService : IAsyncDisposable
{
    MediaTrackInfo CurrentTrack { get; }
    bool IsAvailable { get; }

    event EventHandler<MediaTrackInfo>? TrackChanged;
    event EventHandler<bool>? PlaybackStateChanged;

    Task StartAsync();
    Task StopAsync();
    Task<bool> PlayPauseAsync();
    Task<bool> NextAsync();
    Task<bool> PreviousAsync();
}
