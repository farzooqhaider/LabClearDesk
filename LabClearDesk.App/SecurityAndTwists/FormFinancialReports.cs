using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using LabClearDesk.App.Core;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Tabbed custom-filtered financial & policy reporting dashboard (Member 3, absorbed Member 4 scope).
    /// Includes CSV export across all three views.
    /// </summary>
    public partial class FormFinancialReports : Form
    {
        private readonly SettlementRepository _settlementRepo = new SettlementRepository();

        public FormFinancialReports()
        {
            InitializeComponent();
        }

        private void FormFinancialReports_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeFilterControls();
                LoadDefaultersReport();
                LoadReceiptsAuditReport();
                LoadPolicyScheduleReport();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Financial Reports Load Error");
            }
        }

        private void InitializeFilterControls()
        {
            List<string> departments = _settlementRepo.GetDistinctDepartments();
            cmbDefDepartment.DataSource = departments;

            dtpRecFrom.Value = DateTime.Today.AddDays(-60);
            dtpRecTo.Value = DateTime.Today;

            cmbRecMode.Items.Clear();
            cmbRecMode.Items.Add("All Modes");
            cmbRecMode.Items.Add("Cash");
            cmbRecMode.Items.Add("BankChallan");
            cmbRecMode.Items.Add("WaiverCredit");
            cmbRecMode.SelectedIndex = 0;

            cmbPolCategory.Items.Clear();
            cmbPolCategory.Items.Add("All Categories");
            cmbPolCategory.Items.Add("THRESHOLD");
            cmbPolCategory.Items.Add("BLACKOUT_DATE");
            cmbPolCategory.SelectedIndex = 0;
        }

        private void btnDefApply_Click(object sender, EventArgs e)
        {
            try
            {
                LoadDefaultersReport();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Defaulters Report Failed");
            }
        }

        private void LoadDefaultersReport()
        {
            string dept = cmbDefDepartment.SelectedItem?.ToString() ?? "All Departments";
            decimal minBal = nudDefMinBalance.Value;
            string search = txtDefSearch.Text.Trim();

            DataTable dt = _settlementRepo.GetDefaultersLedgerReport(dept, minBal, search);
            dgvDefaulters.DataSource = dt;

            FormatCurrencyColumns(dgvDefaulters, new[] { "TotalAssessedPKR", "TotalSettledPKR", "WaiversPKR", "NetUnpaidPKR", "CreditBalancePKR" });

            decimal totalUnpaid = 0m;
            decimal totalCredit = 0m;
            foreach (DataRow row in dt.Rows)
            {
                totalUnpaid += Convert.ToDecimal(row["NetUnpaidPKR"]);
                totalCredit += Convert.ToDecimal(row["CreditBalancePKR"]);
            }

            lblDefSummary.ForeColor = totalUnpaid > 0m ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 101, 52);
            lblDefSummary.Text = $"Showing {dt.Rows.Count} student(s)  |  Total Unpaid Dues: {totalUnpaid:N2} PKR  |  Total Credit Balances: {totalCredit:N2} PKR";
        }

        private void btnRecApply_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpRecTo.Value.Date < dtpRecFrom.Value.Date)
                {
                    MessageBox.Show("End date ('To') must be on or after the start date ('From').", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LoadReceiptsAuditReport();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Receipts Audit Report Failed");
            }
        }

        private void LoadReceiptsAuditReport()
        {
            string mode = cmbRecMode.SelectedItem?.ToString() ?? "All Modes";
            string search = txtRecSearch.Text.Trim();

            DataTable dt = _settlementRepo.GetPaymentReceiptsAuditReport(
                dtpRecFrom.Value.Date,
                dtpRecTo.Value.Date,
                mode,
                search);

            dgvReceiptsAudit.DataSource = dt;
            FormatCurrencyColumns(dgvReceiptsAudit, new[] { "AmountPKR" });

            decimal collectedCashAndBank = 0m;
            decimal waiversTotal = 0m;
            foreach (DataRow row in dt.Rows)
            {
                decimal amt = Convert.ToDecimal(row["AmountPKR"]);
                string rowMode = Convert.ToString(row["PaymentMode"]);
                if (string.Equals(rowMode, "WaiverCredit", StringComparison.OrdinalIgnoreCase))
                {
                    waiversTotal += amt;
                }
                else
                {
                    collectedCashAndBank += amt;
                }
            }

            lblRecSummary.Text =
                $"Receipts Found: {dt.Rows.Count}  |  Cash & Bank Collected: {collectedCashAndBank:N2} PKR  |  Supervisor Waivers: {waiversTotal:N2} PKR  |  Combined Settled: {(collectedCashAndBank + waiversTotal):N2} PKR";
        }

        private void btnPolApply_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPolicyScheduleReport();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Policy Schedule Report Failed");
            }
        }

        private void LoadPolicyScheduleReport()
        {
            string category = cmbPolCategory.SelectedItem?.ToString() ?? "All Categories";
            DataTable dt = _settlementRepo.GetPoliciesAndBlackoutsReport(category);
            dgvPolicyReport.DataSource = dt;

            if (PolicyService.IsDateBlackedOut(DateTime.Today, out string reason))
            {
                lblPolTodayStatus.ForeColor = Color.FromArgb(185, 28, 28);
                lblPolTodayStatus.Text = $"BLACKOUT ACTIVE TODAY: {reason}";
            }
            else
            {
                lblPolTodayStatus.ForeColor = Color.FromArgb(22, 101, 52);
                lblPolTodayStatus.Text = "Today's Borrowing Status: OPEN (No Active Blackout)";
            }
        }

        private void btnDefExport_Click(object sender, EventArgs e)
        {
            ExportGridToCsv(dgvDefaulters, $"LabClear_Defaulters_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        private void btnRecExport_Click(object sender, EventArgs e)
        {
            ExportGridToCsv(dgvReceiptsAudit, $"LabClear_ReceiptsAudit_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        private void btnPolExport_Click(object sender, EventArgs e)
        {
            ExportGridToCsv(dgvPolicyReport, $"LabClear_PolicySchedule_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        private static void FormatCurrencyColumns(DataGridView grid, string[] columnNames)
        {
            foreach (string colName in columnNames)
            {
                if (grid.Columns.Contains(colName))
                {
                    grid.Columns[colName].DefaultCellStyle.Format = "N2";
                    grid.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private void ExportGridToCsv(DataGridView grid, string defaultFileName)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("There are no rows to export in the current view.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV Files (*.csv)|*.csv";
                    sfd.FileName = defaultFileName;
                    if (sfd.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    StringBuilder csv = new StringBuilder();
                    for (int c = 0; c < grid.Columns.Count; c++)
                    {
                        if (c > 0) csv.Append(",");
                        csv.Append(EscapeCsv(grid.Columns[c].HeaderText));
                    }
                    csv.AppendLine();

                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow) continue;
                        for (int c = 0; c < grid.Columns.Count; c++)
                        {
                            if (c > 0) csv.Append(",");
                            object val = row.Cells[c].Value;
                            string text = val == null || val == DBNull.Value ? string.Empty : Convert.ToString(val);
                            csv.Append(EscapeCsv(text));
                        }
                        csv.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Exported {grid.Rows.Count} row(s) to:\r\n{sfd.FileName}", "CSV Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "CSV Export Failed");
            }
        }

        private static string EscapeCsv(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return "\"\"";
            }

            string escaped = input.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
