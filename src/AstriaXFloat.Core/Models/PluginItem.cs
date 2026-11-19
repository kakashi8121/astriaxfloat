using System.ComponentModel;

namespace AstriaXFloat.Core.Models;

public enum PluginCategory
{
    All,
    Productivity,
    System,
    Media,
    Fun,
    Developer,
    Other
}

public sealed class PluginItem : INotifyPropertyChanged
{
    private bool _isEnabled = true;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Version { get; init; } = "v1.0.0";
    public string Description { get; init; } = string.Empty;
    public PluginCategory Category { get; init; } = PluginCategory.Other;
    public string IconGlyph { get; init; } = "🧩";
    public double Rating { get; init; } = 5.0;
    public int RatingCount { get; init; } = 0;
    public int Downloads { get; init; } = 0;
    public string TechStack { get; init; } = "Python";
    public bool IsNew { get; init; } = true;

    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            if (_isEnabled != value)
            {
                _isEnabled = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsEnabled)));
            }
        }
    }

    public string RatingDisplay => RatingCount > 0 ? $"★ {Rating:F1} ({RatingCount})" : "No ratings yet";
    public string DownloadsDisplay => $"↓ {Downloads}";
}
