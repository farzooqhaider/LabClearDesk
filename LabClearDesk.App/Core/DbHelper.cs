using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LabClearDesk.App.Core
{
    /// <summary>
    /// Parameterized ADO.NET Data Access Helper (Member 1).
    /// Reads the LabClearDb connection string strictly from App.config.
    /// </summary>
    public static class DbHelper
    {
        private const string ConnectionStringName = "LabClearDb";

        public static string GetConnectionString()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringName];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringName}' is missing or empty in App.config.");
            }
            return settings.ConnectionString;
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        public static SqlParameter CreateParameter(string name, SqlDbType dbType, object value)
        {
            SqlParameter param = new SqlParameter(name, dbType)
            {
                Value = value ?? DBNull.Value
            };
            return param;
        }

        public static SqlParameter CreateParameter(string name, SqlDbType dbType, int size, object value)
        {
            SqlParameter param = new SqlParameter(name, dbType, size)
            {
                Value = value ?? DBNull.Value
            };
            return param;
        }

        public static SqlParameter CreateDecimalParameter(string name, byte precision, byte scale, object value)
        {
            SqlParameter param = new SqlParameter(name, SqlDbType.Decimal)
            {
                Precision = precision,
                Scale = scale,
                Value = value ?? DBNull.Value
            };
            return param;
        }

        public static DataTable ExecuteQuery(
            string sql,
            SqlParameter[] parameters = null,
            SqlConnection externalConn = null,
            SqlTransaction tx = null)
        {
            ValidateSql(sql);
            bool ownsConnection = externalConn == null;
            SqlConnection conn = externalConn ?? CreateConnection();

            try
            {
                if (ownsConnection)
                {
                    conn.Open();
                }

                using (SqlCommand cmd = BuildCommand(sql, parameters, conn, tx))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            finally
            {
                if (ownsConnection)
                {
                    conn.Dispose();
                }
            }
        }

        public static object ExecuteScalar(
            string sql,
            SqlParameter[] parameters = null,
            SqlConnection externalConn = null,
            SqlTransaction tx = null)
        {
            ValidateSql(sql);
            bool ownsConnection = externalConn == null;
            SqlConnection conn = externalConn ?? CreateConnection();

            try
            {
                if (ownsConnection)
                {
                    conn.Open();
                }

                using (SqlCommand cmd = BuildCommand(sql, parameters, conn, tx))
                {
                    return cmd.ExecuteScalar();
                }
            }
            finally
            {
                if (ownsConnection)
                {
                    conn.Dispose();
                }
            }
        }

        public static T ExecuteScalar<T>(
            string sql,
            SqlParameter[] parameters = null,
            SqlConnection externalConn = null,
            SqlTransaction tx = null)
        {
            object result = ExecuteScalar(sql, parameters, externalConn, tx);
            if (result == null || result == DBNull.Value)
            {
                return default(T);
            }

            Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            return (T)Convert.ChangeType(result, targetType);
        }

        public static int ExecuteNonQuery(
            string sql,
            SqlParameter[] parameters = null,
            SqlConnection externalConn = null,
            SqlTransaction tx = null)
        {
            ValidateSql(sql);
            bool ownsConnection = externalConn == null;
            SqlConnection conn = externalConn ?? CreateConnection();

            try
            {
                if (ownsConnection)
                {
                    conn.Open();
                }

                using (SqlCommand cmd = BuildCommand(sql, parameters, conn, tx))
                {
                    return cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                if (ownsConnection)
                {
                    conn.Dispose();
                }
            }
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (SqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT 1", conn))
                    {
                        cmd.ExecuteScalar();
                    }
                }
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = GlobalExceptionHandler.GetFriendlyMessage(ex);
                return false;
            }
        }

        private static SqlCommand BuildCommand(
            string sql,
            SqlParameter[] parameters,
            SqlConnection conn,
            SqlTransaction tx)
        {
            SqlCommand cmd = new SqlCommand(sql, conn, tx)
            {
                CommandType = CommandType.Text,
                CommandTimeout = 30
            };

            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            return cmd;
        }

        private static void ValidateSql(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
            {
                throw new ArgumentException("SQL command text cannot be null or empty.", nameof(sql));
            }
        }
    }
}
