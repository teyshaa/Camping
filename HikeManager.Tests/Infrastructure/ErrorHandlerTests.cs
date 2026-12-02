using System;
using System.Data.SQLite;
using System.IO;
using HikeManager.Infrastructure;
using HikeManager.Services;
using Xunit;

namespace HikeManager.Tests.Infrastructure
{
    public class ErrorHandlerTests
    {
        [Fact]
        public void GetUserMessage_ValidationException_ReturnsOriginalMessage()
        {
            string message = ErrorHandler.GetUserMessage(new ValidationException("Назва є обов'язковою."));

            Assert.Equal("Назва є обов'язковою.", message);
        }

        [Theory]
        [InlineData(SQLiteErrorCode.Busy, "зайнята")]
        [InlineData(SQLiteErrorCode.Locked, "зайнята")]
        [InlineData(SQLiteErrorCode.Constraint, "цілісності")]
        [InlineData(SQLiteErrorCode.ReadOnly, "Немає доступу")]
        [InlineData(SQLiteErrorCode.Corrupt, "пошкоджено")]
        public void GetUserMessage_SqliteErrors_ReturnFriendlyText(SQLiteErrorCode code, string expectedFragment)
        {
            var exception = new SQLiteException(code, "SELECT * FROM SECRET_TABLE");

            string message = ErrorHandler.GetUserMessage(exception);

            Assert.Contains(expectedFragment, message);
            Assert.DoesNotContain("SECRET_TABLE", message);
        }

        [Fact]
        public void GetUserMessage_UnexpectedException_HidesTechnicalDetails()
        {
            var exception = new NullReferenceException("Object reference at HikeManager.Internal.Secret");

            string message = ErrorHandler.GetUserMessage(exception);

            Assert.Equal(ErrorHandler.UnexpectedErrorMessage, message);
        }

        [Fact]
        public void GetUserMessage_FileErrors_ReturnFriendlyText()
        {
            Assert.Contains("Немає доступу", ErrorHandler.GetUserMessage(new UnauthorizedAccessException()));
            Assert.Contains("файл", ErrorHandler.GetUserMessage(new IOException()));
        }
    }
}
