using System;
using System.Collections.Generic;

namespace LabClearDesk.App.Core.Models
{
    /// <summary>
    /// Composite ViewModels & Workflow DTOs shared across Member 1, Member 2, and Member 3.
    /// </summary>

    public class StudentEligibilitySnapshot
    {
        public Student Student { get; set; }
        public int ActiveLoanCount { get; set; }
        public int OverdueLoanCount { get; set; }
        public decimal TotalAssessedFines { get; set; }
        public decimal TotalSettled { get; set; }
        public decimal NetBalanceDue { get; set; }
        public decimal CreditBalance { get; set; }
        public int MaxConcurrentItems { get; set; }
        public decimal MaxUnpaidFineThreshold { get; set; }
        public bool IsBlackoutActive { get; set; }
        public string BlackoutReason { get; set; }
        public bool IsEligibleToBorrow => BlockReasons.Count == 0;
        public List<string> BlockReasons { get; set; } = new List<string>();
        public string PrimaryBlockBanner => BlockReasons.Count == 0
            ? "ELIGIBLE — Student cleared to borrow available lab hardware."
            : "BLOCKED: " + string.Join(" | ", BlockReasons);
    }

    public class AvailableUnitView
    {
        public int UnitID { get; set; }
        public int CatalogID { get; set; }
        public string SerialTag { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string DefaultChecklistCSV { get; set; }
        public decimal ReplacementCost { get; set; }
        public decimal RepairBaseFee { get; set; }
        public string ConditionNotes { get; set; }
    }

    public class ActiveIssuanceView
    {
        public int IssuanceID { get; set; }
        public int StudentID { get; set; }
        public string RollNo { get; set; }
        public string StudentName { get; set; }
        public int UnitID { get; set; }
        public string SerialTag { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string DefaultChecklistCSV { get; set; }
        public decimal ReplacementCost { get; set; }
        public decimal RepairBaseFee { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public string IssuanceStatus { get; set; }
        public int DaysOverdue { get; set; }
        public string IssueNotes { get; set; }
    }

    public class PenaltyPreviewResult
    {
        public int DaysLate { get; set; }
        public decimal LateFinePerDay { get; set; }
        public decimal LateFeeAmount { get; set; }
        public string ConditionGrade { get; set; }
        public decimal ConditionFeeAmount { get; set; }
        public decimal TotalPenaltyAmount => LateFeeAmount + ConditionFeeAmount;
        public string ResultingUnitStatus { get; set; } // Available or Under_Repair
        public string BreakdownSummary { get; set; }
    }

    public class RepairUnitView
    {
        public int UnitID { get; set; }
        public string SerialTag { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public string ConditionNotes { get; set; }
        public DateTime? LatestInspectionDate { get; set; }
        public string LatestConditionGrade { get; set; }
        public string LatestChecklistSummary { get; set; }
        public string LatestInspectionRemarks { get; set; }
        public string LastBorrowerRollNo { get; set; }
    }

    public class StudentLedgerSummary
    {
        public Student Student { get; set; }
        public decimal TotalAssessedFines { get; set; }
        public decimal TotalSettled { get; set; }
        public decimal TotalWaiversGranted { get; set; }
        public decimal NetBalanceDue => TotalAssessedFines > TotalSettled ? TotalAssessedFines - TotalSettled : 0m;
        public decimal CreditBalance => TotalSettled > TotalAssessedFines ? TotalSettled - TotalAssessedFines : 0m;
        public List<PenaltyLedgerEntry> Penalties { get; set; } = new List<PenaltyLedgerEntry>();
        public List<PenaltyPaymentEntry> Payments { get; set; } = new List<PenaltyPaymentEntry>();
    }

    public class ClearanceEligibilityView
    {
        public Student Student { get; set; }
        public int ActiveLoanCount { get; set; }
        public int OverdueLoanCount { get; set; }
        public decimal TotalAssessedFines { get; set; }
        public decimal TotalSettled { get; set; }
        public decimal NetBalanceDue => TotalAssessedFines > TotalSettled ? TotalAssessedFines - TotalSettled : 0m;
        public decimal CreditBalance => TotalSettled > TotalAssessedFines ? TotalSettled - TotalAssessedFines : 0m;
        public string ExistingCertificateCode { get; set; }
        public DateTime? ExistingCertificateDate { get; set; }
        public bool HasExistingCertificate => !string.IsNullOrWhiteSpace(ExistingCertificateCode);
        public bool IsEligible => BlockReasons.Count == 0;
        public List<string> BlockReasons { get; set; } = new List<string>();
    }

    public class DashboardKpiSummary
    {
        public int AvailableUnitsCount { get; set; }
        public int ActiveLoansCount { get; set; }
        public int OverdueLoansCount { get; set; }
        public int UnderRepairCount { get; set; }
        public decimal TotalPendingFines { get; set; }
        public bool IsBlackoutToday { get; set; }
        public string BlackoutReason { get; set; }
    }
}
