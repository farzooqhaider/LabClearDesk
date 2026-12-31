using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using LabClearDesk.App.Core;
using LabClearDesk.App.Core.Models;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Parameterized ADO.NET repository for LabStaff authentication and account status checks.
    /// Authored by Member 3 (Role-Based Security).
    /// </summary>
    public class AuthRepository
    {
        public static string ComputeSha256Hex(string plainText)
        {
            if (plainText == null)
            {
                return string.Empty;
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                StringBuilder hexBuilder = new StringBuilder(hashBytes.Length * 2);
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    hexBuilder.Append(hashBytes[i].ToString("x2"));
                }

                return hexBuilder.ToString();
            }
        }

        public LabStaff Authenticate(string username, string plainPassword, out string failureReason)
        {
            failureReason = string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(plainPassword))
            {
                failureReason = "Please enter both your username and password.";
                return null;
            }

            const string sql = @"
                SELECT StaffID, Username, PasswordHash, FullName, Role, Email, IsActive, CreatedAt
                FROM dbo.LabStaff
                WHERE Username = @Username;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@Username", SqlDbType.NVarChar, 50, username.Trim())
            };

            DataTable result = DbHelper.ExecuteQuery(sql, parameters);
            if (result.Rows.Count == 0)
            {
                failureReason = "Invalid username or password.";
                return null;
            }

            LabStaff staff = MapStaffRow(result.Rows[0]);
            if (!staff.IsActive)
            {
                failureReason = "This staff account is currently deactivated. Contact a lab Administrator.";
                return null;
            }

            string computedHash = ComputeSha256Hex(plainPassword);
            string storedHash = (staff.PasswordHash ?? string.Empty).Trim();

            if (!string.Equals(computedHash, storedHash, StringComparison.OrdinalIgnoreCase))
            {
                failureReason = "Invalid username or password.";
                return null;
            }

            return staff;
        }

        public LabStaff GetStaffById(int staffId)
        {
            const string sql = @"
                SELECT StaffID, Username, PasswordHash, FullName, Role, Email, IsActive, CreatedAt
                FROM dbo.LabStaff
                WHERE StaffID = @StaffID;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@StaffID", SqlDbType.Int, staffId)
            };

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters);
            return dt.Rows.Count > 0 ? MapStaffRow(dt.Rows[0]) : null;
        }

        public List<LabStaff> GetAllStaff()
        {
            const string sql = @"
                SELECT StaffID, Username, PasswordHash, FullName, Role, Email, IsActive, CreatedAt
                FROM dbo.LabStaff
                ORDER BY Role, FullName;";

            DataTable dt = DbHelper.ExecuteQuery(sql);
            List<LabStaff> list = new List<LabStaff>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapStaffRow(row));
            }

            return list;
        }

        public void SetStaffActiveStatus(int staffId, bool isActive)
        {
            UserSession.EnsureAdmin("activate or deactivate lab staff accounts");

            if (staffId == UserSession.StaffID && !isActive)
            {
                throw new InvalidOperationException("You cannot deactivate your own active administrator account.");
            }

            TransactionRunner.ExecuteInTransaction((conn, tx) =>
            {
                const string sql = @"
                    UPDATE dbo.LabStaff
                    SET IsActive = @IsActive
                    WHERE StaffID = @StaffID;";

                SqlParameter[] parameters =
                {
                    DbHelper.CreateParameter("@IsActive", SqlDbType.Bit, isActive),
                    DbHelper.CreateParameter("@StaffID", SqlDbType.Int, staffId)
                };

                int affected = DbHelper.ExecuteNonQuery(sql, parameters, conn, tx);
                if (affected != 1)
                {
                    throw new InvalidOperationException("Target staff account could not be found.");
                }
            });
        }

        private static LabStaff MapStaffRow(DataRow row)
        {
            return new LabStaff
            {
                StaffID = Convert.ToInt32(row["StaffID"]),
                Username = Convert.ToString(row["Username"]),
                PasswordHash = Convert.ToString(row["PasswordHash"]).Trim(),
                FullName = Convert.ToString(row["FullName"]),
                Role = Convert.ToString(row["Role"]),
                Email = Convert.ToString(row["Email"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }
    }
}
