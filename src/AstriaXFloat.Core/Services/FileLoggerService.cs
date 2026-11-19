using System.Collections.Concurrent;
using AstriaXFloat.Core.Interfaces;

namespace AstriaXFloat.Core.Services;

public sealed class FileLoggerService : ILogService
{
    private readonly string _logDirectory;
    private readonly string _currentLogFile;
    private readonly object _writeLock = new();
    private readonly ConcurrentQueue<string> _recentLogs = new();
    private const int MaxMemoryLogs = 200;

    public FileLoggerService(string? customLogDir = null)
    {
        _logDirectory = customLogDir ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AstriaXFloat",
            "Logs");

        Directory.CreateDirectory(_logDirectory);
        _currentLogFile = Path.Combine(_logDirectory, $"AstriaXFloat_{DateTime.Now:yyyyMMdd}.log");
        CleanupOldLogs();
    }

    public void Log(LogLevel level, string message, Exception? exception = null)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string logEntry = $"[{timestamp}] [{level.ToString().ToUpperInvariant()}] {message}";

        if (exception != null)
        {
            logEntry += Environment.NewLine + exception;
        }

        _recentLogs.Enqueue(logEntry);
        while (_recentLogs.Count > MaxMemoryLogs)
        {
            _recentLogs.TryDequeue(out _);
        }

        Task.Run(() =>
        {
            lock (_writeLock)
            {
                try
                {
                    File.AppendAllText(_currentLogFile, logEntry + Environment.NewLine);
                }
                catch
                {
                    // Fail silently to avoid crashing if disk is full
                }
            }
        });
    }

    public void Debug(string message) => Log(LogLevel.Debug, message);
    public void Info(string message) => Log(LogLevel.Info, message);
    public void Warning(string message, Exception? exception = null) => Log(LogLevel.Warning, message, exception);
    public void Error(string message, Exception? exception = null) => Log(LogLevel.Error, message, exception);

    public IReadOnlyList<string> GetRecentLogs(int maxCount = 100)
    {
        return _recentLogs.Reverse().Take(maxCount).Reverse().ToList();
    }

    private void CleanupOldLogs()
    {
        Task.Run(() =>
        {
            try
            {
                var files = Directory.GetFiles(_logDirectory, "AstriaXFloat_*.log");
                var cutoff = DateTime.Now.AddDays(-7);
                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.LastWriteTime < cutoff)
                    {
                        fileInfo.Delete();
                    }
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        });
    }
}
