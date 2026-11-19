using System.Runtime.InteropServices;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Platform.Native;

namespace AstriaXFloat.Platform.Backdrop;

public static class DwmBackdropHelper
{
    private static readonly Version OsVersion = Environment.OSVersion.Version;

    public static bool IsWindows11 => OsVersion.Build >= 22000;
    public static bool IsWindows11_22H2OrNewer => OsVersion.Build >= 22621;

    public static bool ApplyBackdrop(nint hwnd, BackdropType backdropType, bool isDarkTheme)
    {
        if (hwnd == nint.Zero) return false;

        try
        {
            // Set Dark Mode attribute
            int darkMode = isDarkTheme ? 1 : 0;
            Dwmapi.DwmSetWindowAttribute(hwnd, Dwmapi.DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));

            // Set rounded corners on Windows 11
            if (IsWindows11)
            {
                int cornerPreference = Dwmapi.DWMWCP_ROUND;
                Dwmapi.DwmSetWindowAttribute(hwnd, Dwmapi.DWMWA_WINDOW_CORNER_PREFERENCE, ref cornerPreference, sizeof(int));
            }

            // Windows 11 22H2+ backdrop API
            if (IsWindows11_22H2OrNewer)
            {
                int backdropValue = backdropType switch
                {
                    BackdropType.Mica => Dwmapi.DWMSBT_MAINWINDOW,
                    BackdropType.Acrylic => Dwmapi.DWMSBT_TRANSIENTWINDOW,
                    _ => Dwmapi.DWMSBT_NONE
                };

                int hr = Dwmapi.DwmSetWindowAttribute(
                    hwnd,
                    Dwmapi.DWMWA_SYSTEMBACKDROP_TYPE,
                    ref backdropValue,
                    sizeof(int));

                if (hr == 0 && backdropValue != Dwmapi.DWMSBT_NONE)
                {
                    return true;
                }
            }

            // Fallback: Extend margins into client area
            var margins = new Dwmapi.MARGINS(-1);
            Dwmapi.DwmExtendFrameIntoClientArea(hwnd, ref margins);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
