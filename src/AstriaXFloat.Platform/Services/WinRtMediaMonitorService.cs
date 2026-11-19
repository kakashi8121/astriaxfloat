using Windows.Media.Control;
using Windows.Storage.Streams;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Platform.Services;

public sealed class WinRtMediaMonitorService : IMediaMonitorService
{
    private readonly ILogService? _logger;
    private GlobalSystemMediaTransportControlsSessionManager? _sessionManager;
    private GlobalSystemMediaTransportControlsSession? _currentSession;
    private readonly object _lock = new();
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private long _updateSequence;

    public MediaTrackInfo CurrentTrack { get; private set; } = new();
    public bool IsAvailable => _sessionManager != null;

    public event EventHandler<MediaTrackInfo>? TrackChanged;
    public event EventHandler<bool>? PlaybackStateChanged;

    public WinRtMediaMonitorService(ILogService? logger = null)
    {
        _logger = logger;
    }

    public async Task StartAsync()
    {
        try
        {
            _sessionManager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
            if (_sessionManager != null)
            {
                _sessionManager.CurrentSessionChanged += OnCurrentSessionChanged;
                UpdateCurrentSession(_sessionManager.GetCurrentSession());
                _logger?.Info("WinRT Media SMTC monitor initialized successfully.");
            }
        }
        catch (Exception ex)
        {
            _logger?.Warning("Failed to initialize WinRT Media SMTC session manager.", ex);
        }
    }

    public Task StopAsync()
    {
        lock (_lock)
        {
            if (_sessionManager != null)
            {
                _sessionManager.CurrentSessionChanged -= OnCurrentSessionChanged;
                _sessionManager = null;
            }

            DetachCurrentSession();
        }

        return Task.CompletedTask;
    }

    private void OnCurrentSessionChanged(GlobalSystemMediaTransportControlsSessionManager sender, CurrentSessionChangedEventArgs args)
    {
        UpdateCurrentSession(sender.GetCurrentSession());
    }

    private void UpdateCurrentSession(GlobalSystemMediaTransportControlsSession? session)
    {
        lock (_lock)
        {
            DetachCurrentSession();

            _currentSession = session;
            if (_currentSession != null)
            {
                _currentSession.MediaPropertiesChanged += OnMediaPropertiesChanged;
                _currentSession.PlaybackInfoChanged += OnPlaybackInfoChanged;
                _currentSession.TimelinePropertiesChanged += OnTimelinePropertiesChanged;
            }
        }

        _ = RefreshTrackInfoAsync();
    }

    private void DetachCurrentSession()
    {
        if (_currentSession != null)
        {
            _currentSession.MediaPropertiesChanged -= OnMediaPropertiesChanged;
            _currentSession.PlaybackInfoChanged -= OnPlaybackInfoChanged;
            _currentSession.TimelinePropertiesChanged -= OnTimelinePropertiesChanged;
            _currentSession = null;
        }
    }

    private void OnMediaPropertiesChanged(GlobalSystemMediaTransportControlsSession sender, MediaPropertiesChangedEventArgs args)
    {
        _ = RefreshTrackInfoAsync();
    }

    private void OnPlaybackInfoChanged(GlobalSystemMediaTransportControlsSession sender, PlaybackInfoChangedEventArgs args)
    {
        _ = RefreshTrackInfoAsync();
    }

    private void OnTimelinePropertiesChanged(GlobalSystemMediaTransportControlsSession sender, TimelinePropertiesChangedEventArgs args)
    {
        var session = _currentSession;
        if (session == null) return;

        try
        {
            var timeline = session.GetTimelineProperties();
            var updated = CurrentTrack with
            {
                Position = timeline.Position,
                Duration = timeline.EndTime
            };
            CurrentTrack = updated;
            TrackChanged?.Invoke(this, updated);
        }
        catch
        {
            // Timeline properties may be unavailable on some media players
        }
    }

    private async Task RefreshTrackInfoAsync()
    {
        long seq = Interlocked.Increment(ref _updateSequence);

        await _refreshLock.WaitAsync().ConfigureAwait(false);
        try
        {
            // If a newer update was scheduled while waiting for the lock, skip
            if (seq < Interlocked.Read(ref _updateSequence))
            {
                return;
            }

            var session = _currentSession;
            if (session == null)
            {
                CurrentTrack = new MediaTrackInfo();
                TrackChanged?.Invoke(this, CurrentTrack);
                PlaybackStateChanged?.Invoke(this, false);
                return;
            }

            var mediaProps = await session.TryGetMediaPropertiesAsync();
            var playbackInfo = session.GetPlaybackInfo();
            var timeline = session.GetTimelineProperties();

            bool isPlaying = playbackInfo?.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
            byte[]? thumbBytes = null;

            if (mediaProps?.Thumbnail != null)
            {
                try
                {
                    using var stream = await mediaProps.Thumbnail.OpenReadAsync();
                    if (stream.Size > 0 && stream.Size < 5_000_000)
                    {
                        thumbBytes = new byte[stream.Size];
                        using var reader = new DataReader(stream.GetInputStreamAt(0));
                        await reader.LoadAsync((uint)stream.Size);
                        reader.ReadBytes(thumbBytes);
                    }
                }
                catch
                {
                    // Thumbnail stream open failure is non-fatal
                }
            }

            var controls = playbackInfo?.Controls;

            var updated = new MediaTrackInfo
            {
                Title = mediaProps?.Title ?? string.Empty,
                Artist = mediaProps?.Artist ?? string.Empty,
                AlbumTitle = mediaProps?.AlbumTitle ?? string.Empty,
                ThumbnailBytes = thumbBytes,
                IsPlaying = isPlaying,
                Position = timeline?.Position ?? TimeSpan.Zero,
                Duration = timeline?.EndTime ?? TimeSpan.Zero,
                SourceAppId = session.SourceAppUserModelId ?? string.Empty,
                CanPlayPause = controls?.IsPlayPauseToggleEnabled ?? true,
                CanGoNext = controls?.IsNextEnabled ?? true,
                CanGoPrevious = controls?.IsPreviousEnabled ?? true
            };

            CurrentTrack = updated;
            TrackChanged?.Invoke(this, updated);
            PlaybackStateChanged?.Invoke(this, isPlaying);
        }
        catch (Exception ex)
        {
            _logger?.Debug("Failed to query WinRT SMTC session metadata: " + ex.Message);
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    public async Task<bool> PlayPauseAsync()
    {
        var session = _currentSession;
        if (session == null) return false;
        try
        {
            return await session.TryTogglePlayPauseAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> NextAsync()
    {
        var session = _currentSession;
        if (session == null) return false;
        try
        {
            return await session.TrySkipNextAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> PreviousAsync()
    {
        var session = _currentSession;
        if (session == null) return false;
        try
        {
            return await session.TrySkipPreviousAsync();
        }
        catch
        {
            return false;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync().ConfigureAwait(false);
        _refreshLock.Dispose();
    }
}
