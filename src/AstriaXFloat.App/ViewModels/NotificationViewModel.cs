using System.IO;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.App.ViewModels;

public sealed class NotificationViewModel : ViewModelBase
{
    private string _appName = "Windows";
    private string _title = string.Empty;
    private string _message = string.Empty;
    private BitmapImage? _appIcon;
    private readonly Action? _onDismiss;

    public string AppName
    {
        get => _appName;
        set => SetProperty(ref _appName, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public BitmapImage? AppIcon
    {
        get => _appIcon;
        set => SetProperty(ref _appIcon, value);
    }

    public ICommand DismissCommand { get; }

    public NotificationViewModel(Action? onDismiss = null)
    {
        _onDismiss = onDismiss;
        DismissCommand = new RelayCommand(() => _onDismiss?.Invoke());
    }

    public void UpdateFromNotification(NotificationItem item, bool privacyMode)
    {
        AppName = item.AppName;
        Title = item.Title;
        Message = privacyMode ? "New notification" : item.Message;

        if (item.AppIconBytes != null && item.AppIconBytes.Length > 0)
        {
            try
            {
                var img = new BitmapImage();
                using var ms = new MemoryStream(item.AppIconBytes);
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.StreamSource = ms;
                img.EndInit();
                img.Freeze();
                AppIcon = img;
            }
            catch
            {
                AppIcon = null;
            }
        }
        else
        {
            AppIcon = null;
        }
    }
}
