using System.Collections.Concurrent;
using System.Threading.Channels;
using AstriaXFloat.Core.Interfaces;

namespace AstriaXFloat.Core.Services;

public sealed class FileLoggerService : ILogService, IDisposable
{
    private readonly string _logDirectory;
    private readonly string _currentLogFile;
    private readonly ConcurrentQueue<string> _recentLogs = new();
    private readonly Channel<string> _logChannel = Channel.CreateUnbounded<string>(new UnboundedChannelOptions
    {
        SingleReader = true
    });
    private readonly CancellationTokenSource _cts = new();
    private const int MaxMemoryLogs = 200;

    public FileLoggerService(string? customLogDir = null)
    {
        _logDirectory = customLogDir ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AstriaXFloat",
            "Logs");

        Directory.CreateDirectory(_logDirectory);
        _currentLogFile = Path.Combine(_logDirectory, $"AstriaXFloat_{DateTime.Now:yyyyMMdd}.log");

        // Start dedicated background file logging worker
        Task.Run(ProcessLogQueueAsync);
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

        _logChannel.Writer.TryWrite(logEntry);
    }

    public void Debug(string message) => Log(LogLevel.Debug, message);
    public void Info(string message) => Log(LogLevel.Info, message);
    public void Warning(string message, Exception? exception = null) => Log(LogLevel.Warning, message, exception);
    public void Error(string message, Exception? exception = null) => Log(LogLevel.Error, message, exception);

    public IReadOnlyList<string> GetRecentLogs(int maxCount = 100)
    {
        return _recentLogs.Reverse().Take(maxCount).Reverse().ToList();
    }

    private async Task ProcessLogQueueAsync()
    {
        try
        {
            var reader = _logChannel.Reader;
            while (await reader.WaitToReadAsync(_cts.Token).ConfigureAwait(false))
            {
                using var stream = new FileStream(_currentLogFile, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                using var writer = new StreamWriter(stream);

                while (reader.TryRead(out string? logEntry))
                {
                    await writer.WriteLineAsync(logEntry).ConfigureAwait(false);
                }

                await writer.FlushAsync(_cts.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch
        {
            // Ignore background logger errors
        }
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

    public void Dispose()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}
