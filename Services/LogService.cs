using System;
using System.IO;

namespace ADBConnect.Services
{
    public class LogService
    {
        private readonly string _logFilePath;
        private readonly object _lockObject = new();

        public LogService()
        {
            var logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            _logFilePath = Path.Combine(logDirectory, $"ADBConnect_{DateTime.Now:yyyy-MM-dd}.log");
        }

        public event EventHandler<LogEventArgs>? LogAdded;

        public void Info(string message)
        {
            Log("INFO", message);
        }

        public void Warn(string message)
        {
            Log("WARN", message);
        }

        public void Error(string message)
        {
            Log("ERROR", message);
        }

        public void Debug(string message)
        {
            Log("DEBUG", message);
        }

        private void Log(string level, string message)
        {
            var timestamp = DateTime.Now;
            var logEntry = $"[{timestamp:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";

            lock (_lockObject)
            {
                try
                {
                    File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
                }
                catch
                {
                    // Ignore file write errors
                }
            }

            LogAdded?.Invoke(this, new LogEventArgs
            {
                Timestamp = timestamp,
                Level = level,
                Message = message
            });
        }

        public string GetLogFilePath() => _logFilePath;

        public string ReadAllLogs()
        {
            try
            {
                if (File.Exists(_logFilePath))
                {
                    return File.ReadAllText(_logFilePath);
                }
            }
            catch
            {
                // Ignore
            }
            return string.Empty;
        }
    }

    public class LogEventArgs : EventArgs
    {
        public DateTime Timestamp { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}

