using AstriaXFloat.Core.Models;

namespace AstriaXFloat.App.ViewModels;

public sealed class SystemHudViewModel : ViewModelBase
{
    private string _title = string.Empty;
    private string _subtitle = string.Empty;
    private string _iconGlyph = "🔊";
    private double _value = 50.0;
    private bool _showProgressBar = true;

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Subtitle
    {
        get => _subtitle;
        set => SetProperty(ref _subtitle, value);
    }

    public string IconGlyph
    {
        get => _iconGlyph;
        set => SetProperty(ref _iconGlyph, value);
    }

    public double Value
    {
        get => _value;
        set => SetProperty(ref _value, value);
    }

    public bool ShowProgressBar
    {
        get => _showProgressBar;
        set => SetProperty(ref _showProgressBar, value);
    }

    public void UpdateFromEvent(SystemHudEvent hudEvent)
    {
        Title = hudEvent.Title;
        Subtitle = hudEvent.Subtitle ?? $"{hudEvent.Value:F0}%";
        IconGlyph = hudEvent.IconGlyph;
        Value = hudEvent.Value;
        ShowProgressBar = hudEvent.ShowProgressBar;
    }
}
