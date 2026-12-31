using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.SqlClient;
using LabClearDesk.App.Core.Models;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Strongly typed runtime policy provider for Twist D (Database-Driven Policy & Blackout Rules).
    /// Zero business thresholds are hardcoded in C#; all limits and blackout windows are queried live from PolicyConfig.
    /// Authored by Member 3.
    /// </summary>
    public static class PolicyService
    {
        private static readonly PolicyRepository _repository = new PolicyRepository();

        // Policy keys matching Database/schema_and_seed.sql (identifiers only, never numeric values)
        public const string KeyMaxConcurrentItems = "MaxConcurrentItems";
        public const string KeyMaxUnpaidFineThreshold = "MaxUnpaidFineThreshold";
        public const string KeyLateFinePerDay = "LateFinePerDay";
        public const string KeyDefaultLoanDays = "DefaultLoanDays";
        public const string KeyMaxWaiverPercent = "MaxWaiverPercent";
        public const string KeyMinorWearFeePercent = "MinorWearFeePercent";
        public const string KeyDamagedFeePercent = "DamagedFeePercent";
        public const string KeyMissingPartsFeePercent = "MissingPartsFeePercent";

        /// <summary>
        /// Raised whenever an Admin modifies thresholds or blackout dates so open screens can refresh immediately.
        /// </summary>
        public static event EventHandler PoliciesChanged;

        public static void NotifyPoliciesUpdated()
        {
            PoliciesChanged?.Invoke(null, EventArgs.Empty);
        }

        public static int GetMaxConcurrentItems(SqlConnection conn = null, SqlTransaction tx = null)
        {
            return ReadRequiredInt(KeyMaxConcurrentItems, conn, tx);
        }

        public static decimal GetMaxUnpaidFineThreshold(SqlConnection conn = null, SqlTransaction tx = null)
        {
            return ReadRequiredDecimal(KeyMaxUnpaidFineThreshold, conn, tx);
        }

        public static decimal GetLateFinePerDay(SqlConnection conn = null, SqlTransaction tx = null)
        {
            return ReadRequiredDecimal(KeyLateFinePerDay, conn, tx);
        }

        public static int GetDefaultLoanDays(SqlConnection conn = null, SqlTransaction tx = null)
        {
            return ReadRequiredInt(KeyDefaultLoanDays, conn, tx);
        }

        public static decimal GetMaxWaiverPercent(SqlConnection conn = null, SqlTransaction tx = null)
        {
            return ReadRequiredDecimal(KeyMaxWaiverPercent, conn, tx);
        }

        public static decimal GetConditionFeePercent(
            string conditionGrade,
            SqlConnection conn = null,
            SqlTransaction tx = null)
        {
            if (string.IsNullOrWhiteSpace(conditionGrade))
            {
                throw new ArgumentException("Condition grade is required.", nameof(conditionGrade));
            }

            switch (conditionGrade.Trim())
            {
                case "Intact":
                    return 0m;
                case "Minor_Wear":
                    return ReadRequiredDecimal(KeyMinorWearFeePercent, conn, tx);
                case "Damaged":
                    return ReadRequiredDecimal(KeyDamagedFeePercent, conn, tx);
                case "Missing_Parts":
                    return ReadRequiredDecimal(KeyMissingPartsFeePercent, conn, tx);
                default:
                    throw new ArgumentException($"Unsupported condition grade '{conditionGrade}'.", nameof(conditionGrade));
            }
        }

        public static bool IsDateBlackedOut(
            DateTime date,
            out string reason,
            SqlConnection conn = null,
            SqlTransaction tx = null)
        {
            PolicyConfigEntry match = _repository.FindActiveBlackoutForDate(date.Date, conn, tx);
            if (match != null)
            {
                string rangeText = (match.StartDate.HasValue && match.EndDate.HasValue)
                    ? $"{match.StartDate.Value:yyyy-MM-dd} to {match.EndDate.Value:yyyy-MM-dd}"
                    : "Active Window";
                reason = $"{match.PolicyValue} ({rangeText})";
                return true;
            }

            reason = string.Empty;
            return false;
        }

        public static List<PolicyConfigEntry> GetAllThresholdPolicies()
        {
            return _repository.GetThresholdPolicies();
        }

        public static List<PolicyConfigEntry> GetAllBlackoutPolicies(bool activeOnly = false)
        {
            return _repository.GetBlackoutPolicies(activeOnly);
        }

        private static int ReadRequiredInt(string key, SqlConnection conn, SqlTransaction tx)
        {
            PolicyConfigEntry entry = _repository.GetPolicyByKey(key, conn, tx);
            if (entry == null)
            {
                throw new InvalidOperationException(
                    $"Required policy '{key}' is missing or inactive in PolicyConfig. Ask an Admin to configure it.");
            }

            if (!int.TryParse(entry.PolicyValue.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
            {
                throw new InvalidOperationException(
                    $"Policy '{key}' contains invalid integer value '{entry.PolicyValue}' in PolicyConfig.");
            }

            return parsed;
        }

        private static decimal ReadRequiredDecimal(string key, SqlConnection conn, SqlTransaction tx)
        {
            PolicyConfigEntry entry = _repository.GetPolicyByKey(key, conn, tx);
            if (entry == null)
            {
                throw new InvalidOperationException(
                    $"Required policy '{key}' is missing or inactive in PolicyConfig. Ask an Admin to configure it.");
            }

            if (!decimal.TryParse(entry.PolicyValue.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsed))
            {
                throw new InvalidOperationException(
                    $"Policy '{key}' contains invalid decimal value '{entry.PolicyValue}' in PolicyConfig.");
            }

            return parsed;
        }
    }
}
