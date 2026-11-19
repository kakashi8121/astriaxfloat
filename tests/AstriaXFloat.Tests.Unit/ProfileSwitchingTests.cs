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

        // Assert
        Assert.Equal(ProfileType.Gaming, viewModel.WorkingSettings.ActiveProfile);
        Assert.True(viewModel.WorkingSettings.Gaming.AutoDetectFullscreen);
        Assert.Equal(FullscreenAction.Hide, viewModel.WorkingSettings.Gaming.Action);
        Assert.True(viewModel.WorkingSettings.Performance.PerformanceMode);
        Assert.False(viewModel.WorkingSettings.Notifications.Enabled);
    }

    [Fact]
    public void ApplyProfile_BatterySaver_DisablesBlurAndAnimations()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var viewModel = new SettingsViewModel(configService);

        // Act
        viewModel.ApplyProfile(ProfileType.BatterySaver);

        // Assert
        Assert.Equal(ProfileType.BatterySaver, viewModel.WorkingSettings.ActiveProfile);
        Assert.True(viewModel.WorkingSettings.Performance.DisableBlur);
        Assert.True(viewModel.WorkingSettings.Performance.DisableAnimations);
        Assert.Equal(BackdropType.TranslucentSolid, viewModel.WorkingSettings.Appearance.Backdrop);
    }

    [Fact]
    public void ApplyProfile_Minimal_ReducesIdleDimensions()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var viewModel = new SettingsViewModel(configService);

        // Act
        viewModel.ApplyProfile(ProfileType.Minimal);

        // Assert
        Assert.Equal(ProfileType.Minimal, viewModel.WorkingSettings.ActiveProfile);
        Assert.True(viewModel.WorkingSettings.Behavior.IdleWidth < 150);
        Assert.False(viewModel.WorkingSettings.Media.Enabled);
    }

    [Fact]
    public void ApplyProfile_Work_EnablesPrivacyMode()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var viewModel = new SettingsViewModel(configService);

        // Act
        viewModel.ApplyProfile(ProfileType.Work);

        // Assert
        Assert.Equal(ProfileType.Work, viewModel.WorkingSettings.ActiveProfile);
        Assert.True(viewModel.WorkingSettings.Notifications.PrivacyMode);
        Assert.True(viewModel.WorkingSettings.Media.Enabled);
    }
}
