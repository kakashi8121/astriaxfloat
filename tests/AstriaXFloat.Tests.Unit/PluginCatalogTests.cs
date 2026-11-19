using System.Collections.Generic;
using System.Linq;
using AstriaXFloat.App.Services;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;
using Xunit;

namespace AstriaXFloat.Tests.Unit;

public class PluginCatalogTests
{
    [Fact]
    public void Catalog_ContainsExactly45Plugins()
    {
        var all = PluginCatalogService.GetAllPlugins();
        Assert.Equal(45, all.Count);
    }

    [Fact]
    public void Catalog_AllPluginsHaveValidMetadata()
    {
        var all = PluginCatalogService.GetAllPlugins();
        var uniqueIds = new HashSet<string>();

        foreach (var p in all)
        {
            Assert.False(string.IsNullOrWhiteSpace(p.Id), "Plugin ID must not be empty");
            Assert.True(uniqueIds.Add(p.Id), $"Duplicate plugin ID: {p.Id}");
            Assert.False(string.IsNullOrWhiteSpace(p.Name), $"Plugin {p.Id} has empty Name");
            Assert.False(string.IsNullOrWhiteSpace(p.Author), $"Plugin {p.Id} has empty Author");
            Assert.False(string.IsNullOrWhiteSpace(p.Version), $"Plugin {p.Id} has empty Version");
            Assert.False(string.IsNullOrWhiteSpace(p.Description), $"Plugin {p.Id} has empty Description");
            Assert.False(string.IsNullOrWhiteSpace(p.IconGlyph), $"Plugin {p.Id} has empty IconGlyph");
            Assert.False(string.IsNullOrWhiteSpace(p.TechStack), $"Plugin {p.Id} has empty TechStack");
        }
    }

    [Theory]
    [InlineData("notifications", "Notifications", "Luke")]
    [InlineData("device_battery", "Device Battery", "Gegucha")]
    [InlineData("screen_recorder", "Screen Recorder", "Gegucha")]
    [InlineData("password_generator", "Password Generator · Parola", "OKAN DURMAZ")]
    [InlineData("tetris", "Tetris · Bloklar", "OKAN DURMAZ")]
    [InlineData("ping_monitor", "Ping monitor", "Archie")]
    [InlineData("water", "Water", "Usman Sajid")]
    [InlineData("disk_space", "Disk space", "Fenn team")]
    public void Catalog_MatchesExpectedReferenceDetails(string id, string expectedName, string expectedAuthor)
    {
        var all = PluginCatalogService.GetAllPlugins();
        var plugin = all.FirstOrDefault(p => p.Id == id);

        Assert.NotNull(plugin);
        Assert.Equal(expectedName, plugin.Name);
        Assert.Equal(expectedAuthor, plugin.Author);
    }

    [Fact]
    public void GetPluginsWithSettings_AppliesSavedDisabledStates()
    {
        var states = new Dictionary<string, bool>
        {
            ["game_library"] = false,
            ["tetris"] = false
        };

        var plugins = PluginCatalogService.GetPluginsWithSettings(states);

        var gameLib = plugins.First(p => p.Id == "game_library");
        var tetris = plugins.First(p => p.Id == "tetris");
        var notifs = plugins.First(p => p.Id == "notifications");

        Assert.False(gameLib.IsEnabled);
        Assert.False(tetris.IsEnabled);
        Assert.True(notifs.IsEnabled);
    }

    [Fact]
    public void PasswordGenerator_GeneratesRequestedLength()
    {
        string pwd = PluginLauncherService.GenerateSecurePassword(18);

        Assert.Equal(18, pwd.Length);
        Assert.False(string.IsNullOrWhiteSpace(pwd));
    }

    [Fact]
    public void DiceRoller_ExecutesSuccessfully()
    {
        var dicePlugin = PluginCatalogService.GetAllPlugins().First(p => p.Id == "dice");
        string result = PluginLauncherService.ExecutePlugin(dicePlugin);

        Assert.Contains("Dice Roll", result);
    }

    [Fact]
    public void PingLatency_ExecutesWithoutCrashing()
    {
        string result = PluginLauncherService.CheckPingLatency("8.8.8.8");

        Assert.False(string.IsNullOrWhiteSpace(result));
    }

    [Fact]
    public void PluginItem_RaisesPropertyChangedWhenToggled()
    {
        var item = new PluginItem { Id = "test", Name = "Test" };
        bool raised = false;
        item.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(PluginItem.IsEnabled))
            {
                raised = true;
            }
        };

        item.IsEnabled = false;

        Assert.True(raised);
        Assert.False(item.IsEnabled);
    }
}
