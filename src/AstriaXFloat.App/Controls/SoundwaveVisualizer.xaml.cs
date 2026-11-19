using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace AstriaXFloat.App.Controls;

public partial class SoundwaveVisualizer : UserControl
{
    private Storyboard? _storyboard;

    public static readonly DependencyProperty IsPlayingProperty =
        DependencyProperty.Register(
            nameof(IsPlaying),
            typeof(bool),
            typeof(SoundwaveVisualizer),
            new PropertyMetadata(false, OnIsPlayingChanged));

    public bool IsPlaying
    {
        get => (bool)GetValue(IsPlayingProperty);
        set => SetValue(IsPlayingProperty, value);
    }

    public SoundwaveVisualizer()
    {
        InitializeComponent();
        Loaded += (_, _) => SetupAnimations();
    }

    private static void OnIsPlayingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SoundwaveVisualizer visualizer)
        {
            visualizer.UpdatePlaybackState((bool)e.NewValue);
        }
    }

    private void SetupAnimations()
    {
        _storyboard = new Storyboard
        {
            RepeatBehavior = RepeatBehavior.Forever,
            AutoReverse = true
        };

        var anim1 = CreateBarAnimation(Bar1, 4, 12, TimeSpan.FromMilliseconds(380));
        var anim2 = CreateBarAnimation(Bar2, 6, 15, TimeSpan.FromMilliseconds(450));
        var anim3 = CreateBarAnimation(Bar3, 3, 14, TimeSpan.FromMilliseconds(320));
        var anim4 = CreateBarAnimation(Bar4, 5, 11, TimeSpan.FromMilliseconds(410));

        _storyboard.Children.Add(anim1);
        _storyboard.Children.Add(anim2);
        _storyboard.Children.Add(anim3);
        _storyboard.Children.Add(anim4);

        if (IsPlaying)
        {
            _storyboard.Begin();
        }
    }

    private static DoubleAnimation CreateBarAnimation(Border bar, double from, double to, TimeSpan duration)
    {
        var anim = new DoubleAnimation(from, to, duration)
        {
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever
        };
        Storyboard.SetTarget(anim, bar);
        Storyboard.SetTargetProperty(anim, new PropertyPath(HeightProperty));
        return anim;
    }

    private void UpdatePlaybackState(bool isPlaying)
    {
        if (_storyboard == null) return;

        if (isPlaying)
        {
            _storyboard.Resume();
            _storyboard.Begin();
        }
        else
        {
            _storyboard.Pause();
        }
    }
}
