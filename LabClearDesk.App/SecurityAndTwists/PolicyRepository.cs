using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LabClearDesk.App.Core;
using LabClearDesk.App.Core.Models;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Parameterized ADO.NET repository for Twist D (Database-Driven Policy & Blackout Rules).
    /// Authored by Member 3.
    /// </summary>
    public class PolicyRepository
    {
        public List<PolicyConfigEntry> GetAllPolicies(SqlConnection conn = null, SqlTransaction tx = null)
        {
            const string sql = @"
                SELECT PolicyKey, PolicyCategory, PolicyValue, DataType, StartDate, EndDate,
                       Description, IsActive, LastUpdatedByStaffID, LastUpdatedAt
                FROM dbo.PolicyConfig
                ORDER BY PolicyCategory DESC, PolicyKey ASC;";

            DataTable dt = DbHelper.ExecuteQuery(sql, null, conn, tx);
            return MapRows(dt);
        }

        public List<PolicyConfigEntry> GetThresholdPolicies(SqlConnection conn = null, SqlTransaction tx = null)
        {
            const string sql = @"
                SELECT PolicyKey, PolicyCategory, PolicyValue, DataType, StartDate, EndDate,
                       Description, IsActive, LastUpdatedByStaffID, LastUpdatedAt
                FROM dbo.PolicyConfig
                WHERE PolicyCategory = @Category
                ORDER BY PolicyKey ASC;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@Category", SqlDbType.NVarChar, 25, "THRESHOLD")
            };

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters, conn, tx);
            return MapRows(dt);
        }

        public List<PolicyConfigEntry> GetBlackoutPolicies(
            bool activeOnly = false,
            SqlConnection conn = null,
            SqlTransaction tx = null)
        {
            string sql = activeOnly
                ? @"SELECT PolicyKey, PolicyCategory, PolicyValue, DataType, StartDate, EndDate,
                           Description, IsActive, LastUpdatedByStaffID, LastUpdatedAt
                    FROM dbo.PolicyConfig
                    WHERE PolicyCategory = @Category AND IsActive = 1
                    ORDER BY StartDate ASC;"
                : @"SELECT PolicyKey, PolicyCategory, PolicyValue, DataType, StartDate, EndDate,
                           Description, IsActive, LastUpdatedByStaffID, LastUpdatedAt
                    FROM dbo.PolicyConfig
                    WHERE PolicyCategory = @Category
                    ORDER BY StartDate DESC, PolicyKey ASC;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@Category", SqlDbType.NVarChar, 25, "BLACKOUT_DATE")
            };

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters, conn, tx);
            return MapRows(dt);
        }

        public PolicyConfigEntry GetPolicyByKey(string policyKey, SqlConnection conn = null, SqlTransaction tx = null)
        {
            if (string.IsNullOrWhiteSpace(policyKey))
            {
                throw new ArgumentException("PolicyKey cannot be empty.", nameof(policyKey));
            }

            const string sql = @"
                SELECT PolicyKey, PolicyCategory, PolicyValue, DataType, StartDate, EndDate,
                       Description, IsActive, LastUpdatedByStaffID, LastUpdatedAt
                FROM dbo.PolicyConfig
                WHERE PolicyKey = @PolicyKey AND IsActive = 1;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@PolicyKey", SqlDbType.NVarChar, 60, policyKey.Trim())
            };

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters, conn, tx);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            return MapRow(dt.Rows[0]);
        }

        public PolicyConfigEntry FindActiveBlackoutForDate(
            DateTime targetDate,
            SqlConnection conn = null,
            SqlTransaction tx = null)
        {
            const string sql = @"
                SELECT TOP 1 PolicyKey, PolicyCategory, PolicyValue, DataType, StartDate, EndDate,
                             Description, IsActive, LastUpdatedByStaffID, LastUpdatedAt
                FROM dbo.PolicyConfig
                WHERE PolicyCategory = @Category
                  AND IsActive = 1
                  AND @TargetDate >= StartDate
                  AND @TargetDate <= EndDate
                ORDER BY StartDate ASC;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@Category", SqlDbType.NVarChar, 25, "BLACKOUT_DATE"),
                DbHelper.CreateParameter("@TargetDate", SqlDbType.Date, targetDate.Date)
            };

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters, conn, tx);
            return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
        }

        public void UpdateThresholdPolicy(string policyKey, string newValue, string description, int updatedByStaffId)
        {
            UserSession.EnsureAdmin("update system threshold policies");

            if (string.IsNullOrWhiteSpace(policyKey))
            {
                throw new ArgumentException("Policy key is required.", nameof(policyKey));
            }

            if (string.IsNullOrWhiteSpace(newValue))
            {
                throw new ArgumentException("Policy value cannot be empty.", nameof(newValue));
            }

            TransactionRunner.ExecuteInTransaction((conn, tx) =>
            {
                const string sql = @"
                    UPDATE dbo.PolicyConfig
                    SET PolicyValue = @PolicyValue,
                        Description = @Description,
                        LastUpdatedByStaffID = @StaffID,
                        LastUpdatedAt = SYSDATETIME()
                    WHERE PolicyKey = @PolicyKey
                      AND PolicyCategory = @Category;";

                SqlParameter[] parameters =
                {
                    DbHelper.CreateParameter("@PolicyValue", SqlDbType.NVarChar, 100, newValue.Trim()),
                    DbHelper.CreateParameter("@Description", SqlDbType.NVarChar, 300, (description ?? string.Empty).Trim()),
                    DbHelper.CreateParameter("@StaffID", SqlDbType.Int, updatedByStaffId),
                    DbHelper.CreateParameter("@PolicyKey", SqlDbType.NVarChar, 60, policyKey.Trim()),
                    DbHelper.CreateParameter("@Category", SqlDbType.NVarChar, 25, "THRESHOLD")
                };

                int rowsAffected = DbHelper.ExecuteNonQuery(sql, parameters, conn, tx);
                if (rowsAffected != 1)
                {
                    throw new InvalidOperationException($"Threshold policy '{policyKey}' was not found or could not be updated.");
                }
            });
        }

        public void AddBlackoutWindow(
            string policyKey,
            string titleValue,
            DateTime startDate,
            DateTime endDate,
            string description,
            int updatedByStaffId)
        {
            UserSession.EnsureAdmin("add a blackout date window");

            if (string.IsNullOrWhiteSpace(policyKey))
            {
                throw new ArgumentException("Blackout key is required.", nameof(policyKey));
            }

            if (string.IsNullOrWhiteSpace(titleValue))
            {
                throw new ArgumentException("Blackout reason/title is required.", nameof(titleValue));
            }

            if (endDate.Date < startDate.Date)
            {
                throw new ArgumentException("Blackout end date cannot be earlier than start date.");
            }

            string normalizedKey = policyKey.Trim().ToUpperInvariant().Replace(" ", "_");
            if (!normalizedKey.StartsWith("BLACKOUT_", StringComparison.OrdinalIgnoreCase))
            {
                normalizedKey = "BLACKOUT_" + normalizedKey;
            }

            TransactionRunner.ExecuteInTransaction((conn, tx) =>
            {
                const string checkSql = @"SELECT COUNT(1) FROM dbo.PolicyConfig WHERE PolicyKey = @PolicyKey;";
                int existing = DbHelper.ExecuteScalar<int>(
                    checkSql,
                    new[] { DbHelper.CreateParameter("@PolicyKey", SqlDbType.NVarChar, 60, normalizedKey) },
                    conn,
                    tx);

                if (existing > 0)
                {
                    throw new InvalidOperationException($"A blackout rule with key '{normalizedKey}' already exists.");
                }

                const string insertSql = @"
                    INSERT INTO dbo.PolicyConfig
                        (PolicyKey, PolicyCategory, PolicyValue, DataType, StartDate, EndDate, Description, IsActive, LastUpdatedByStaffID, LastUpdatedAt)
                    VALUES
                        (@PolicyKey, @Category, @PolicyValue, @DataType, @StartDate, @EndDate, @Description, 1, @StaffID, SYSDATETIME());";

                SqlParameter[] parameters =
                {
                    DbHelper.CreateParameter("@PolicyKey", SqlDbType.NVarChar, 60, normalizedKey),
                    DbHelper.CreateParameter("@Category", SqlDbType.NVarChar, 25, "BLACKOUT_DATE"),
                    DbHelper.CreateParameter("@PolicyValue", SqlDbType.NVarChar, 100, titleValue.Trim()),
                    DbHelper.CreateParameter("@DataType", SqlDbType.NVarChar, 20, "DATE_RANGE"),
                    DbHelper.CreateParameter("@StartDate", SqlDbType.Date, startDate.Date),
                    DbHelper.CreateParameter("@EndDate", SqlDbType.Date, endDate.Date),
                    DbHelper.CreateParameter("@Description", SqlDbType.NVarChar, 300, (description ?? titleValue).Trim()),
                    DbHelper.CreateParameter("@StaffID", SqlDbType.Int, updatedByStaffId)
                };

                DbHelper.ExecuteNonQuery(insertSql, parameters, conn, tx);
            });
        }

        public void SetBlackoutActiveStatus(string policyKey, bool isActive, int updatedByStaffId)
        {
            UserSession.EnsureAdmin("toggle blackout window status");

            TransactionRunner.ExecuteInTransaction((conn, tx) =>
            {
                const string sql = @"
                    UPDATE dbo.PolicyConfig
                    SET IsActive = @IsActive,
                        LastUpdatedByStaffID = @StaffID,
                        LastUpdatedAt = SYSDATETIME()
                    WHERE PolicyKey = @PolicyKey
                      AND PolicyCategory = @Category;";

                SqlParameter[] parameters =
                {
                    DbHelper.CreateParameter("@IsActive", SqlDbType.Bit, isActive),
                    DbHelper.CreateParameter("@StaffID", SqlDbType.Int, updatedByStaffId),
                    DbHelper.CreateParameter("@PolicyKey", SqlDbType.NVarChar, 60, policyKey.Trim()),
                    DbHelper.CreateParameter("@Category", SqlDbType.NVarChar, 25, "BLACKOUT_DATE")
                };

                int affected = DbHelper.ExecuteNonQuery(sql, parameters, conn, tx);
                if (affected != 1)
                {
                    throw new InvalidOperationException($"Blackout window '{policyKey}' was not found.");
                }
            });
        }

        public void DeleteBlackoutWindow(string policyKey)
        {
            UserSession.EnsureAdmin("delete a blackout date window");

            TransactionRunner.ExecuteInTransaction((conn, tx) =>
            {
                const string sql = @"
                    DELETE FROM dbo.PolicyConfig
                    WHERE PolicyKey = @PolicyKey
                      AND PolicyCategory = @Category;";

                SqlParameter[] parameters =
                {
                    DbHelper.CreateParameter("@PolicyKey", SqlDbType.NVarChar, 60, policyKey.Trim()),
                    DbHelper.CreateParameter("@Category", SqlDbType.NVarChar, 25, "BLACKOUT_DATE")
                };

                int affected = DbHelper.ExecuteNonQuery(sql, parameters, conn, tx);
                if (affected != 1)
                {
                    throw new InvalidOperationException($"Blackout rule '{policyKey}' could not be deleted (only BLACKOUT_DATE rules may be removed).");
                }
            });
        }

        private static List<PolicyConfigEntry> MapRows(DataTable dt)
        {
            List<PolicyConfigEntry> items = new List<PolicyConfigEntry>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                items.Add(MapRow(row));
            }

            return items;
        }

        private static PolicyConfigEntry MapRow(DataRow row)
        {
            return new PolicyConfigEntry
            {
                PolicyKey = Convert.ToString(row["PolicyKey"]),
                PolicyCategory = Convert.ToString(row["PolicyCategory"]),
                PolicyValue = Convert.ToString(row["PolicyValue"]),
                DataType = Convert.ToString(row["DataType"]),
                StartDate = row["StartDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["StartDate"]),
                EndDate = row["EndDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["EndDate"]),
                Description = Convert.ToString(row["Description"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                LastUpdatedByStaffID = row["LastUpdatedByStaffID"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["LastUpdatedByStaffID"]),
                LastUpdatedAt = Convert.ToDateTime(row["LastUpdatedAt"])
            };
        }
    }
}
