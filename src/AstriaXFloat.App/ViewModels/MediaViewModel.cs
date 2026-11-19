using System.IO;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.App.ViewModels;

public sealed class MediaViewModel : ViewModelBase
{
    private readonly IMediaMonitorService _mediaService;
    private string _title = "Not Playing";
    private string _artist = string.Empty;
    private string _albumTitle = string.Empty;
    private bool _isPlaying;
    private bool _hasMedia;
    private BitmapImage? _albumArt;
    private TimeSpan _position;
    private TimeSpan _duration;

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Artist
    {
        get => _artist;
        set => SetProperty(ref _artist, value);
    }

    public string AlbumTitle
    {
        get => _albumTitle;
        set => SetProperty(ref _albumTitle, value);
    }

    public bool IsPlaying
    {
        get => _isPlaying;
        set => SetProperty(ref _isPlaying, value);
    }

    public bool HasMedia
    {
        get => _hasMedia;
        set => SetProperty(ref _hasMedia, value);
    }

    public BitmapImage? AlbumArt
    {
        get => _albumArt;
        set => SetProperty(ref _albumArt, value);
    }

    public TimeSpan Position
    {
        get => _position;
        set => SetProperty(ref _position, value);
    }

    public TimeSpan Duration
    {
        get => _duration;
        set => SetProperty(ref _duration, value);
    }

    public double ProgressPercentage
    {
        get
        {
            if (_duration.TotalMilliseconds <= 0) return 0.0;
            return Math.Clamp((_position.TotalMilliseconds / _duration.TotalMilliseconds) * 100.0, 0.0, 100.0);
        }
        set
        {
            // Allowed for TwoWay binding compatibility
        }
    }

    public ICommand PlayPauseCommand { get; }
    public ICommand NextCommand { get; }
    public ICommand PreviousCommand { get; }

    public MediaViewModel(IMediaMonitorService mediaService)
    {
        _mediaService = mediaService;

        PlayPauseCommand = new RelayCommand(async _ => await _mediaService.PlayPauseAsync());
        NextCommand = new RelayCommand(async _ => await _mediaService.NextAsync());
        PreviousCommand = new RelayCommand(async _ => await _mediaService.PreviousAsync());

        _mediaService.TrackChanged += OnTrackChanged;
        _mediaService.PlaybackStateChanged += OnPlaybackStateChanged;

        UpdateFromTrack(_mediaService.CurrentTrack);
    }

    private void OnTrackChanged(object? sender, MediaTrackInfo track)
    {
        System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            UpdateFromTrack(track);
        });
    }

    private void OnPlaybackStateChanged(object? sender, bool isPlaying)
    {
        System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            IsPlaying = isPlaying;
        });
    }

    private void UpdateFromTrack(MediaTrackInfo track)
    {
        Title = string.IsNullOrWhiteSpace(track.Title) ? "No Media Playing" : track.Title;
        Artist = track.Artist;
        AlbumTitle = track.AlbumTitle;
        IsPlaying = track.IsPlaying;
        HasMedia = track.HasMedia;
        Position = track.Position;
        Duration = track.Duration;
        OnPropertyChanged(nameof(ProgressPercentage));

        if (track.ThumbnailBytes != null && track.ThumbnailBytes.Length > 0)
        {
            try
            {
                var image = new BitmapImage();
                using var ms = new MemoryStream(track.ThumbnailBytes);
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();
                image.Freeze();
                AlbumArt = image;
            }
            catch
            {
                AlbumArt = null;
            }
        }
        else
        {
            AlbumArt = null;
        }
    }
}
