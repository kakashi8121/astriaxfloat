using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using AstriaXFloat.Core.Models;
using CoreThemeMode = AstriaXFloat.Core.Models.ThemeMode;

namespace AstriaXFloat.App.Services;

/// <summary>
/// Runtime Dynamic Theming Engine for AstriaXFloat Glass V2.
/// Computes and applies dynamic color palettes, specular rim gradients,
/// glass opacities, and glow effects to Application resources in real time.
/// </summary>
public static class ThemeManager
{
    private static readonly Color DefaultSageColor = Color.FromRgb(0xB8, 0xC5, 0x8D); // #B8C58D
    private static readonly Color DefaultAmberColor = Color.FromRgb(0xE0, 0xA9, 0x6D); // #E0A96D

    public static event Action<AppearanceSettings>? AppearanceChanged;

    /// <summary>
    /// Parses a hexadecimal color string (#RGB, #RRGGBB, #AARRGGBB, or raw hex) with a fallback.
    /// </summary>
    public static Color ParseHexColor(string? hex, Color fallback)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return fallback;
        }

        string cleaned = hex.Trim().TrimStart('#');

        try
        {
            if (cleaned.Length == 3) // RGB -> RRGGBB
            {
                byte r = byte.Parse(new string(cleaned[0], 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte g = byte.Parse(new string(cleaned[1], 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte b = byte.Parse(new string(cleaned[2], 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                return Color.FromRgb(r, g, b);
            }
            if (cleaned.Length == 6) // RRGGBB
            {
                byte r = byte.Parse(cleaned.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte g = byte.Parse(cleaned.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte b = byte.Parse(cleaned.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                return Color.FromRgb(r, g, b);
            }
            if (cleaned.Length == 8) // AARRGGBB
            {
                byte a = byte.Parse(cleaned.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte r = byte.Parse(cleaned.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte g = byte.Parse(cleaned.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                byte b = byte.Parse(cleaned.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                return Color.FromArgb(a, r, g, b);
            }
        }
        catch
        {
            // Parse failure fallback
        }

        return fallback;
    }

    /// <summary>
    /// Derives primary, muted, glow, halo, and pip accent colors from a hex string.
    /// </summary>
    public static (Color Primary, Color Muted, Color Glow, Color Halo, Color Pip) DeriveAccentPalette(string? hex)
    {
        Color primary = ParseHexColor(hex, DefaultSageColor);

        // Muted accent: blend 75% primary with 25% white/gray
        byte mutedR = (byte)Math.Clamp((int)(primary.R * 0.82 + 35), 0, 255);
        byte mutedG = (byte)Math.Clamp((int)(primary.G * 0.82 + 35), 0, 255);
        byte mutedB = (byte)Math.Clamp((int)(primary.B * 0.82 + 35), 0, 255);
        Color muted = Color.FromRgb(mutedR, mutedG, mutedB);

        // Ambient glow (moderate alpha)
        Color glow = Color.FromArgb(0x55, primary.R, primary.G, primary.B);

        // Music halo (soft wide aura)
        Color halo = Color.FromArgb(0x88, primary.R, primary.G, primary.B);

        // Pip glow: vibrant high saturation
        byte pipR = (byte)Math.Clamp((int)(primary.R * 0.9 + 25), 0, 255);
        byte pipG = (byte)Math.Clamp((int)(primary.G * 0.9 + 25), 0, 255);
        byte pipB = (byte)Math.Clamp((int)(primary.B * 0.9 + 25), 0, 255);
        Color pip = Color.FromRgb(pipR, pipG, pipB);

        return (primary, muted, glow, halo, pip);
    }

    public static bool IsSystemInLightTheme()
    {
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            if (key?.GetValue("AppsUseLightTheme") is int val)
            {
                return val == 1;
            }
        }
        catch
        {
            // Fallback to false
        }
        return false;
    }

    public static bool IsEffectiveLightTheme(AppearanceSettings appearance)
    {
        return appearance.Theme switch
        {
            CoreThemeMode.Light => true,
            CoreThemeMode.Dark => false,
            _ => IsSystemInLightTheme()
        };
    }

    /// <summary>
    /// Applies the specified appearance settings to Application resources in real time.
    /// Thread-safe: dispatches to UI thread if necessary.
    /// </summary>
    public static void ApplyAppearance(AppearanceSettings appearance, ResourceDictionary? targetDict = null)
    {
        ArgumentNullException.ThrowIfNull(appearance);

        var app = System.Windows.Application.Current;
        if (app != null && !app.Dispatcher.CheckAccess())
        {
            app.Dispatcher.InvokeAsync(() => ApplyAppearance(appearance, targetDict));
            return;
        }

        var dict = targetDict ?? app?.Resources;
        if (dict == null) return;

        // 1. Accent Palette Derivation
        var (primary, muted, glow, halo, pip) = DeriveAccentPalette(appearance.AccentColorHex);

        dict["SageAccentColor"] = primary;
        dict["AccentSageColor"] = primary;
        dict["SageMutedColor"] = muted;
        dict["OliveGlowColor"] = glow;
        dict["MusicGlowHaloColor"] = halo;
        dict["PipGlowColor"] = pip;
        dict["AmberAccentColor"] = DefaultAmberColor;

        dict["SageAccentBrush"] = CreateFrozenBrush(primary);
        dict["AccentSageBrush"] = CreateFrozenBrush(primary);
        dict["SageMutedBrush"] = CreateFrozenBrush(muted);
        dict["PipGlowBrush"] = CreateFrozenBrush(pip);
        dict["AmberAccentBrush"] = CreateFrozenBrush(DefaultAmberColor);
        dict["AccentAmberBrush"] = CreateFrozenBrush(DefaultAmberColor);

        // 2. Opacity & Base Theme Tones
        double glassOpacity = Math.Clamp(appearance.GlassOpacity, 0.15, 0.98);
        byte glassAlpha = (byte)Math.Clamp((int)(glassOpacity * 255.0), 30, 250);

        bool isLight = IsEffectiveLightTheme(appearance);

        // Typography
        if (isLight)
        {
            dict["TextPrimaryBrush"] = CreateFrozenBrush(Color.FromRgb(0x18, 0x1A, 0x20));
            dict["TextSecondaryBrush"] = CreateFrozenBrush(Color.FromRgb(0x4B, 0x55, 0x63));
            dict["TextMutedBrush"] = CreateFrozenBrush(Color.FromRgb(0x6B, 0x72, 0x80));
        }
        else
        {
            dict["TextPrimaryBrush"] = CreateFrozenBrush(Color.FromRgb(0xEC, 0xEE, 0xE6));
            dict["TextSecondaryBrush"] = CreateFrozenBrush(Color.FromRgb(0x9B, 0xA0, 0x93));
            dict["TextMutedBrush"] = CreateFrozenBrush(Color.FromRgb(0x65, 0x6A, 0x5D));
        }

        // Glass Backgrounds
        Color glassBgColor;
        LinearGradientBrush islandBgGradient;
        LinearGradientBrush glassCardGradient;

        if (isLight)
        {
            glassBgColor = Color.FromArgb(glassAlpha, 0xF2, 0xF4, 0xF7);
            islandBgGradient = CreateGradient(
                Color.FromArgb(glassAlpha, 0xF8, 0xF9, 0xFA),
                Color.FromArgb(glassAlpha, 0xED, 0xEF, 0xF2));
            glassCardGradient = CreateGradient(
                Color.FromArgb(glassAlpha, 0xFF, 0xFF, 0xFF),
                Color.FromArgb(glassAlpha, 0xF1, 0xF3, 0xF6));
        }
        else
        {
            glassBgColor = Color.FromArgb(glassAlpha, 0x13, 0x14, 0x11);
            islandBgGradient = CreateGradient(
                Color.FromArgb(glassAlpha, 0x14, 0x16, 0x12),
                Color.FromArgb(glassAlpha, 0x10, 0x11, 0x0E));
            glassCardGradient = CreateGradient(
                Color.FromArgb(glassAlpha, 0x1E, 0x20, 0x1B),
                Color.FromArgb(glassAlpha, 0x17, 0x18, 0x15));
        }

        dict["GlassBgColor"] = glassBgColor;
        dict["GlassBgBrush"] = CreateFrozenBrush(glassBgColor);
        dict["IslandBackgroundBrush"] = islandBgGradient;
        dict["GlassCardGradient"] = glassCardGradient;
        dict["GlassCardBrush"] = glassCardGradient;
        dict["TileCardGradient"] = glassCardGradient;

        // 3. Specular Rim Borders (driven by BorderOpacity)
        double borderOpacity = Math.Clamp(appearance.BorderOpacity, 0.05, 0.80);
        byte rimTopAlpha = (byte)Math.Clamp((int)(borderOpacity * 255.0 * 1.6), 15, 255);
        byte rimMidAlpha = (byte)Math.Clamp((int)(borderOpacity * 255.0 * 0.7), 8, 200);
        byte rimBottomAlpha = (byte)Math.Clamp((int)(borderOpacity * 255.0 * 0.35), 4, 120);

        Color rimColor = isLight ? Color.FromRgb(0x00, 0x00, 0x00) : Color.FromRgb(0xFF, 0xFF, 0xFF);

        var outerBorderGradient = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1)
        };
        outerBorderGradient.GradientStops.Add(new GradientStop(Color.FromArgb(rimTopAlpha, rimColor.R, rimColor.G, rimColor.B), 0.0));
        outerBorderGradient.GradientStops.Add(new GradientStop(Color.FromArgb(rimMidAlpha, rimColor.R, rimColor.G, rimColor.B), 0.4));
        outerBorderGradient.GradientStops.Add(new GradientStop(Color.FromArgb(rimBottomAlpha, rimColor.R, rimColor.G, rimColor.B), 1.0));
        outerBorderGradient.Freeze();

        dict["PillBorderGradient"] = outerBorderGradient;
        dict["IslandOuterBorderGradient"] = outerBorderGradient;

        // Tile / Card inner border
        byte innerRimTop = (byte)Math.Clamp((int)(borderOpacity * 255.0 * 1.3), 10, 220);
        byte innerRimMid = (byte)Math.Clamp((int)(borderOpacity * 255.0 * 0.5), 5, 150);
        byte innerRimBottom = (byte)Math.Clamp((int)(borderOpacity * 255.0 * 0.25), 2, 80);

        var innerBorderGradient = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1)
        };
        innerBorderGradient.GradientStops.Add(new GradientStop(Color.FromArgb(innerRimTop, rimColor.R, rimColor.G, rimColor.B), 0.0));
        innerBorderGradient.GradientStops.Add(new GradientStop(Color.FromArgb(innerRimMid, rimColor.R, rimColor.G, rimColor.B), 0.35));
        innerBorderGradient.GradientStops.Add(new GradientStop(Color.FromArgb(innerRimBottom, rimColor.R, rimColor.G, rimColor.B), 1.0));
        innerBorderGradient.Freeze();

        dict["TileBorderGradient"] = innerBorderGradient;
        dict["GlassBorderGradient"] = innerBorderGradient;

        // 4. Music Card Accent Tint (Tints smoothly to the chosen accent!)
        byte musicTopR, musicTopG, musicTopB;
        byte musicBotR, musicBotG, musicBotB;

        if (isLight)
        {
            musicTopR = (byte)Math.Clamp((int)(primary.R * 0.15 + 0xE2), 0, 255);
            musicTopG = (byte)Math.Clamp((int)(primary.G * 0.15 + 0xE2), 0, 255);
            musicTopB = (byte)Math.Clamp((int)(primary.B * 0.15 + 0xE2), 0, 255);

            musicBotR = (byte)Math.Clamp((int)(primary.R * 0.10 + 0xD8), 0, 255);
            musicBotG = (byte)Math.Clamp((int)(primary.G * 0.10 + 0xD8), 0, 255);
            musicBotB = (byte)Math.Clamp((int)(primary.B * 0.10 + 0xD8), 0, 255);
        }
        else
        {
            musicTopR = (byte)Math.Clamp((int)(primary.R * 0.18 + 0x14), 0, 255);
            musicTopG = (byte)Math.Clamp((int)(primary.G * 0.18 + 0x14), 0, 255);
            musicTopB = (byte)Math.Clamp((int)(primary.B * 0.18 + 0x14), 0, 255);

            musicBotR = (byte)Math.Clamp((int)(primary.R * 0.11 + 0x10), 0, 255);
            musicBotG = (byte)Math.Clamp((int)(primary.G * 0.11 + 0x10), 0, 255);
            musicBotB = (byte)Math.Clamp((int)(primary.B * 0.11 + 0x10), 0, 255);
        }

        var musicCardGradient = CreateGradient(
            Color.FromArgb(glassAlpha, musicTopR, musicTopG, musicTopB),
            Color.FromArgb(glassAlpha, musicBotR, musicBotG, musicBotB));

        dict["MusicCardGradient"] = musicCardGradient;
        dict["MusicCardBrush"] = musicCardGradient;

        // Music Card Border (tinted border)
        var musicBorderGradient = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1)
        };
        musicBorderGradient.GradientStops.Add(new GradientStop(Color.FromArgb(0x70, primary.R, primary.G, primary.B), 0.0));
        musicBorderGradient.GradientStops.Add(new GradientStop(Color.FromArgb(0x28, primary.R, primary.G, primary.B), 1.0));
        musicBorderGradient.Freeze();
        dict["MusicBorderGradient"] = musicBorderGradient;

        // 5. Effects
        var musicHalo = new DropShadowEffect
        {
            BlurRadius = 28,
            Color = halo,
            Opacity = 0.40,
            ShadowDepth = 0
        };
        musicHalo.Freeze();
        dict["MusicHaloEffect"] = musicHalo;

        var pipGlow = new DropShadowEffect
        {
            BlurRadius = 6,
            Color = pip,
            Opacity = 0.85,
            ShadowDepth = 0
        };
        pipGlow.Freeze();
        dict["PipGlowEffect"] = pipGlow;

        // Notify subscribers (such as IslandWindow for position / backdrop updates)
        AppearanceChanged?.Invoke(appearance);
    }

    private static SolidColorBrush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static LinearGradientBrush CreateGradient(Color top, Color bottom)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1)
        };
        brush.GradientStops.Add(new GradientStop(top, 0.0));
        brush.GradientStops.Add(new GradientStop(bottom, 1.0));
        brush.Freeze();
        return brush;
    }
}
