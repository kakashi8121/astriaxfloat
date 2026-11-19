using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Core.Interfaces;

public interface IConfigService
{
    AppSettings CurrentSettings { get; }
    string ConfigFilePath { get; }
    bool IsPortable { get; }
    event EventHandler<AppSettings>? SettingsChanged;

    AppSettings LoadSettings();
    Task<bool> SaveSettingsAsync(AppSettings newSettings);
    bool RestoreFromBackup();
    AppSettings ResetToDefaults();
}
