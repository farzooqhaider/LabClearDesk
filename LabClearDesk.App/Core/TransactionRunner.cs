using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LabClearDesk.App.Core
{
    /// <summary>
    /// Atomic SqlTransaction execution engine (Member 1).
    /// Guarantees full rollback on any exception so multi-table workflows never leave partial state.
    /// </summary>
    public static class TransactionRunner
    {
        public static T ExecuteInTransaction<T>(
            Func<SqlConnection, SqlTransaction, T> work,
            IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
        {
            if (work == null)
            {
                throw new ArgumentNullException(nameof(work));
            }

            using (SqlConnection conn = DbHelper.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction(isolationLevel))
                {
                    try
                    {
                        T result = work(conn, tx);
                        tx.Commit();
                        return result;
                    }
                    catch
                    {
                        SafeRollback(tx);
                        throw;
                    }
                }
            }
        }

        public static void ExecuteInTransaction(
            Action<SqlConnection, SqlTransaction> work,
            IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
        {
            if (work == null)
            {
                throw new ArgumentNullException(nameof(work));
            }

            ExecuteInTransaction((conn, tx) =>
            {
                work(conn, tx);
                return true;
            }, isolationLevel);
        }

        private static void SafeRollback(SqlTransaction tx)
        {
            try
            {
                if (tx != null && tx.Connection != null)
                {
                    tx.Rollback();
                }
            }
            catch
            {
                // Suppress secondary rollback failure so the original root exception propagates cleanly.
            }
        }
    }
}
