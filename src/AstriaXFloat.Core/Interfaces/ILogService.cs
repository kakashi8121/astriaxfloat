namespace AstriaXFloat.Core.Interfaces;

public enum LogLevel
{
    Debug,
    Info,
    Warning,
    Error
}

public interface ILogService
{
    void Log(LogLevel level, string message, Exception? exception = null);
    void Debug(string message);
    void Info(string message);
    void Warning(string message, Exception? exception = null);
    void Error(string message, Exception? exception = null);
    IReadOnlyList<string> GetRecentLogs(int maxCount = 100);
}
