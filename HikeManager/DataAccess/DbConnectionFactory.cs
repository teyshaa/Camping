using System;
using System.Data.SQLite;
using System.IO;
using HikeManager.Infrastructure;

namespace HikeManager.DataAccess
{
    public static class DbConnectionFactory
    {
        private static readonly string DefaultDbPath = Path.Combine(AppContext.BaseDirectory, "hikemanager.db");
        private static string? _customDbPath;
        private static string? _customConnectionString;

        public static string DatabasePath => _customDbPath ?? DefaultDbPath;
        public static string ConnectionString => _customConnectionString ?? BuildConnectionString(DatabasePath);

        public static void SetCustomDatabasePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Шлях до бази даних не може бути порожнім.", nameof(path));

            string fullPath = Path.GetFullPath(path);
            _customDbPath = fullPath;
            _customConnectionString = BuildConnectionString(fullPath);
        }

        private static string BuildConnectionString(string path)
        {
            var builder = new SQLiteConnectionStringBuilder
            {
                DataSource = path,
                Version = 3,
                DefaultTimeout = 5,
                ForeignKeys = true
            };

            return builder.ConnectionString;
        }

        public static void ResetToDefault()
        {
            _customDbPath = null;
            _customConnectionString = null;
        }

        public static SQLiteConnection CreateOpenConnection()
        {
            var connection = new SQLiteConnection(ConnectionString);

            try
            {
                connection.Open();

                using (var command = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection))
                {
                    command.ExecuteNonQuery();
                }

                return connection;
            }
            catch (Exception ex)
            {
                connection.Dispose();
                AppLogger.Error($"Не вдалося відкрити підключення до бази даних «{Path.GetFileName(DatabasePath)}»", ex);
                throw;
            }
        }
    }
}
