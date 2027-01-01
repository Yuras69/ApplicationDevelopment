using Microsoft.Extensions.Logging;

namespace GradeManager.Core.Services;

/// <summary>Appends log messages to a text file, one file per day.</summary>
public sealed class FileLoggerProvider(string folder) : ILoggerProvider
{
    private readonly object _gate = new();

    public ILogger CreateLogger(string category) => new FileLogger(this, category);

    public void Dispose()
    {
    }

    private void Write(string line)
    {
        try
        {
            lock (_gate)
            {
                Directory.CreateDirectory(folder);
                File.AppendAllText(Path.Combine(folder, $"{DateTime.Now:yyyy-MM-dd}.log"), line);
            }
        }
        catch (IOException)
        {
            // A full disk or locked log file must not stop the teacher from working.
        }
    }

    private sealed class FileLogger(FileLoggerProvider provider, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel level) => level >= LogLevel.Information;

        public void Log<TState>(
            LogLevel level, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(level))
            {
                provider.Write(
                    $"{DateTime.Now:HH:mm:ss} [{level}] {category}: {formatter(state, exception)}" +
                    $"{(exception is null ? "" : Environment.NewLine + exception)}{Environment.NewLine}");
            }
        }
    }
}
