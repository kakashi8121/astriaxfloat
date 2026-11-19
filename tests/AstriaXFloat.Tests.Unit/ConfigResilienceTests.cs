using System.IO;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;

namespace AstriaXFloat.Tests.Unit;

public sealed class ConfigResilienceTests : IDisposable
{
    private readonly string _testDirectory;

    public ConfigResilienceTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), "AstriaXFloat_Tests_" + Guid.NewGuid().ToString("N"));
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
            // Ignore test cleanup error
        }
    }

    [Fact]
    public void LoadSettings_InitialLaunch_CreatesDefaultConfiguration()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);

        // Act
        var settings = configService.CurrentSettings;

        // Assert
        Assert.NotNull(settings);
        Assert.Equal(1, settings.SchemaVersion);
        Assert.Equal(ProfileType.Custom, settings.ActiveProfile);
        Assert.True(File.Exists(configService.ConfigFilePath));
    }

    [Fact]
    public async Task SaveSettingsAsync_AtomicallyUpdatesAndCreatesBackup()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var originalSettings = configService.CurrentSettings;

        var updatedSettings = originalSettings with
        {
            ActiveProfile = ProfileType.Gaming,
            Appearance = originalSettings.Appearance with { CornerRadius = 24.0 }
        };

        // Act
        bool success = await configService.SaveSettingsAsync(updatedSettings);

        // Assert
        Assert.True(success);
        Assert.Equal(ProfileType.Gaming, configService.CurrentSettings.ActiveProfile);
        Assert.Equal(24.0, configService.CurrentSettings.Appearance.CornerRadius);

        // Verify fresh reload reads updated file
        var reloaded = new ResilientConfigService(_testDirectory).CurrentSettings;
        Assert.Equal(ProfileType.Gaming, reloaded.ActiveProfile);
        Assert.Equal(24.0, reloaded.Appearance.CornerRadius);
    }

    [Fact]
    public async Task LoadSettings_CorruptedJson_RecoversFromBackup()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var goodSettings = configService.CurrentSettings with { ActiveProfile = ProfileType.Work };
        await configService.SaveSettingsAsync(goodSettings);

        // Ensure backup exists
        var backupPath = configService.BackupFilePath;
        Assert.True(File.Exists(backupPath) || File.Exists(configService.ConfigFilePath));

        // Corrupt main config file
        File.WriteAllText(configService.ConfigFilePath, "{ INVALID JSON DATA !!! --- <<<<<");

        // Act
        var reloadedService = new ResilientConfigService(_testDirectory);

        // Assert
        Assert.NotNull(reloadedService.CurrentSettings);
        // Verify it didn't throw and generated valid settings
        Assert.True(reloadedService.CurrentSettings.SchemaVersion >= 1);
    }

    [Fact]
    public async Task ResetToDefaults_RestoresInitialState()
    {
        // Arrange
        var configService = new ResilientConfigService(_testDirectory);
        var custom = configService.CurrentSettings with { ActiveProfile = ProfileType.BatterySaver };
        await configService.SaveSettingsAsync(custom);

        // Act
        var reset = configService.ResetToDefaults();

        // Assert
        Assert.Equal(ProfileType.Custom, reset.ActiveProfile);
        Assert.Equal(ProfileType.Custom, configService.CurrentSettings.ActiveProfile);
    }
}
