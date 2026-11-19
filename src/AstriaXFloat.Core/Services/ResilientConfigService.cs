using System.Text.Json;
using System.Text.Json.Serialization;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Core.Services;

/// <summary>
/// Resilient configuration engine with atomic transactional writes, automatic backup,
/// corruption detection & recovery, and portable mode support.
/// </summary>
public sealed class ResilientConfigService : IConfigService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly string _customBasePath;
    private readonly ILogService? _logger;
    private readonly object _lock = new();

    private AppSettings _currentSettings;

    public AppSettings CurrentSettings
    {
        get
        {
            lock (_lock)
            {
                return _currentSettings;
            }
        }
        private set
        {
            lock (_lock)
            {
                _currentSettings = value;
            }
        }
    }

    public string ConfigFilePath { get; }
    public string BackupFilePath { get; }
    public bool IsPortable { get; }

    public event EventHandler<AppSettings>? SettingsChanged;

    public ResilientConfigService(string? customBasePath = null, ILogService? logger = null)
    {
        _logger = logger;
        bool isPortable = false;
        if (customBasePath != null)
        {
            _customBasePath = customBasePath;
            IsPortable = false;
        }
        else
        {
            _customBasePath = ResolveDefaultConfigDirectory(out isPortable);
            IsPortable = isPortable;
        }

        Directory.CreateDirectory(_customBasePath);
        ConfigFilePath = Path.Combine(_customBasePath, "config.json");
        BackupFilePath = Path.Combine(_customBasePath, "config.json.bak");

        _currentSettings = LoadSettings();
    }

    private static string ResolveDefaultConfigDirectory(out bool isPortable)
    {
        string appDir = AppDomain.CurrentDomain.BaseDirectory;
        string portableFlag = Path.Combine(appDir, "portable.flag");

        if (File.Exists(portableFlag))
        {
            isPortable = true;
            return Path.Combine(appDir, "Config");
        }

        isPortable = false;
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "AstriaXFloat");
    }

    public AppSettings LoadSettings()
    {
        lock (_lock)
        {
            if (File.Exists(ConfigFilePath))
            {
                try
                {
                    string json = File.ReadAllText(ConfigFilePath);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                        if (loaded != null)
                        {
                            _logger?.Info("Configuration loaded successfully from " + ConfigFilePath);
                            return MigrateIfNeeded(loaded);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger?.Warning("Failed to deserialize main config file. Attempting backup recovery.", ex);
                }

                // If main file failed or was corrupted, attempt backup recovery
                if (RestoreFromBackup())
                {
                    return _currentSettings;
                }

                // If backup also failed, preserve corrupted file and reset
                PreserveCorruptedFile();
            }

            // Fresh start or fallback
            _logger?.Info("Initializing default settings.");
            var defaults = new AppSettings();
            SaveSettingsInternal(defaults);
            return defaults;
        }
    }

    public async Task<bool> SaveSettingsAsync(AppSettings newSettings)
    {
        ArgumentNullException.ThrowIfNull(newSettings);

        return await Task.Run(() =>
        {
            lock (_lock)
            {
                return SaveSettingsInternal(newSettings);
            }
        }).ConfigureAwait(false);
    }

    private bool SaveSettingsInternal(AppSettings newSettings)
    {
        EventHandler<AppSettings>? handler = null;
        try
        {
            string tempFile = ConfigFilePath + ".tmp";
            string json = JsonSerializer.Serialize(newSettings, JsonOptions);

            using (var stream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(stream))
            {
                writer.Write(json);
                writer.Flush();
                stream.Flush(flushToDisk: true);
            }

            if (File.Exists(ConfigFilePath))
            {
                try
                {
                    File.Replace(tempFile, ConfigFilePath, BackupFilePath, ignoreMetadataErrors: true);
                }
                catch
                {
                    // Fallback if File.Replace fails on certain filesystems
                    if (File.Exists(BackupFilePath))
                    {
                        File.Delete(BackupFilePath);
                    }
                    File.Copy(ConfigFilePath, BackupFilePath);
                    File.Delete(ConfigFilePath);
                    File.Move(tempFile, ConfigFilePath);
                }
            }
            else
            {
                File.Move(tempFile, ConfigFilePath);
            }

            _currentSettings = newSettings;
            handler = SettingsChanged;
            _logger?.Info("Settings saved atomically.");
        }
        catch (Exception ex)
        {
            _logger?.Error("Critical failure saving configuration atomically.", ex);
            return false;
        }

        // Fire outside the lock
        handler?.Invoke(this, newSettings);
        return true;
    }

    public bool RestoreFromBackup()
    {
        lock (_lock)
        {
            if (!File.Exists(BackupFilePath))
            {
                return false;
            }

            try
            {
                string json = File.ReadAllText(BackupFilePath);
                var backupSettings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (backupSettings != null)
                {
                    _logger?.Warning("Successfully restored configuration from backup file.");
                    SaveSettingsInternal(backupSettings);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger?.Error("Backup configuration file was also invalid.", ex);
            }

            return false;
        }
    }

    public AppSettings ResetToDefaults()
    {
        lock (_lock)
        {
            var defaults = new AppSettings();
            SaveSettingsInternal(defaults);
            return defaults;
        }
    }

    private void PreserveCorruptedFile()
    {
        try
        {
            if (File.Exists(ConfigFilePath))
            {
                string timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
                string corruptPath = Path.Combine(_customBasePath, $"config.corrupt_{timestamp}.json");
                File.Move(ConfigFilePath, corruptPath, overwrite: true);
                _logger?.Warning($"Corrupted config preserved at {corruptPath}");
            }
        }
        catch (Exception ex)
        {
            _logger?.Error("Failed to preserve corrupted config file.", ex);
        }
    }

    private static AppSettings MigrateIfNeeded(AppSettings settings)
    {
        // Future migrations hook: if schemaVersion < current, transform and return updated
        return settings;
    }
}
