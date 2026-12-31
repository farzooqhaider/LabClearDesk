using System;

namespace LabClearDesk.App.Core.Models
{
    /// <summary>
    /// Normalized 3NF Domain Entities matching the 10 tables in Database/schema_and_seed.sql (Member 1).
    /// </summary>

    public class Student
    {
        public int StudentID { get; set; }
        public string RollNo { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }
        public int Semester { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class LabStaff
    {
        public int StaffID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; } // Technician | Supervisor | Admin
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class EquipmentCatalogItem
    {
        public int CatalogID { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string DefaultChecklistCSV { get; set; }
        public decimal ReplacementCost { get; set; }
        public decimal RepairBaseFee { get; set; }
        public bool IsActive { get; set; }
    }

    public class EquipmentUnit
    {
        public int UnitID { get; set; }
        public int CatalogID { get; set; }
        public string SerialTag { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Status { get; set; } // Available | Issued | Under_Repair | Written_Off
        public string ConditionNotes { get; set; }
        public DateTime LastUpdatedAt { get; set; }
    }

    public class IssuanceRecord
    {
        public int IssuanceID { get; set; }
        public int StudentID { get; set; }
        public int UnitID { get; set; }
        public int IssuedByStaffID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public string IssuanceStatus { get; set; } // Active | Returned | Overdue
        public string IssueNotes { get; set; }
    }

    public class InspectionLog
    {
        public int InspectionID { get; set; }
        public int IssuanceID { get; set; }
        public int InspectedByStaffID { get; set; }
        public DateTime InspectionDate { get; set; }
        public string ChecklistSummary { get; set; }
        public string ConditionGrade { get; set; } // Intact | Minor_Wear | Damaged | Missing_Parts
        public string Remarks { get; set; }
    }

    public class PenaltyLedgerEntry
    {
        public int PenaltyID { get; set; }
        public int IssuanceID { get; set; }
        public int StudentID { get; set; }
        public string PenaltyType { get; set; } // Late_Fee | Damage_Fee | Missing_Parts | Minor_Wear_Fee
        public decimal AssessedAmount { get; set; }
        public int CreatedByStaffID { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Description { get; set; }
        public string SerialTag { get; set; }
        public string CreatedByName { get; set; }
    }

    public class PenaltyPaymentEntry
    {
        public int PaymentID { get; set; }
        public int StudentID { get; set; }
        public int? PenaltyID { get; set; }
        public int ReceivedByStaffID { get; set; }
        public string ReceiptNo { get; set; }
        public decimal PaymentAmount { get; set; }
        public string PaymentMode { get; set; } // Cash | BankChallan | WaiverCredit
        public DateTime PaymentDate { get; set; }
        public string Remarks { get; set; }
        public string ReceivedByName { get; set; }
    }

    public class ClearanceCertificate
    {
        public int CertificateID { get; set; }
        public int StudentID { get; set; }
        public int IssuedByStaffID { get; set; }
        public string CertificateCode { get; set; }
        public string SemesterTag { get; set; }
        public DateTime IssuedAt { get; set; }
        public bool VerifiedZeroDues { get; set; }
        public string Remarks { get; set; }
    }

    public class PolicyConfigEntry
    {
        public string PolicyKey { get; set; }
        public string PolicyCategory { get; set; } // THRESHOLD | BLACKOUT_DATE
        public string PolicyValue { get; set; }
        public string DataType { get; set; } // INT | DECIMAL | DATE_RANGE
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public int? LastUpdatedByStaffID { get; set; }
        public DateTime LastUpdatedAt { get; set; }
    }
}
