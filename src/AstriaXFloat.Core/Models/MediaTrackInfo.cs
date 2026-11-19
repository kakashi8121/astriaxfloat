namespace AstriaXFloat.Core.Models;

public sealed record MediaTrackInfo
{
    public string Title { get; init; } = string.Empty;
    public string Artist { get; init; } = string.Empty;
    public string AlbumTitle { get; init; } = string.Empty;
    public byte[]? ThumbnailBytes { get; init; }
    public bool IsPlaying { get; init; }
    public TimeSpan Position { get; init; }
    public TimeSpan Duration { get; init; }
    public string SourceAppId { get; init; } = string.Empty;
    public bool CanPlayPause { get; init; } = true;
    public bool CanGoNext { get; init; } = true;
    public bool CanGoPrevious { get; init; } = true;
    public bool HasMedia => !string.IsNullOrWhiteSpace(Title) || !string.IsNullOrWhiteSpace(Artist);
}
