using System.Text.Json;

namespace MVCbase.NET.Services
{
    /// <summary>
    /// Logger service - mirrors PHP's core/Logger.php.
    /// Writes log entries to a file in the same format as the PHP version.
    /// Format: [YYYY-MM-DD HH:MM:SS] LEVEL: message {context}
    /// </summary>
    public class LoggerService
    {
        private readonly string _logFile;
        private readonly object _lock = new();

        public LoggerService(IWebHostEnvironment env)
        {
            var logDir = Path.Combine(env.ContentRootPath, "logs");
            Directory.CreateDirectory(logDir);
            _logFile = Path.Combine(logDir, "error.log");
        }

        /// <summary>
        /// Write a log entry - mirrors Logger::log($level, $message, $context)
        /// </summary>
        public void Log(string level, string message, Dictionary<string, object>? context = null)
        {
            var date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var contextStr = context != null ? JsonSerializer.Serialize(context) : "{}";
            var logEntry = $"[{date}] {level}: {message} {contextStr}\n";

            lock (_lock)
            {
                File.AppendAllText(_logFile, logEntry);
            }
        }

        /// <summary>
        /// Log an error - mirrors Logger::error($message, $context)
        /// </summary>
        public void Error(string message, Dictionary<string, object>? context = null)
        {
            Log("ERROR", message, context);
        }

        /// <summary>
        /// Log an exception - mirrors Logger::logException($exception)
        /// </summary>
        public void LogException(Exception ex)
        {
            Log("EXCEPTION", ex.Message, new Dictionary<string, object>
            {
                ["file"] = ex.Source ?? "",
                ["trace"] = ex.StackTrace ?? ""
            });
        }
    }
}
