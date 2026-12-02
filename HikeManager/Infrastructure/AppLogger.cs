using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace HikeManager.Infrastructure
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    public static class AppLogger
    {
        public const int RetentionDays = 14;
        private const int MaxMessageLength = 1000;
        private const int MaxExceptionLength = 8000;

        private static readonly object Sync = new();
        private static readonly Regex PhonePattern = new(@"\+?\d[\d\s\-\(\)]{8,}\d", RegexOptions.Compiled);
        private static string? _customDirectory;
        private static bool _cleanupDone;

        public static string LogDirectory => _customDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HikeManager",
            "logs");

        public static string CurrentLogFile => Path.Combine(
            LogDirectory,
            $"hikemanager-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.log");

        public static void SetLogDirectory(string? directory)
        {
            lock (Sync)
            {
                _customDirectory = directory;
                _cleanupDone = false;
            }
        }

        public static void Info(string message) => Write(LogLevel.Info, message, null);

        public static void Warning(string message, Exception? exception = null) => Write(LogLevel.Warning, message, exception);

        public static void Error(string message, Exception? exception = null) => Write(LogLevel.Error, message, exception);

        public static string Sanitize(string? text, int maxLength = MaxMessageLength)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            var builder = new StringBuilder(text.Length);
            foreach (char c in text)
                builder.Append(char.IsControl(c) ? ' ' : c);

            string result = PhonePattern.Replace(builder.ToString(), MaskPhone);

            return result.Length > maxLength
                ? result.Substring(0, maxLength) + "..."
                : result;
        }

        public static string FormatEntry(LogLevel level, string message, Exception? exception, DateTime timestamp)
        {
            var line = new StringBuilder();
            line.Append(timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
            line.Append(" [").Append(level.ToString().ToUpperInvariant()).Append(']');
            line.Append(" [T").Append(Environment.CurrentManagedThreadId).Append("] ");
            line.Append(Sanitize(message));

            if (exception != null)
            {
                string details = level == LogLevel.Error
                    ? exception.ToString()
                    : $"{exception.GetType().Name}: {exception.Message}";

                line.Append(" | ").Append(Sanitize(details, MaxExceptionLength));
            }

            return line.ToString();
        }

        private static void Write(LogLevel level, string message, Exception? exception)
        {
            try
            {
                string entry = FormatEntry(level, message, exception, DateTime.Now);

                lock (Sync)
                {
                    Directory.CreateDirectory(LogDirectory);

                    if (!_cleanupDone)
                    {
                        CleanupOldLogs();
                        _cleanupDone = true;
                    }

                    File.AppendAllText(CurrentLogFile, entry + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("AppLogger write failed: " + ex.Message);
            }
        }

        private static void CleanupOldLogs()
        {
            DateTime threshold = DateTime.Now.AddDays(-RetentionDays);

            foreach (string file in Directory.GetFiles(LogDirectory, "hikemanager-*.log"))
            {
                try
                {
                    if (File.GetLastWriteTime(file) < threshold)
                        File.Delete(file);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("AppLogger cleanup failed: " + ex.Message);
                }
            }
        }

        private static string MaskPhone(Match match)
        {
            string digits = new string(match.Value.Where(char.IsDigit).ToArray());

            if (digits.Length < 10 || digits.Length > 15)
                return match.Value;

            return "***" + digits.Substring(digits.Length - 2);
        }
    }
}
