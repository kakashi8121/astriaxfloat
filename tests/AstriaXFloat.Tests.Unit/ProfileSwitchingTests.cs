using System.IO;
using AstriaXFloat.App.ViewModels;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;

namespace AstriaXFloat.Tests.Unit;

public sealed class ProfileSwitchingTests : IDisposable
{
    private readonly string _testDirectory;

    public ProfileSwitchingTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), "AstriaXFloat_ProfileTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDirectory);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }
        catch
        {
        }
    }

    [Fact]
    public void ApplyProfile_Gaming_SetsFullscreenHideAndPerformanceMode()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var viewModel = new SettingsViewModel(configService);

        // Act
        viewModel.ApplyProfile(ProfileType.Gaming);
        var built = viewModel.BuildSettings();

        // Assert
        Assert.Equal(ProfileType.Gaming, viewModel.ActiveProfile);
        Assert.True(viewModel.AutoDetectFullscreen);
        Assert.True(viewModel.PerformanceMode);
        Assert.False(viewModel.NotificationsEnabled);
        Assert.True(built.Gaming.AutoDetectFullscreen);
        Assert.True(built.Performance.PerformanceMode);
        Assert.False(built.Notifications.Enabled);
    }

    [Fact]
    public void ApplyProfile_BatterySaver_DisablesBlurAndAnimations()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var viewModel = new SettingsViewModel(configService);

        // Act
        viewModel.ApplyProfile(ProfileType.BatterySaver);
        var built = viewModel.BuildSettings();

        // Assert
        Assert.Equal(ProfileType.BatterySaver, viewModel.ActiveProfile);
        Assert.True(viewModel.DisableBlur);
        Assert.True(viewModel.DisableAnimations);
        Assert.True(built.Performance.DisableBlur);
        Assert.True(built.Performance.DisableAnimations);
    }

    [Fact]
    public void ApplyProfile_Minimal_ReducesIdleDimensions()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var viewModel = new SettingsViewModel(configService);

        // Act
        viewModel.ApplyProfile(ProfileType.Minimal);
        var built = viewModel.BuildSettings();

        // Assert
        Assert.Equal(ProfileType.Minimal, viewModel.ActiveProfile);
        Assert.True(viewModel.IdleWidth < 150);
        Assert.False(viewModel.MediaEnabled);
        Assert.True(built.Behavior.IdleWidth < 150);
        Assert.False(built.Media.Enabled);
    }

    [Fact]
    public void ApplyProfile_Work_EnablesPrivacyMode()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var viewModel = new SettingsViewModel(configService);

        // Act
        viewModel.ApplyProfile(ProfileType.Work);
        var built = viewModel.BuildSettings();

        // Assert
        Assert.Equal(ProfileType.Work, viewModel.ActiveProfile);
        Assert.True(viewModel.PrivacyMode);
        Assert.True(viewModel.MediaEnabled);
        Assert.True(built.Notifications.PrivacyMode);
        Assert.True(built.Media.Enabled);
    }
}
