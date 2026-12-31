using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LabClearDesk.App.Core
{
    /// <summary>
    /// Crash-free exception handler & SQL error translator (Member 1, absorbed Member 4 QA scope).
    /// </summary>
    public static class GlobalExceptionHandler
    {
        private static bool _isRegistered;

        public static void Register()
        {
            if (_isRegistered)
            {
                return;
            }

            Application.ThreadException += OnUiThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
            _isRegistered = true;
        }

        public static void HandleException(Exception ex, string contextTitle = "Operation Failed")
        {
            if (ex == null)
            {
                return;
            }

            LogToFile(ex, contextTitle);

            bool isBusinessRule = ex is InvalidOperationException || ex is ArgumentException;
            string message = GetFriendlyMessage(ex);
            MessageBoxIcon icon = isBusinessRule ? MessageBoxIcon.Warning : MessageBoxIcon.Error;

            MessageBox.Show(message, contextTitle, MessageBoxButtons.OK, icon);
        }

        public static string GetFriendlyMessage(Exception ex)
        {
            if (ex == null)
            {
                return "An unknown error occurred.";
            }

            if (ex is SqlException sqlEx)
            {
                return TranslateSqlException(sqlEx);
            }

            if (ex is InvalidOperationException || ex is ArgumentException)
            {
                return ex.Message;
            }

            return $"An unexpected error occurred: {ex.Message}";
        }

        private static string TranslateSqlException(SqlException sqlEx)
        {
            switch (sqlEx.Number)
            {
                case 2627:
                case 2601:
                    return "Duplicate record detected. A unique identifier (such as Serial Tag, Roll No, Receipt No, or Certificate Code) already exists.";
                case 547:
                    return "Database integrity rule blocked this operation (invalid foreign key reference or constraint check failed).";
                case 515:
                    return "A required database field was left empty. Please complete all mandatory inputs.";
                case 1205:
                    return "A concurrent database update caused a temporary deadlock. Please retry the operation.";
                case -1:
                case 2:
                case 53:
                    return "Cannot reach the SQL Server instance configured in App.config. Ensure SQL Server is running.";
                case 4060:
                    return "Database 'LabClearDeskDB' was not found. Execute Database/schema_and_seed.sql in SSMS first.";
                case 18456:
                    return "SQL Server authentication failed. Verify the credentials or Trusted_Connection setting in App.config.";
                default:
                    return $"Database error (SQL #{sqlEx.Number}): {sqlEx.Message}";
            }
        }

        private static void OnUiThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception, "Unexpected UI Error — LabClear Desk");
        }

        private static void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                HandleException(ex, "Critical Application Error — LabClear Desk");
            }
        }

        private static void LogToFile(Exception ex, string contextTitle)
        {
            try
            {
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_log.txt");
                string entry =
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {contextTitle}{Environment.NewLine}" +
                    $"{ex.GetType().FullName}: {ex.Message}{Environment.NewLine}" +
                    $"{ex.StackTrace}{Environment.NewLine}" +
                    "--------------------------------------------------------------------------------" +
                    Environment.NewLine;
                File.AppendAllText(logPath, entry);
            }
            catch
            {
                // Never crash inside a logger.
            }
        }
    }
}
