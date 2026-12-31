using System;
using LabClearDesk.App.Core.Models;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Maintains the active authenticated LabStaff session and role-based authorization boundaries.
    /// Authored by Member 3 (Role-Based Security & Architectural Twists).
    /// </summary>
    public static class UserSession
    {
        public static LabStaff CurrentStaff { get; private set; }
        public static DateTime? LoggedInAt { get; private set; }

        public static bool IsAuthenticated => CurrentStaff != null && CurrentStaff.IsActive;

        public static int StaffID => CurrentStaff?.StaffID ?? 0;
        public static string Username => CurrentStaff?.Username ?? string.Empty;
        public static string FullName => CurrentStaff?.FullName ?? "Guest";
        public static string Role => CurrentStaff?.Role ?? string.Empty;
        public static string Email => CurrentStaff?.Email ?? string.Empty;

        public static bool IsAdmin =>
            IsAuthenticated && string.Equals(CurrentStaff.Role, "Admin", StringComparison.OrdinalIgnoreCase);

        public static bool IsSupervisor =>
            IsAuthenticated && string.Equals(CurrentStaff.Role, "Supervisor", StringComparison.OrdinalIgnoreCase);

        public static bool IsTechnician =>
            IsAuthenticated && string.Equals(CurrentStaff.Role, "Technician", StringComparison.OrdinalIgnoreCase);

        public static bool IsSupervisorOrAdmin => IsAdmin || IsSupervisor;

        public static void StartSession(LabStaff staff)
        {
            if (staff == null)
            {
                throw new ArgumentNullException(nameof(staff), "Cannot initialize session with a null staff profile.");
            }

            if (!staff.IsActive)
            {
                throw new InvalidOperationException("Inactive staff accounts cannot start an active session.");
            }

            CurrentStaff = staff;
            LoggedInAt = DateTime.Now;
        }

        public static void ClearSession()
        {
            CurrentStaff = null;
            LoggedInAt = null;
        }

        public static void EnsureAuthenticated()
        {
            if (!IsAuthenticated)
            {
                throw new InvalidOperationException("No active staff session found. Please sign in again.");
            }
        }

        public static void EnsureAdmin(string actionDescription = "perform this administrative action")
        {
            EnsureAuthenticated();
            if (!IsAdmin)
            {
                throw new InvalidOperationException(
                    $"Access denied: Only an Admin may {actionDescription}. Current role: {Role}.");
            }
        }

        public static void EnsureSupervisorOrAdmin(string actionDescription = "perform this privileged action")
        {
            EnsureAuthenticated();
            if (!IsSupervisorOrAdmin)
            {
                throw new InvalidOperationException(
                    $"Access denied: Supervisor or Admin role is required to {actionDescription}. Current role: {Role}.");
            }
        }

        public static string GetDisplayBadge()
        {
            if (!IsAuthenticated)
            {
                return "Not Signed In";
            }

            return $"{FullName} ({Role})";
        }
    }
}
