using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Platform.Services;

namespace AstriaXFloat.App.Services;

public static class PluginLauncherService
{
    public static string ExecutePlugin(PluginItem? plugin)
    {
        if (plugin == null)
        {
            return "No plugin selected.";
        }

        try
        {
            switch (plugin.Id)
            {
                case "display_mode":
                    Process.Start("DisplaySwitch.exe");
                    return "Opened Windows Display Switcher";

                case "screen_recorder":
                    SystemToolsService.LaunchSnippingTool();
                    return "Opened Screen Recorder / Snipping Tool";

                case "audio_switch":
                    TryLaunchUri("ms-settings:sound");
                    return "Opened Sound Output Settings";

                case "desktops":
                    TryStartProcess("explorer.exe", "shell:::{3080F90D-D7AD-11D9-BA4E-0050DA6177CB}");
                    return "Opened Windows Task View / Desktops";

                case "game_library":
                    TryLaunchUri("steam://open/games");
                    return "Opened Game Library (Steam / Xbox)";

                case "password_generator":
                    string pwd = GenerateSecurePassword(16);
                    TrySetClipboard(pwd);
                    return $"Generated password copied to clipboard: {pwd}";

                case "dice":
                    int d6 = RandomNumberGenerator.GetInt32(1, 7);
                    int d20 = RandomNumberGenerator.GetInt32(1, 21);
                    return $"Dice Roll: d6 = [{d6}], d20 = [{d20}]";

                case "ping_monitor":
                    return CheckPingLatency("8.8.8.8");

                case "unit_converter":
                    SystemToolsService.LaunchCalculator();
                    return "Opened Unit Converter & Calculator";

                case "disk_space":
                    TryStartProcess("explorer.exe", "");
                    return "Opened File Explorer Drives";

                case "translate":
                    TryLaunchUri("https://translate.google.com");
                    return "Opened Google Translate";

                case "crypto":
                    TryLaunchUri("https://www.coingecko.com");
                    return "Opened Crypto Price Tracker";

                case "football":
                case "live_scores":
                    TryLaunchUri("https://www.espn.com/soccer/scoreboard");
                    return "Opened Live Football Scores";

                case "github_stars":
                    TryLaunchUri("https://github.com");
                    return "Opened GitHub Repositories";

                case "eye_break":
                    return "Eye Break (20-20-20): Look at an object 20 feet away for 20 seconds!";

                case "water":
                    return "Hydration Alert: Time to drink a fresh glass of water!";

                case "ambient_soundboard":
                    return "Lo-Fi Ambient Soundboard active.";

                case "shelf":
                    SystemToolsService.LaunchNotepad();
                    return "Opened Text Shelf / Notepad";

                default:
                    return $"{plugin.Name} ({plugin.Version}) is active.";
            }
        }
        catch (Exception ex)
        {
            return $"Error launching {plugin.Name}: {ex.Message}";
        }
    }

    public static string GenerateSecurePassword(int length = 16)
    {
        const string chars = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789!@#$%^&*";
        var sb = new StringBuilder(length);
        for (int i = 0; i < length; i++)
        {
            int index = RandomNumberGenerator.GetInt32(0, chars.Length);
            sb.Append(chars[index]);
        }
        return sb.ToString();
    }

    public static string CheckPingLatency(string host = "8.8.8.8")
    {
        try
        {
            using var ping = new Ping();
            var reply = ping.Send(host, 1200);
            if (reply.Status == IPStatus.Success)
            {
                return $"Ping to {host}: {reply.RoundtripTime} ms (Connected)";
            }
            return $"Ping status: {reply.Status}";
        }
        catch
        {
            return $"Ping check: Host {host} unreachable";
        }
    }

    private static void TryLaunchUri(string uri)
    {
        try
        {
            Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
        }
        catch
        {
        }
    }

    private static void TryStartProcess(string fileName, string args)
    {
        try
        {
            Process.Start(new ProcessStartInfo(fileName, args) { UseShellExecute = true });
        }
        catch
        {
        }
    }

    public static bool TrySetClipboard(string text)
    {
        void SetClipboardAction()
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                try
                {
                    Clipboard.SetText(text);
                    return;
                }
                catch (System.Runtime.InteropServices.COMException)
                {
                    Thread.Sleep(25);
                }
                catch
                {
                    break;
                }
            }
        }

        try
        {
            if (Application.Current?.Dispatcher != null && !Application.Current.Dispatcher.CheckAccess())
            {
                Application.Current.Dispatcher.Invoke(SetClipboardAction);
                return true;
            }

            if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
            {
                SetClipboardAction();
                return true;
            }

            var thread = new Thread(SetClipboardAction);
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            return thread.Join(500);
        }
        catch
        {
            return false;
        }
    }
}
