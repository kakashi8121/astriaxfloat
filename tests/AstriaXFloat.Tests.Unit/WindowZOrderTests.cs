using System.IO;
using System.Text.Json;
using AstriaXFloat.App.ViewModels;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;

namespace AstriaXFloat.Tests.Unit;

public sealed class WindowZOrderTests : IDisposable
{
    private readonly string _testConfigDir;
    private readonly IConfigService _configService;

    public WindowZOrderTests()
    {
        _testConfigDir = Path.Combine(Path.GetTempPath(), "AstriaXFloat_ZOrderTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testConfigDir);
        _configService = new ResilientConfigService(_testConfigDir);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_testConfigDir))
            {
                Directory.Delete(_testConfigDir, true);
            }
        }
        catch
        {
            // Best effort test cleanup
        }
    }

    [Fact]
    public void BehaviorSettings_DefaultAlwaysOnTop_IsTrue()
    {
        var behavior = new BehaviorSettings();
        Assert.True(behavior.AlwaysOnTop);
    }

    [Fact]
    public void BehaviorSettings_Serialization_PreservesAlwaysOnTop()
    {
        var original = new AppSettings
        {
            Behavior = new BehaviorSettings
            {
                AlwaysOnTop = false
            }
        };

        string json = JsonSerializer.Serialize(original);
        var deserialized = JsonSerializer.Deserialize<AppSettings>(json);

        Assert.NotNull(deserialized);
        Assert.False(deserialized.Behavior.AlwaysOnTop);
    }

    [Fact]
    public async Task ResilientConfigService_AlwaysOnTop_PersistsAndLoadsCorrectly()
    {
        var updated = _configService.CurrentSettings with
        {
            Behavior = _configService.CurrentSettings.Behavior with { AlwaysOnTop = false }
        };

        bool saved = await _configService.SaveSettingsAsync(updated);
        Assert.True(saved);

        var loaded = _configService.LoadSettings();
        Assert.False(loaded.Behavior.AlwaysOnTop);
    }

    [Fact]
    public void SettingsViewModel_AlwaysOnTop_UpdatesBadgeAndFlags()
    {
        var vm = new SettingsViewModel(_configService);

        Assert.True(vm.AlwaysOnTop);
        Assert.True(vm.IsAlwaysOnTopMode);
        Assert.False(vm.IsDisplayOnlyMode);
        Assert.Equal("ALWAYS ON TOP", vm.DisplayModeBadgeText);

        vm.AlwaysOnTop = false;

        Assert.False(vm.AlwaysOnTop);
        Assert.False(vm.IsAlwaysOnTopMode);
        Assert.True(vm.IsDisplayOnlyMode);
        Assert.Equal("DISPLAY ONLY (DESKTOP)", vm.DisplayModeBadgeText);
    }

    [Fact]
    public void SettingsViewModel_LoadAndBuildSettings_RoundtripsAlwaysOnTop()
    {
        var vm = new SettingsViewModel(_configService);

        vm.AlwaysOnTop = false;
        var built = vm.BuildSettings();
        Assert.False(built.Behavior.AlwaysOnTop);

        vm.AlwaysOnTop = true;
        var builtTrue = vm.BuildSettings();
        Assert.True(builtTrue.Behavior.AlwaysOnTop);
    }
}
