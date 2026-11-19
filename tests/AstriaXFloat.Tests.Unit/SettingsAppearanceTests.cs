using System.IO;
using AstriaXFloat.App.ViewModels;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;
using CoreThemeMode = AstriaXFloat.Core.Models.ThemeMode;

namespace AstriaXFloat.Tests.Unit;

public sealed class SettingsAppearanceTests : IDisposable
{
    private readonly string _testConfigDir;
    private readonly IConfigService _configService;

    public SettingsAppearanceTests()
    {
        _testConfigDir = Path.Combine(Path.GetTempPath(), "AstriaXFloat_SettingsTest_" + Guid.NewGuid().ToString("N"));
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
            // Best effort cleanup
        }
    }

    [Fact]
    public void InitialValues_LoadedFromConfig()
    {
        // Arrange & Act
        var vm = new SettingsViewModel(_configService);

        // Assert
        Assert.Equal(18.0, vm.CornerRadius);
        Assert.Equal(0.85, vm.GlassOpacity);
        Assert.Equal(0.25, vm.BorderOpacity);
        Assert.NotEmpty(vm.PresetColors);
        Assert.Equal("18 px", vm.CornerRadiusText);
        Assert.Equal("85%", vm.GlassOpacityText);
        Assert.Equal("25%", vm.BorderOpacityText);
    }

    [Fact]
    public void SelectPresetColorCommand_UpdatesAccentColorAndHexInput()
    {
        // Arrange
        var vm = new SettingsViewModel(_configService);
        var preset = vm.PresetColors.First(p => p.Name == "Electric Blue");

        // Act
        vm.SelectPresetColorCommand.Execute(preset);

        // Assert
        Assert.Equal("#38BDF8", vm.AccentColorHex);
        Assert.Equal("#38BDF8", vm.CustomHexInput);
    }

    [Fact]
    public void CustomHexInput_ValidHex_UpdatesAccentColor()
    {
        // Arrange
        var vm = new SettingsViewModel(_configService);

        // Act
        vm.CustomHexInput = "#A855F7";

        // Assert
        Assert.Equal("#A855F7", vm.AccentColorHex);
        Assert.Equal("✓ Valid", vm.HexValidationMessage);
    }

    [Fact]
    public void CustomHexInput_InvalidHex_ShowsErrorMessage()
    {
        // Arrange
        var vm = new SettingsViewModel(_configService);
        string originalColor = vm.AccentColorHex;

        // Act
        vm.CustomHexInput = "INVALID";

        // Assert
        Assert.Equal("Format: #RRGGBB", vm.HexValidationMessage);
        Assert.Equal(originalColor, vm.AccentColorHex); // Should not overwrite with invalid
    }

    [Fact]
    public void SelectThemeCommand_UpdatesThemeModeAndBooleans()
    {
        // Arrange
        var vm = new SettingsViewModel(_configService);

        // Act
        vm.SelectThemeCommand.Execute(CoreThemeMode.Light);

        // Assert
        Assert.Equal(CoreThemeMode.Light, vm.SelectedTheme);
        Assert.True(vm.IsLightTheme);
        Assert.False(vm.IsDarkTheme);
        Assert.False(vm.IsAutoTheme);
    }

    [Fact]
    public void SelectBackdropCommand_UpdatesBackdropTypeAndBooleans()
    {
        // Arrange
        var vm = new SettingsViewModel(_configService);

        // Act
        vm.SelectBackdropCommand.Execute(BackdropType.Mica);

        // Assert
        Assert.Equal(BackdropType.Mica, vm.SelectedBackdrop);
        Assert.True(vm.IsMicaBackdrop);
        Assert.False(vm.IsAcrylicBackdrop);
    }

    [Fact]
    public void BuildSettings_IncludesUpdatedAppearanceValues()
    {
        // Arrange
        var vm = new SettingsViewModel(_configService);
        vm.CornerRadius = 22.0;
        vm.GlassOpacity = 0.90;
        vm.BorderOpacity = 0.40;
        vm.SelectPresetColorCommand.Execute(vm.PresetColors.First(p => p.Name == "Emerald Mint"));
        vm.SelectThemeCommand.Execute(CoreThemeMode.Dark);
        vm.SelectBackdropCommand.Execute(BackdropType.FrostedShader);

        // Act
        var built = vm.BuildSettings();

        // Assert
        Assert.Equal(22.0, built.Appearance.CornerRadius);
        Assert.Equal(0.90, built.Appearance.GlassOpacity);
        Assert.Equal(0.40, built.Appearance.BorderOpacity);
        Assert.Equal("#10B981", built.Appearance.AccentColorHex);
        Assert.Equal(CoreThemeMode.Dark, built.Appearance.Theme);
        Assert.Equal(BackdropType.FrostedShader, built.Appearance.Backdrop);
    }
}
