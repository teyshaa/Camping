using System;
using System.IO;
using HikeManager.Infrastructure;
using Xunit;

namespace HikeManager.Tests.Infrastructure
{
    [Collection("DatabaseCollection")]
    public class AppLoggerTests : IDisposable
    {
        private readonly string _logDirectory;

        public AppLoggerTests()
        {
            _logDirectory = Path.Combine(Path.GetTempPath(), $"hikemanager_logger_{Guid.NewGuid():N}");
            AppLogger.SetLogDirectory(_logDirectory);
        }

        public void Dispose()
        {
            AppLogger.SetLogDirectory(Path.Combine(Path.GetTempPath(), "hikemanager_test_logs"));

            try
            {
                if (Directory.Exists(_logDirectory))
                    Directory.Delete(_logDirectory, true);
            }
            catch (IOException)
            {
            }
        }

        [Fact]
        public void Info_WritesEntryWithLevelToDailyFile()
        {
            AppLogger.Info("Тестовий запис журналу");

            Assert.True(File.Exists(AppLogger.CurrentLogFile));
            string content = File.ReadAllText(AppLogger.CurrentLogFile);
            Assert.Contains("[INFO]", content);
            Assert.Contains("Тестовий запис журналу", content);
        }

        [Fact]
        public void Error_WritesExceptionTypeAndMessage()
        {
            AppLogger.Error("Збій операції", new InvalidOperationException("деталі збою"));

            string content = File.ReadAllText(AppLogger.CurrentLogFile);
            Assert.Contains("[ERROR]", content);
            Assert.Contains("InvalidOperationException", content);
            Assert.Contains("деталі збою", content);
        }

        [Theory]
        [InlineData("Телефон +380501234567", "***67")]
        [InlineData("Телефон +38 (067) 123-45-67", "***67")]
        public void Sanitize_MasksPhoneNumbers(string input, string expectedMask)
        {
            string result = AppLogger.Sanitize(input);

            Assert.Contains(expectedMask, result);
            Assert.DoesNotContain("1234567", result.Replace(" ", "").Replace("-", ""));
        }

        [Fact]
        public void Sanitize_KeepsDatesAndShortNumbers()
        {
            string result = AppLogger.Sanitize("Похід Id=15 на 2026-12-02");

            Assert.Equal("Похід Id=15 на 2026-12-02", result);
        }

        [Fact]
        public void Sanitize_ReplacesLineBreaksToPreventLogInjection()
        {
            string result = AppLogger.Sanitize("Назва\r\n2026-01-01 [ERROR] підроблений запис");

            Assert.DoesNotContain("\n", result);
            Assert.DoesNotContain("\r", result);
        }

        [Fact]
        public void Sanitize_TruncatesVeryLongMessages()
        {
            string result = AppLogger.Sanitize(new string('x', 5000), 100);

            Assert.Equal(103, result.Length);
            Assert.EndsWith("...", result);
        }

        [Fact]
        public void FormatEntry_ContainsTimestampAndLevel()
        {
            var timestamp = new DateTime(2026, 12, 4, 10, 15, 30, 250);

            string entry = AppLogger.FormatEntry(LogLevel.Warning, "Перевірка", null, timestamp);

            Assert.StartsWith("2026-12-04 10:15:30.250 [WARNING]", entry);
            Assert.EndsWith("Перевірка", entry);
        }

        [Fact]
        public void Warning_ForValidationException_DoesNotWriteStackTrace()
        {
            Exception captured;
            try
            {
                throw new HikeManager.Services.ValidationException("Некоректні дані");
            }
            catch (Exception ex)
            {
                captured = ex;
            }

            string entry = AppLogger.FormatEntry(LogLevel.Warning, "Валідація", captured, DateTime.Now);

            Assert.Contains("ValidationException: Некоректні дані", entry);
            Assert.DoesNotContain(" at ", entry);
        }
    }
}
