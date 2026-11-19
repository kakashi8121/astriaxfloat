using AstriaXFloat.App.ViewModels;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Tests.Unit;

public sealed class NotificationFilterTests
{
    [Fact]
    public void NotificationViewModel_PrivacyModeEnabled_MasksMessageBody()
    {
        // Arrange
        var item = new NotificationItem
        {
            AppName = "MessengerApp",
            Title = "Team Member",
            Message = "Hey! Let's start the project meeting right now!"
        };

        var viewModel = new NotificationViewModel();

        // Act
        viewModel.UpdateFromNotification(item, privacyMode: true);

        // Assert
        Assert.Equal("MessengerApp", viewModel.AppName);
        Assert.Equal("Team Member", viewModel.Title);
        Assert.Equal("New notification", viewModel.Message);
    }

    [Fact]
    public void NotificationViewModel_PrivacyModeDisabled_DisplaysOriginalMessage()
    {
        // Arrange
        var item = new NotificationItem
        {
            AppName = "AudioPlayer",
            Title = "Now Playing",
            Message = "Track #1"
        };

        var viewModel = new NotificationViewModel();

        // Act
        viewModel.UpdateFromNotification(item, privacyMode: false);

        // Assert
        Assert.Equal("AudioPlayer", viewModel.AppName);
        Assert.Equal("Now Playing", viewModel.Title);
        Assert.Equal("Track #1", viewModel.Message);
    }

    [Fact]
    public void NotificationViewModel_DismissCommand_InvokesCallback()
    {
        // Arrange
        bool dismissed = false;
        var viewModel = new NotificationViewModel(onDismiss: () => dismissed = true);

        // Act
        viewModel.DismissCommand.Execute(null);

        // Assert
        Assert.True(dismissed);
    }
}
