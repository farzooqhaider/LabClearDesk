using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LabClearDesk.App.Core;
using LabClearDesk.App.Core.Models;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Parameterized ADO.NET repository implementing Twist C (Split & Partial Settlement Ledger)
    /// and financial reporting queries. Never relies on a boolean IsPaid flag; all balances are
    /// derived strictly from PenaltyLedger debits minus PenaltyPayments credits.
    /// Authored by Member 3.
    /// </summary>
    public class SettlementRepository
    {
        public Student FindStudentByRollNo(string rollNo, SqlConnection conn = null, SqlTransaction tx = null)
        {
            if (string.IsNullOrWhiteSpace(rollNo))
            {
                return null;
            }

            const string sql = @"
                SELECT StudentID, RollNo, FullName, Department, Semester, Email, Phone, IsActive, CreatedAt
                FROM dbo.Students
                WHERE RollNo = @RollNo;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@RollNo", SqlDbType.NVarChar, 20, rollNo.Trim())
            };

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters, conn, tx);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            return MapStudent(dt.Rows[0]);
        }

        public Student FindStudentById(int studentId, SqlConnection conn = null, SqlTransaction tx = null)
        {
            const string sql = @"
                SELECT StudentID, RollNo, FullName, Department, Semester, Email, Phone, IsActive, CreatedAt
                FROM dbo.Students
                WHERE StudentID = @StudentID;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@StudentID", SqlDbType.Int, studentId)
            };

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters, conn, tx);
            return dt.Rows.Count > 0 ? MapStudent(dt.Rows[0]) : null;
        }

        /// <summary>
        /// Lightweight ledger balance calculation used by IssuanceRepository and ClearanceRepository
        /// inside or outside atomic transactions.
        /// </summary>
        public (decimal TotalAssessed, decimal TotalSettled, decimal NetBalanceDue, decimal CreditBalance)
            GetStudentBalanceTotals(int studentId, SqlConnection conn = null, SqlTransaction tx = null)
        {
            const string sql = @"
                SELECT
                    ISNULL((SELECT SUM(AssessedAmount) FROM dbo.PenaltyLedger WHERE StudentID = @StudentID), 0.00) AS TotalAssessed,
                    ISNULL((SELECT SUM(PaymentAmount)  FROM dbo.PenaltyPayments WHERE StudentID = @StudentID), 0.00) AS TotalSettled;";

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@StudentID", SqlDbType.Int, studentId)
            };

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters, conn, tx);
            if (dt.Rows.Count == 0)
            {
                return (0m, 0m, 0m, 0m);
            }

            decimal assessed = Convert.ToDecimal(dt.Rows[0]["TotalAssessed"]);
            decimal settled = Convert.ToDecimal(dt.Rows[0]["TotalSettled"]);
            decimal netDue = assessed > settled ? assessed - settled : 0m;
            decimal credit = settled > assessed ? settled - assessed : 0m;

            return (assessed, settled, netDue, credit);
        }

        public StudentLedgerSummary GetStudentLedgerSummary(string rollNo)
        {
            Student student = FindStudentByRollNo(rollNo);
            if (student == null)
            {
                return null;
            }

            return GetStudentLedgerSummaryById(student.StudentID);
        }

        public StudentLedgerSummary GetStudentLedgerSummaryById(
            int studentId,
            SqlConnection conn = null,
            SqlTransaction tx = null)
        {
            Student student = FindStudentById(studentId, conn, tx);
            if (student == null)
            {
                return null;
            }

            const string penaltiesSql = @"
                SELECT pl.PenaltyID, pl.IssuanceID, pl.StudentID, pl.PenaltyType, pl.AssessedAmount,
                       pl.CreatedByStaffID, pl.CreatedAt, pl.Description,
                       eu.SerialTag, ls.FullName AS CreatedByName
                FROM dbo.PenaltyLedger pl
                INNER JOIN dbo.IssuanceRecords ir ON ir.IssuanceID = pl.IssuanceID
                INNER JOIN dbo.EquipmentUnits eu ON eu.UnitID = ir.UnitID
                INNER JOIN dbo.LabStaff ls ON ls.StaffID = pl.CreatedByStaffID
                WHERE pl.StudentID = @StudentID
                ORDER BY pl.CreatedAt DESC, pl.PenaltyID DESC;";

            const string paymentsSql = @"
                SELECT pp.PaymentID, pp.StudentID, pp.PenaltyID, pp.ReceivedByStaffID, pp.ReceiptNo,
                       pp.PaymentAmount, pp.PaymentMode, pp.PaymentDate, pp.Remarks,
                       ls.FullName AS ReceivedByName
                FROM dbo.PenaltyPayments pp
                INNER JOIN dbo.LabStaff ls ON ls.StaffID = pp.ReceivedByStaffID
                WHERE pp.StudentID = @StudentID
                ORDER BY pp.PaymentDate DESC, pp.PaymentID DESC;";

            DataTable penTable = DbHelper.ExecuteQuery(
                penaltiesSql,
                new[] { DbHelper.CreateParameter("@StudentID", SqlDbType.Int, studentId) },
                conn,
                tx);

            DataTable payTable = DbHelper.ExecuteQuery(
                paymentsSql,
                new[] { DbHelper.CreateParameter("@StudentID", SqlDbType.Int, studentId) },
                conn,
                tx);

            StudentLedgerSummary summary = new StudentLedgerSummary
            {
                Student = student
            };

            foreach (DataRow row in penTable.Rows)
            {
                PenaltyLedgerEntry item = new PenaltyLedgerEntry
                {
                    PenaltyID = Convert.ToInt32(row["PenaltyID"]),
                    IssuanceID = Convert.ToInt32(row["IssuanceID"]),
                    StudentID = Convert.ToInt32(row["StudentID"]),
                    PenaltyType = Convert.ToString(row["PenaltyType"]),
                    AssessedAmount = Convert.ToDecimal(row["AssessedAmount"]),
                    CreatedByStaffID = Convert.ToInt32(row["CreatedByStaffID"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                    Description = Convert.ToString(row["Description"]),
                    SerialTag = Convert.ToString(row["SerialTag"]),
                    CreatedByName = Convert.ToString(row["CreatedByName"])
                };
                summary.Penalties.Add(item);
                summary.TotalAssessedFines += item.AssessedAmount;
            }

            foreach (DataRow row in payTable.Rows)
            {
                PenaltyPaymentEntry payment = new PenaltyPaymentEntry
                {
                    PaymentID = Convert.ToInt32(row["PaymentID"]),
                    StudentID = Convert.ToInt32(row["StudentID"]),
                    PenaltyID = row["PenaltyID"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["PenaltyID"]),
                    ReceivedByStaffID = Convert.ToInt32(row["ReceivedByStaffID"]),
                    ReceiptNo = Convert.ToString(row["ReceiptNo"]),
                    PaymentAmount = Convert.ToDecimal(row["PaymentAmount"]),
                    PaymentMode = Convert.ToString(row["PaymentMode"]),
                    PaymentDate = Convert.ToDateTime(row["PaymentDate"]),
                    Remarks = row["Remarks"] == DBNull.Value ? string.Empty : Convert.ToString(row["Remarks"]),
                    ReceivedByName = Convert.ToString(row["ReceivedByName"])
                };
                summary.Payments.Add(payment);
                summary.TotalSettled += payment.PaymentAmount;

                if (string.Equals(payment.PaymentMode, "WaiverCredit", StringComparison.OrdinalIgnoreCase))
                {
                    summary.TotalWaiversGranted += payment.PaymentAmount;
                }
            }

            return summary;
        }

        /// <summary>
        /// Atomically records a split/partial payment (Cash / BankChallan) or role-gated WaiverCredit
        /// bounded by PolicyService.GetMaxWaiverPercent(), generating a unique receipt number.
        /// </summary>
        public PenaltyPaymentEntry RecordSettlementAtomically(
            int studentId,
            int? penaltyId,
            decimal paymentAmount,
            string paymentMode,
            string remarks,
            int receivedByStaffId)
        {
            UserSession.EnsureAuthenticated();

            if (studentId <= 0)
            {
                throw new ArgumentException("A valid student must be selected.", nameof(studentId));
            }

            if (paymentAmount <= 0m)
            {
                throw new ArgumentException("Settlement amount must be greater than 0 PKR.", nameof(paymentAmount));
            }

            if (string.IsNullOrWhiteSpace(paymentMode))
            {
                throw new ArgumentException("Payment mode is required.", nameof(paymentMode));
            }

            string normalizedMode = paymentMode.Trim();
            bool isWaiver = string.Equals(normalizedMode, "WaiverCredit", StringComparison.OrdinalIgnoreCase);
            bool isValidMode =
                string.Equals(normalizedMode, "Cash", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(normalizedMode, "BankChallan", StringComparison.OrdinalIgnoreCase) ||
                isWaiver;

            if (!isValidMode)
            {
                throw new ArgumentException("Payment mode must be Cash, BankChallan, or WaiverCredit.", nameof(paymentMode));
            }

            if (isWaiver)
            {
                UserSession.EnsureSupervisorOrAdmin("grant a partial fine waiver (WaiverCredit)");
                if (string.IsNullOrWhiteSpace(remarks))
                {
                    throw new ArgumentException("Written justification remarks are mandatory for WaiverCredit entries.");
                }
            }

            return TransactionRunner.ExecuteInTransaction((conn, tx) =>
            {
                // 1. Validate student exists
                Student student = FindStudentById(studentId, conn, tx);
                if (student == null)
                {
                    throw new InvalidOperationException("Target student record could not be found.");
                }

                // 2. If targeting a specific PenaltyID, verify it belongs to this student
                if (penaltyId.HasValue)
                {
                    const string checkPenaltySql = @"
                        SELECT COUNT(1)
                        FROM dbo.PenaltyLedger
                        WHERE PenaltyID = @PenaltyID AND StudentID = @StudentID;";

                    int ownsPenalty = DbHelper.ExecuteScalar<int>(
                        checkPenaltySql,
                        new[]
                        {
                            DbHelper.CreateParameter("@PenaltyID", SqlDbType.Int, penaltyId.Value),
                            DbHelper.CreateParameter("@StudentID", SqlDbType.Int, studentId)
                        },
                        conn,
                        tx);

                    if (ownsPenalty != 1)
                    {
                        throw new InvalidOperationException("The selected penalty entry does not belong to this student.");
                    }
                }

                // 3. Read current ledger totals inside the transaction
                var totals = GetStudentBalanceTotals(studentId, conn, tx);

                if (isWaiver)
                {
                    if (totals.TotalAssessed <= 0m || totals.NetBalanceDue <= 0m)
                    {
                        throw new InvalidOperationException("Cannot grant a waiver because this student has no unpaid fine balance.");
                    }

                    if (paymentAmount > totals.NetBalanceDue)
                    {
                        throw new InvalidOperationException(
                            $"Waiver amount ({paymentAmount:N2} PKR) cannot exceed the student's current unpaid balance ({totals.NetBalanceDue:N2} PKR).");
                    }

                    decimal maxWaiverPercent = PolicyService.GetMaxWaiverPercent(conn, tx);
                    decimal maxAllowedTotalWaiver = Math.Round(totals.TotalAssessed * (maxWaiverPercent / 100m), 2, MidpointRounding.AwayFromZero);

                    const string existingWaiversSql = @"
                        SELECT ISNULL(SUM(PaymentAmount), 0.00)
                        FROM dbo.PenaltyPayments
                        WHERE StudentID = @StudentID AND PaymentMode = N'WaiverCredit';";

                    decimal alreadyWaived = DbHelper.ExecuteScalar<decimal>(
                        existingWaiversSql,
                        new[] { DbHelper.CreateParameter("@StudentID", SqlDbType.Int, studentId) },
                        conn,
                        tx);

                    decimal remainingWaiverAllowance = maxAllowedTotalWaiver - alreadyWaived;
                    if (paymentAmount > remainingWaiverAllowance)
                    {
                        throw new InvalidOperationException(
                            $"Waiver exceeds PolicyConfig limit ({maxWaiverPercent:N2}% of {totals.TotalAssessed:N2} PKR = {maxAllowedTotalWaiver:N2} PKR). " +
                            $"Already waived: {alreadyWaived:N2} PKR. Maximum additional waiver allowed: {Math.Max(0m, remainingWaiverAllowance):N2} PKR.");
                    }
                }

                // 4. Generate unique receipt number inside the transaction (RCP-YYYYMMDD-XXXX)
                string receiptNo = GenerateNextReceiptNumber(conn, tx);

                // 5. Insert immutable child settlement row into PenaltyPayments
                const string insertSql = @"
                    INSERT INTO dbo.PenaltyPayments
                        (StudentID, PenaltyID, ReceivedByStaffID, ReceiptNo, PaymentAmount, PaymentMode, PaymentDate, Remarks)
                    VALUES
                        (@StudentID, @PenaltyID, @StaffID, @ReceiptNo, @PaymentAmount, @PaymentMode, SYSDATETIME(), @Remarks);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                SqlParameter[] insertParams =
                {
                    DbHelper.CreateParameter("@StudentID", SqlDbType.Int, studentId),
                    DbHelper.CreateParameter("@PenaltyID", SqlDbType.Int, penaltyId.HasValue ? (object)penaltyId.Value : DBNull.Value),
                    DbHelper.CreateParameter("@StaffID", SqlDbType.Int, receivedByStaffId),
                    DbHelper.CreateParameter("@ReceiptNo", SqlDbType.NVarChar, 35, receiptNo),
                    DbHelper.CreateDecimalParameter("@PaymentAmount", 10, 2, Math.Round(paymentAmount, 2)),
                    DbHelper.CreateParameter("@PaymentMode", SqlDbType.NVarChar, 20, normalizedMode),
                    DbHelper.CreateParameter("@Remarks", SqlDbType.NVarChar, 300, string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks.Trim())
                };

                int newPaymentId = DbHelper.ExecuteScalar<int>(insertSql, insertParams, conn, tx);

                return new PenaltyPaymentEntry
                {
                    PaymentID = newPaymentId,
                    StudentID = studentId,
                    PenaltyID = penaltyId,
                    ReceivedByStaffID = receivedByStaffId,
                    ReceiptNo = receiptNo,
                    PaymentAmount = Math.Round(paymentAmount, 2),
                    PaymentMode = normalizedMode,
                    PaymentDate = DateTime.Now,
                    Remarks = (remarks ?? string.Empty).Trim(),
                    ReceivedByName = UserSession.FullName
                };
            }, IsolationLevel.Serializable);
        }

        /// <summary>
        /// Aggregate pending fines across all students (used for FormMain KPI card).
        /// </summary>
        public decimal GetTotalPendingFinesAllStudents()
        {
            const string sql = @"
                SELECT ISNULL(SUM(
                    CASE WHEN ISNULL(pl.TotalAssessed, 0) > ISNULL(pp.TotalSettled, 0)
                         THEN ISNULL(pl.TotalAssessed, 0) - ISNULL(pp.TotalSettled, 0)
                         ELSE 0 END), 0.00)
                FROM dbo.Students s
                LEFT JOIN (SELECT StudentID, SUM(AssessedAmount) AS TotalAssessed FROM dbo.PenaltyLedger GROUP BY StudentID) pl
                    ON pl.StudentID = s.StudentID
                LEFT JOIN (SELECT StudentID, SUM(PaymentAmount) AS TotalSettled FROM dbo.PenaltyPayments GROUP BY StudentID) pp
                    ON pp.StudentID = s.StudentID;";

            return DbHelper.ExecuteScalar<decimal>(sql);
        }

        public List<string> GetDistinctDepartments()
        {
            const string sql = @"SELECT DISTINCT Department FROM dbo.Students ORDER BY Department ASC;";
            DataTable dt = DbHelper.ExecuteQuery(sql);
            List<string> departments = new List<string> { "All Departments" };
            foreach (DataRow row in dt.Rows)
            {
                departments.Add(Convert.ToString(row["Department"]));
            }
            return departments;
        }

        /// <summary>
        /// Report (a): Defaulters & Unpaid Balance Ledger filtered by department, minimum balance, and search text.
        /// </summary>
        public DataTable GetDefaultersLedgerReport(string departmentFilter, decimal minUnpaidBalance, string searchText)
        {
            const string sql = @"
                WITH LedgerTotals AS (
                    SELECT
                        s.StudentID,
                        s.RollNo,
                        s.FullName,
                        s.Department,
                        s.Semester,
                        ISNULL(pl.PenaltyCount, 0)  AS PenaltyEntries,
                        ISNULL(pl.TotalAssessed, 0.00) AS TotalAssessedPKR,
                        ISNULL(pp.TotalSettled,  0.00) AS TotalSettledPKR,
                        ISNULL(pp.TotalWaivers,  0.00) AS WaiversPKR,
                        CASE WHEN ISNULL(pl.TotalAssessed, 0) > ISNULL(pp.TotalSettled, 0)
                             THEN ISNULL(pl.TotalAssessed, 0) - ISNULL(pp.TotalSettled, 0)
                             ELSE 0.00 END AS NetUnpaidPKR,
                        CASE WHEN ISNULL(pp.TotalSettled, 0) > ISNULL(pl.TotalAssessed, 0)
                             THEN ISNULL(pp.TotalSettled, 0) - ISNULL(pl.TotalAssessed, 0)
                             ELSE 0.00 END AS CreditBalancePKR,
                        pl.OldestPenaltyDate
                    FROM dbo.Students s
                    LEFT JOIN (
                        SELECT StudentID, COUNT(*) AS PenaltyCount, SUM(AssessedAmount) AS TotalAssessed, MIN(CreatedAt) AS OldestPenaltyDate
                        FROM dbo.PenaltyLedger
                        GROUP BY StudentID
                    ) pl ON pl.StudentID = s.StudentID
                    LEFT JOIN (
                        SELECT StudentID,
                               SUM(PaymentAmount) AS TotalSettled,
                               SUM(CASE WHEN PaymentMode = N'WaiverCredit' THEN PaymentAmount ELSE 0.00 END) AS TotalWaivers
                        FROM dbo.PenaltyPayments
                        GROUP BY StudentID
                    ) pp ON pp.StudentID = s.StudentID
                )
                SELECT
                    RollNo,
                    FullName,
                    Department,
                    Semester,
                    PenaltyEntries,
                    TotalAssessedPKR,
                    TotalSettledPKR,
                    WaiversPKR,
                    NetUnpaidPKR,
                    CreditBalancePKR,
                    CASE WHEN NetUnpaidPKR > 0 AND OldestPenaltyDate IS NOT NULL
                         THEN DATEDIFF(DAY, OldestPenaltyDate, SYSDATETIME())
                         ELSE 0 END AS DaysOutstanding
                FROM LedgerTotals
                WHERE NetUnpaidPKR >= @MinBalance
                  AND (@Department = N'All Departments' OR Department = @Department)
                  AND (@Search = N'' OR RollNo LIKE @SearchPattern OR FullName LIKE @SearchPattern)
                ORDER BY NetUnpaidPKR DESC, RollNo ASC;";

            string dept = string.IsNullOrWhiteSpace(departmentFilter) ? "All Departments" : departmentFilter.Trim();
            string cleanSearch = (searchText ?? string.Empty).Trim();

            SqlParameter[] parameters =
            {
                DbHelper.CreateDecimalParameter("@MinBalance", 10, 2, minUnpaidBalance),
                DbHelper.CreateParameter("@Department", SqlDbType.NVarChar, 80, dept),
                DbHelper.CreateParameter("@Search", SqlDbType.NVarChar, 100, cleanSearch),
                DbHelper.CreateParameter("@SearchPattern", SqlDbType.NVarChar, 105, $"%{cleanSearch}%")
            };

            return DbHelper.ExecuteQuery(sql, parameters);
        }

        /// <summary>
        /// Report (b): Payment Receipts & Waivers Audit filtered by date range, payment mode, and search text.
        /// </summary>
        public DataTable GetPaymentReceiptsAuditReport(
            DateTime fromDate,
            DateTime toDate,
            string paymentModeFilter,
            string searchText)
        {
            const string sql = @"
                SELECT
                    pp.ReceiptNo,
                    pp.PaymentDate,
                    s.RollNo,
                    s.FullName AS StudentName,
                    s.Department,
                    pp.PaymentMode,
                    pp.PaymentAmount AS AmountPKR,
                    ISNULL(CAST(pp.PenaltyID AS NVARCHAR(20)), N'Account-Wide') AS TargetPenalty,
                    ls.FullName AS ReceivedBy,
                    ls.Role AS StaffRole,
                    ISNULL(pp.Remarks, N'') AS Remarks
                FROM dbo.PenaltyPayments pp
                INNER JOIN dbo.Students s ON s.StudentID = pp.StudentID
                INNER JOIN dbo.LabStaff ls ON ls.StaffID = pp.ReceivedByStaffID
                WHERE CAST(pp.PaymentDate AS DATE) >= @FromDate
                  AND CAST(pp.PaymentDate AS DATE) <= @ToDate
                  AND (@Mode = N'All Modes' OR pp.PaymentMode = @Mode)
                  AND (@Search = N'' OR pp.ReceiptNo LIKE @SearchPattern OR s.RollNo LIKE @SearchPattern OR s.FullName LIKE @SearchPattern)
                ORDER BY pp.PaymentDate DESC, pp.PaymentID DESC;";

            string mode = string.IsNullOrWhiteSpace(paymentModeFilter) ? "All Modes" : paymentModeFilter.Trim();
            string cleanSearch = (searchText ?? string.Empty).Trim();

            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@FromDate", SqlDbType.Date, fromDate.Date),
                DbHelper.CreateParameter("@ToDate", SqlDbType.Date, toDate.Date),
                DbHelper.CreateParameter("@Mode", SqlDbType.NVarChar, 20, mode),
                DbHelper.CreateParameter("@Search", SqlDbType.NVarChar, 100, cleanSearch),
                DbHelper.CreateParameter("@SearchPattern", SqlDbType.NVarChar, 105, $"%{cleanSearch}%")
            };

            return DbHelper.ExecuteQuery(sql, parameters);
        }

        /// <summary>
        /// Report (c): Active Policies & Blackout Schedule report.
        /// </summary>
        public DataTable GetPoliciesAndBlackoutsReport(string categoryFilter)
        {
            const string sql = @"
                SELECT
                    pc.PolicyKey,
                    pc.PolicyCategory,
                    pc.PolicyValue,
                    pc.DataType,
                    pc.StartDate,
                    pc.EndDate,
                    pc.IsActive,
                    pc.Description,
                    ISNULL(ls.FullName, N'System Seed') AS UpdatedBy,
                    pc.LastUpdatedAt
                FROM dbo.PolicyConfig pc
                LEFT JOIN dbo.LabStaff ls ON ls.StaffID = pc.LastUpdatedByStaffID
                WHERE (@Category = N'All Categories' OR pc.PolicyCategory = @Category)
                ORDER BY pc.PolicyCategory DESC, pc.IsActive DESC, pc.PolicyKey ASC;";

            string cat = string.IsNullOrWhiteSpace(categoryFilter) ? "All Categories" : categoryFilter.Trim();
            SqlParameter[] parameters =
            {
                DbHelper.CreateParameter("@Category", SqlDbType.NVarChar, 25, cat)
            };

            return DbHelper.ExecuteQuery(sql, parameters);
        }

        private static string GenerateNextReceiptNumber(SqlConnection conn, SqlTransaction tx)
        {
            string prefix = $"RCP-{DateTime.Today:yyyyMMdd}-";
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.PenaltyPayments WITH (UPDLOCK, HOLDLOCK)
                WHERE ReceiptNo LIKE @PrefixPattern;";

            int countToday = DbHelper.ExecuteScalar<int>(
                sql,
                new[] { DbHelper.CreateParameter("@PrefixPattern", SqlDbType.NVarChar, 40, prefix + "%") },
                conn,
                tx);

            int seq = countToday + 1;
            string candidate = $"{prefix}{seq:D4}";

            // Guard against any manually seeded collisions
            const string existsSql = @"SELECT COUNT(1) FROM dbo.PenaltyPayments WHERE ReceiptNo = @ReceiptNo;";
            while (DbHelper.ExecuteScalar<int>(
                       existsSql,
                       new[] { DbHelper.CreateParameter("@ReceiptNo", SqlDbType.NVarChar, 35, candidate) },
                       conn,
                       tx) > 0)
            {
                seq++;
                candidate = $"{prefix}{seq:D4}";
            }

            return candidate;
        }

        private static Student MapStudent(DataRow row)
        {
            return new Student
            {
                StudentID = Convert.ToInt32(row["StudentID"]),
                RollNo = Convert.ToString(row["RollNo"]),
                FullName = Convert.ToString(row["FullName"]),
                Department = Convert.ToString(row["Department"]),
                Semester = Convert.ToInt32(row["Semester"]),
                Email = Convert.ToString(row["Email"]),
                Phone = Convert.ToString(row["Phone"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }
    }
}
