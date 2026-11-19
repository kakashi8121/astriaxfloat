using System.Windows;
using System.Windows.Media;
using AstriaXFloat.App.Services;
using AstriaXFloat.Core.Models;
using CoreThemeMode = AstriaXFloat.Core.Models.ThemeMode;

namespace AstriaXFloat.Tests.Unit;

public sealed class ThemeEngineTests
{
    [Fact]
    public void ParseHexColor_ValidSixDigitHex_ReturnsCorrectColor()
    {
        // Arrange
        var fallback = Color.FromRgb(0, 0, 0);

        // Act
        var color = ThemeManager.ParseHexColor("#B8C58D", fallback);

        // Assert
        Assert.Equal(0xB8, color.R);
        Assert.Equal(0xC5, color.G);
        Assert.Equal(0x8D, color.B);
        Assert.Equal(0xFF, color.A);
    }

    [Fact]
    public void ParseHexColor_ThreeDigitShorthand_ExpandsCorrectly()
    {
        // Arrange
        var fallback = Color.FromRgb(0, 0, 0);

        // Act (#F0A -> #FF00AA)
        var color = ThemeManager.ParseHexColor("#F0A", fallback);

        // Assert
        Assert.Equal(0xFF, color.R);
        Assert.Equal(0x00, color.G);
        Assert.Equal(0xAA, color.B);
    }

    [Fact]
    public void ParseHexColor_WithoutHashPrefix_ParsesCorrectly()
    {
        // Arrange
        var fallback = Color.FromRgb(0, 0, 0);

        // Act
        var color = ThemeManager.ParseHexColor("38BDF8", fallback);

        // Assert
        Assert.Equal(0x38, color.R);
        Assert.Equal(0xBD, color.G);
        Assert.Equal(0xF8, color.B);
    }

    [Fact]
    public void ParseHexColor_InvalidOrEmpty_ReturnsFallback()
    {
        // Arrange
        var fallback = Color.FromRgb(0x12, 0x34, 0x56);

        // Act
        var colorNull = ThemeManager.ParseHexColor(null, fallback);
        var colorEmpty = ThemeManager.ParseHexColor("", fallback);
        var colorInvalid = ThemeManager.ParseHexColor("NOT_A_HEX", fallback);

        // Assert
        Assert.Equal(fallback, colorNull);
        Assert.Equal(fallback, colorEmpty);
        Assert.Equal(fallback, colorInvalid);
    }

    [Fact]
    public void DeriveAccentPalette_CalculatesGlowAndHalo()
    {
        // Arrange & Act
        var palette = ThemeManager.DeriveAccentPalette("#B8C58D");

        // Assert
        Assert.Equal(0xB8, palette.Primary.R);
        Assert.Equal(0xC5, palette.Primary.G);
        Assert.Equal(0x8D, palette.Primary.B);

        // Glow should have alpha 0x55
        Assert.Equal(0x55, palette.Glow.A);
        Assert.Equal(0xB8, palette.Glow.R);

        // Halo should have alpha 0x88
        Assert.Equal(0x88, palette.Halo.A);
        Assert.Equal(0xB8, palette.Halo.R);
    }

    [Fact]
    public void ApplyAppearance_PopulatesResourceDictionaryAndFiresEvent()
    {
        // Arrange
        var dict = new ResourceDictionary();
        var appearance = new AppearanceSettings
        {
            AccentColorHex = "#10B981",
            GlassOpacity = 0.75,
            BorderOpacity = 0.30,
            Theme = CoreThemeMode.Dark
        };

        bool eventFired = false;
        void OnAppearanceChanged(AppearanceSettings s) => eventFired = true;
        ThemeManager.AppearanceChanged += OnAppearanceChanged;

        try
        {
            // Act
            ThemeManager.ApplyAppearance(appearance, dict);

            // Assert
            Assert.True(eventFired);
            Assert.True(dict.Contains("AccentSageBrush"));
            Assert.True(dict.Contains("IslandBackgroundBrush"));
            Assert.True(dict.Contains("IslandOuterBorderGradient"));
            Assert.True(dict.Contains("GlassCardBrush"));
            Assert.True(dict.Contains("GlassBorderGradient"));
            Assert.True(dict.Contains("MusicCardBrush"));
            Assert.True(dict.Contains("MusicHaloEffect"));
            Assert.True(dict.Contains("PipGlowEffect"));

            // Check brush color matches #10B981
            var brush = Assert.IsType<SolidColorBrush>(dict["AccentSageBrush"]);
            Assert.Equal(0x10, brush.Color.R);
            Assert.Equal(0xB9, brush.Color.G);
            Assert.Equal(0x81, brush.Color.B);
        }
        finally
        {
            ThemeManager.AppearanceChanged -= OnAppearanceChanged;
        }
    }

    [Fact]
    public void ApplyAppearance_LightMode_SetsDarkTextBrushes()
    {
        // Arrange
        var dict = new ResourceDictionary();
        var lightAppearance = new AppearanceSettings
        {
            Theme = CoreThemeMode.Light,
            AccentColorHex = "#3B82F6"
        };

        // Act
        ThemeManager.ApplyAppearance(lightAppearance, dict);

        // Assert
        var textBrush = Assert.IsType<SolidColorBrush>(dict["TextPrimaryBrush"]);
        // Light theme primary text should be dark (#181A20)
        Assert.True(textBrush.Color.R < 0x50);
        Assert.True(textBrush.Color.G < 0x50);
        Assert.True(textBrush.Color.B < 0x50);
    }
}
