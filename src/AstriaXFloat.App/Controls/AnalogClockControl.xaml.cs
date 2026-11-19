using System.Windows.Controls;

namespace AstriaXFloat.App.Controls;

public partial class AnalogClockControl : UserControl
{
    public AnalogClockControl()
    {
        InitializeComponent();
        Loaded += (_, _) => UpdateTime();
        IsVisibleChanged += (_, e) =>
        {
            if (e.NewValue is true)
            {
                UpdateTime();
            }
        };
    }

    public void UpdateTime()
    {
        var now = DateTime.Now;
        HourTransform.Angle = (now.Hour % 12 * 30.0) + (now.Minute * 0.5);
        MinuteTransform.Angle = now.Minute * 6.0;
    }
}
