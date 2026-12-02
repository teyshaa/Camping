using System;
using System.Data.SQLite;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using HikeManager.Services;

namespace HikeManager.Infrastructure
{
    public static class ErrorHandler
    {
        public const string UnexpectedErrorMessage = "Сталася непередбачена помилка. Подробиці записано в журнал програми.";

        public static void RegisterGlobalHandlers()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (sender, e) =>
                Handle(e.Exception, "Необроблена помилка інтерфейсу");

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                    AppLogger.Error("Критична помилка застосунку", ex);
                else
                    AppLogger.Error("Критична помилка застосунку невідомого типу");

                if (e.IsTerminating)
                {
                    MessageBox.Show(
                        "Програма зіткнулася з критичною помилкою і буде закрита.\nЖурнал: " + AppLogger.LogDirectory,
                        "Критична помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                AppLogger.Error("Необроблена помилка фонової задачі", e.Exception);
                e.SetObserved();
            };
        }

        public static string GetUserMessage(Exception exception)
        {
            return exception switch
            {
                ValidationException validation => validation.Message,
                SQLiteException sqlite => DescribeDatabaseError(sqlite),
                UnauthorizedAccessException => "Немає доступу до файлу або папки. Оберіть інше місце або перевірте права доступу.",
                PathTooLongException => "Шлях до файлу занадто довгий. Оберіть коротший шлях.",
                IOException => "Не вдалося прочитати або записати файл. Перевірте, чи файл не відкритий в іншій програмі.",
                _ => UnexpectedErrorMessage
            };
        }

        public static void Handle(Exception exception, string context, IWin32Window? owner = null)
        {
            if (exception is ValidationException)
            {
                AppLogger.Warning($"{context}: відхилено некоректні дані", exception);
                ShowMessage(owner, exception.Message, "Перевірте введені дані", MessageBoxIcon.Warning);
                return;
            }

            AppLogger.Error(context, exception);
            ShowMessage(owner, $"{context}.\n\n{GetUserMessage(exception)}", "Помилка", MessageBoxIcon.Error);
        }

        public static bool TryRun(Action action, string context, IWin32Window? owner = null)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                Handle(ex, context, owner);
                return false;
            }
        }

        private static string DescribeDatabaseError(SQLiteException exception)
        {
            var primaryCode = (SQLiteErrorCode)((int)exception.ResultCode & 0xFF);

            return primaryCode switch
            {
                SQLiteErrorCode.Busy or SQLiteErrorCode.Locked =>
                    "База даних зайнята іншим процесом. Спробуйте ще раз за кілька секунд.",
                SQLiteErrorCode.Constraint =>
                    "Операцію відхилено: запис пов'язаний з іншими даними або порушує правила цілісності.",
                SQLiteErrorCode.ReadOnly or SQLiteErrorCode.Perm or SQLiteErrorCode.CantOpen =>
                    "Немає доступу до файлу бази даних. Перевірте права доступу до папки програми.",
                SQLiteErrorCode.Corrupt or SQLiteErrorCode.NotADb =>
                    "Файл бази даних пошкоджено. Зверніться до розробників.",
                SQLiteErrorCode.Full =>
                    "Недостатньо місця на диску для збереження даних.",
                _ =>
                    "Помилка роботи з базою даних. Подробиці записано в журнал програми."
            };
        }

        private static void ShowMessage(IWin32Window? owner, string text, string caption, MessageBoxIcon icon)
        {
            if (owner != null)
                MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, icon);
            else
                MessageBox.Show(text, caption, MessageBoxButtons.OK, icon);
        }
    }
}
