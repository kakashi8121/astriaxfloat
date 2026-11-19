using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AstriaXFloat.App.ViewModels;

namespace AstriaXFloat.App.Views.Components;

public partial class ExpandedDashboardView : UserControl
{
    public ExpandedDashboardView()
    {
        InitializeComponent();
    }

    private void Option_MouseEnter(object sender, MouseEventArgs e)
    {
        if (sender is FrameworkElement fe)
        {
            string name = string.Empty;
            string desc = string.Empty;

            if (fe.DataContext is AstriaXFloat.Core.Models.PluginItem pi)
            {
                name = pi.Name;
                desc = pi.Description;
            }
            else if (fe.Tag is string tag)
            {
                var parts = tag.Split('|');
                name = parts[0];
                desc = parts.Length > 1 ? parts[1] : string.Empty;
            }

            if (!string.IsNullOrEmpty(name))
            {
                if (DataContext is IslandViewModel ivm)
                {
                    ivm.ExpandedDashboard.SetHover(name, desc);
                }
                else if (DataContext is ExpandedDashboardViewModel edvm)
                {
                    edvm.SetHover(name, desc);
                }
            }
        }
    }

    private void Option_MouseLeave(object sender, MouseEventArgs e)
    {
        if (DataContext is IslandViewModel ivm)
        {
            ivm.ExpandedDashboard.ClearHover();
        }
        else if (DataContext is ExpandedDashboardViewModel edvm)
        {
            edvm.ClearHover();
        }
    }
}
