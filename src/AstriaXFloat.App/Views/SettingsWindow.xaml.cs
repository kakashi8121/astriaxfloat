using System.ComponentModel;
using System.Windows;
using AstriaXFloat.App.ViewModels;

namespace AstriaXFloat.App.Views;

public partial class SettingsWindow : Window
{
    private readonly SettingsViewModel _viewModel;

    public SettingsWindow(SettingsViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = _viewModel;
        InitializeComponent();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        // Hide instead of destroying window so user can reopen instantly
        e.Cancel = true;
        Hide();
    }
}
