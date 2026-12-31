using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using LabClearDesk.App.Core;
using LabClearDesk.App.Core.Models;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Split & Partial Fine Settlement Desk implementing Twist C.
    /// Supports partial installments, credit balances, role-gated WaiverCredit bounded by Twist D PolicyConfig,
    /// and printable/copyable itemized receipt summaries.
    /// Authored by Member 3.
    /// </summary>
    public partial class FormSettlementLedger : BaseTrackedForm
    {
        private readonly SettlementRepository _settlementRepo = new SettlementRepository();
        private StudentLedgerSummary _currentLedger;
        private int? _selectedPenaltyId;

        public FormSettlementLedger()
        {
            InitializeComponent();
            UnsavedChangesMessage = "You have an uncommitted payment entry. Close anyway and discard it?";
        }

        public void LoadStudentByRollNo(string rollNo)
        {
            txtRollNo.Text = rollNo ?? string.Empty;
            PerformLookup();
        }

        private void FormSettlementLedger_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigurePaymentModes();
                RegisterDirtyTracking(grpSettlementEntry);
                SetEntryEnabled(false);
                ClearDirty();
                txtRollNo.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Settlement Desk Initialization Error");
            }
        }

        private void ConfigurePaymentModes()
        {
            RunWithoutDirtyTracking(() =>
            {
                cmbPaymentMode.Items.Clear();
                cmbPaymentMode.Items.Add("Cash");
                cmbPaymentMode.Items.Add("BankChallan");
                if (UserSession.IsSupervisorOrAdmin)
                {
                    cmbPaymentMode.Items.Add("WaiverCredit");
                }
                cmbPaymentMode.SelectedIndex = 0;
                UpdateWaiverPolicyHint();
            });
        }

        private void txtRollNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                PerformLookup();
            }
        }

        private void btnLookup_Click(object sender, EventArgs e)
        {
            PerformLookup();
        }

        private void PerformLookup()
        {
            if (IsDirty && !ConfirmDiscardChanges())
            {
                return;
            }

            try
            {
                ValidationHelper.ClearAll(errorProvider, this);
                string rollNo = txtRollNo.Text.Trim();
                if (string.IsNullOrWhiteSpace(rollNo))
                {
                    errorProvider.SetError(txtRollNo, "Enter a student Roll No.");
                    return;
                }

                StudentLedgerSummary ledger = _settlementRepo.GetStudentLedgerSummary(rollNo);
                if (ledger == null)
                {
                    _currentLedger = null;
                    ClearLedgerDisplay();
                    lblStudentInfo.ForeColor = Color.FromArgb(185, 28, 28);
                    lblStudentInfo.Text = $"No student found with Roll No '{rollNo}'.";
                    SetEntryEnabled(false);
                    return;
                }

                _currentLedger = ledger;
                BindLedgerSummary();
                SetEntryEnabled(true);
                ResetEntryInputs();
                ClearDirty();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Student Ledger Lookup Failed");
            }
        }

        private void BindLedgerSummary()
        {
            Student s = _currentLedger.Student;
            lblStudentInfo.ForeColor = Color.FromArgb(27, 54, 93);
            lblStudentInfo.Text = $"{s.RollNo} — {s.FullName} | {s.Department} (Semester {s.Semester}) | Email: {s.Email}";

            lblCardAssessedValue.Text = $"{_currentLedger.TotalAssessedFines:N2} PKR";
            lblCardSettledValue.Text = $"{_currentLedger.TotalSettled:N2} PKR";
            lblCardNetDueValue.Text = $"{_currentLedger.NetBalanceDue:N2} PKR";
            lblCardCreditValue.Text = $"{_currentLedger.CreditBalance:N2} PKR";

            lblCardNetDueValue.ForeColor = _currentLedger.NetBalanceDue > 0m
                ? Color.FromArgb(185, 28, 28)
                : Color.FromArgb(22, 101, 52);

            BindPenaltiesGrid();
            BindPaymentsGrid();
            UpdateWaiverPolicyHint();
        }

        private void BindPenaltiesGrid()
        {
            dgvPenalties.DataSource = null;
            dgvPenalties.Columns.Clear();
            dgvPenalties.AutoGenerateColumns = false;

            dgvPenalties.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PenaltyID", HeaderText = "ID", FillWeight = 10 });
            dgvPenalties.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SerialTag", HeaderText = "Serial Tag", FillWeight = 18 });
            dgvPenalties.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PenaltyType", HeaderText = "Type", FillWeight = 18 });
            dgvPenalties.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AssessedAmount",
                HeaderText = "Amount (PKR)",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvPenalties.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreatedAt",
                HeaderText = "Date",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });
            dgvPenalties.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Reason", FillWeight = 30 });

            dgvPenalties.DataSource = _currentLedger.Penalties;
        }

        private void BindPaymentsGrid()
        {
            dgvPayments.DataSource = null;
            dgvPayments.Columns.Clear();
            dgvPayments.AutoGenerateColumns = false;

            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReceiptNo", HeaderText = "Receipt No", FillWeight = 22 });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentMode", HeaderText = "Mode", FillWeight = 16 });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentAmount",
                HeaderText = "Paid (PKR)",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentDate",
                HeaderText = "Date",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReceivedByName", HeaderText = "Staff", FillWeight = 16 });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Remarks", HeaderText = "Remarks", FillWeight = 24 });

            dgvPayments.DataSource = _currentLedger.Payments;
        }

        private void ClearLedgerDisplay()
        {
            dgvPenalties.DataSource = null;
            dgvPayments.DataSource = null;
            lblCardAssessedValue.Text = "0.00 PKR";
            lblCardSettledValue.Text = "0.00 PKR";
            lblCardNetDueValue.Text = "0.00 PKR";
            lblCardCreditValue.Text = "0.00 PKR";
            _selectedPenaltyId = null;
            txtTargetPenalty.Text = "Account-Wide";
        }

        private void SetEntryEnabled(bool enabled)
        {
            grpSettlementEntry.Enabled = enabled;
            btnViewReceipt.Enabled = enabled && _currentLedger != null && _currentLedger.Payments.Count > 0;
        }

        private void ResetEntryInputs()
        {
            RunWithoutDirtyTracking(() =>
            {
                ValidationHelper.ClearAll(errorProvider, grpSettlementEntry);
                txtPaymentAmount.Clear();
                txtRemarks.Clear();
                chkAccountWide.Checked = _currentLedger == null || _currentLedger.Penalties.Count == 0;
                if (cmbPaymentMode.Items.Count > 0)
                {
                    cmbPaymentMode.SelectedIndex = 0;
                }
                SyncTargetPenaltyField();
                UpdateWaiverPolicyHint();
            });
        }

        private void dgvPenalties_SelectionChanged(object sender, EventArgs e)
        {
            if (chkAccountWide.Checked)
            {
                return;
            }
            SyncTargetPenaltyField();
        }

        private void chkAccountWide_CheckedChanged(object sender, EventArgs e)
        {
            SyncTargetPenaltyField();
        }

        private void SyncTargetPenaltyField()
        {
            if (chkAccountWide.Checked || dgvPenalties.SelectedRows.Count == 0)
            {
                _selectedPenaltyId = null;
                txtTargetPenalty.Text = "Account-Wide";
                return;
            }

            if (dgvPenalties.SelectedRows[0].DataBoundItem is PenaltyLedgerEntry selected)
            {
                _selectedPenaltyId = selected.PenaltyID;
                txtTargetPenalty.Text = $"#{selected.PenaltyID} ({selected.PenaltyType})";
            }
        }

        private void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateWaiverPolicyHint();
        }

        private void UpdateWaiverPolicyHint()
        {
            string selectedMode = cmbPaymentMode.SelectedItem as string ?? "Cash";
            if (string.Equals(selectedMode, "WaiverCredit", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    decimal capPct = PolicyService.GetMaxWaiverPercent();
                    if (_currentLedger != null)
                    {
                        decimal maxTotal = Math.Round(_currentLedger.TotalAssessedFines * (capPct / 100m), 2, MidpointRounding.AwayFromZero);
                        decimal remaining = Math.Max(0m, Math.Min(maxTotal - _currentLedger.TotalWaiversGranted, _currentLedger.NetBalanceDue));
                        lblWaiverPolicyInfo.ForeColor = Color.FromArgb(146, 64, 14);
                        lblWaiverPolicyInfo.Text = $"Supervisor/Admin Waiver Policy: Max {capPct:N1}% ({maxTotal:N2} PKR). Remaining waiver allowance: {remaining:N2} PKR. Remarks mandatory.";
                    }
                    else
                    {
                        lblWaiverPolicyInfo.ForeColor = Color.FromArgb(146, 64, 14);
                        lblWaiverPolicyInfo.Text = $"Supervisor/Admin Waiver Policy: Max {capPct:N1}% of total assessed fines (PolicyConfig).";
                    }
                }
                catch
                {
                    lblWaiverPolicyInfo.Text = "WaiverCredit requires Supervisor/Admin role and follows PolicyConfig cap.";
                }
            }
            else if (!UserSession.IsSupervisorOrAdmin)
            {
                lblWaiverPolicyInfo.ForeColor = Color.FromArgb(71, 85, 105);
                lblWaiverPolicyInfo.Text = "Technician Mode: Cash & BankChallan partial settlements enabled. WaiverCredit requires Supervisor/Admin login.";
            }
            else
            {
                lblWaiverPolicyInfo.ForeColor = Color.FromArgb(44, 82, 130);
                lblWaiverPolicyInfo.Text = "Split/partial payments allowed. Any overpayment is tracked as Student Credit Balance.";
            }
        }

        private void btnFillExactDue_Click(object sender, EventArgs e)
        {
            if (_currentLedger == null)
            {
                return;
            }

            if (_currentLedger.NetBalanceDue <= 0m)
            {
                MessageBox.Show("This student currently has 0.00 PKR balance due.", "Zero Balance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            txtPaymentAmount.Text = _currentLedger.NetBalanceDue.ToString("0.00", CultureInfo.InvariantCulture);
            MarkDirty(true);
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (_currentLedger == null)
            {
                return;
            }

            try
            {
                ValidationHelper.ClearAll(errorProvider, grpSettlementEntry);

                bool validAmount = ValidationHelper.RequirePositiveDecimal(txtPaymentAmount, errorProvider, "Settlement Amount", out decimal amount);
                bool validMode = ValidationHelper.RequireComboSelection(cmbPaymentMode, errorProvider, "Payment Mode");
                if (!validAmount || !validMode)
                {
                    return;
                }

                string mode = cmbPaymentMode.SelectedItem.ToString();
                if (string.Equals(mode, "WaiverCredit", StringComparison.OrdinalIgnoreCase) &&
                    !ValidationHelper.RequireText(txtRemarks, errorProvider, "Waiver Justification"))
                {
                    return;
                }

                // Friendly warning if a Cash/BankChallan payment exceeds NetBalanceDue (will create credit balance)
                if (!string.Equals(mode, "WaiverCredit", StringComparison.OrdinalIgnoreCase) &&
                    amount > _currentLedger.NetBalanceDue)
                {
                    decimal projectedCredit = (amount - _currentLedger.NetBalanceDue) + _currentLedger.CreditBalance;
                    DialogResult overpayConfirm = MessageBox.Show(
                        $"Entered amount ({amount:N2} PKR) exceeds current Net Balance Due ({_currentLedger.NetBalanceDue:N2} PKR).\r\n\r\n" +
                        $"Proceeding will clear all dues and record a Credit Balance of {projectedCredit:N2} PKR. Continue?",
                        "Confirm Overpayment / Credit Balance",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (overpayConfirm != DialogResult.Yes)
                    {
                        return;
                    }
                }

                int? linkedPenaltyId = chkAccountWide.Checked ? (int?)null : _selectedPenaltyId;
                PenaltyPaymentEntry receipt = _settlementRepo.RecordSettlementAtomically(
                    _currentLedger.Student.StudentID,
                    linkedPenaltyId,
                    amount,
                    mode,
                    txtRemarks.Text.Trim(),
                    UserSession.StaffID);

                // Reload live ledger from SQL Server
                _currentLedger = _settlementRepo.GetStudentLedgerSummaryById(_currentLedger.Student.StudentID);
                BindLedgerSummary();
                SetEntryEnabled(true);
                ResetEntryInputs();
                ClearDirty();

                ShowReceiptDialog(receipt);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Settlement Commit Failed");
            }
        }

        private void btnViewReceipt_Click(object sender, EventArgs e)
        {
            if (_currentLedger == null || dgvPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a payment receipt row first.", "No Receipt Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvPayments.SelectedRows[0].DataBoundItem is PenaltyPaymentEntry entry)
            {
                ShowReceiptDialog(entry);
            }
        }

        private void dgvPayments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPayments.Rows[e.RowIndex].DataBoundItem is PenaltyPaymentEntry entry)
            {
                ShowReceiptDialog(entry);
            }
        }

        private void ShowReceiptDialog(PenaltyPaymentEntry entry)
        {
            if (entry == null || _currentLedger == null)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("     UET TAXILA — LABCLEAR DESK SETTLEMENT RECEIPT");
            sb.AppendLine("============================================================");
            sb.AppendLine($"Receipt No       : {entry.ReceiptNo}");
            sb.AppendLine($"Date & Time      : {entry.PaymentDate:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine($"Student Roll No  : {_currentLedger.Student.RollNo}");
            sb.AppendLine($"Student Name     : {_currentLedger.Student.FullName}");
            sb.AppendLine($"Department       : {_currentLedger.Student.Department} (Sem {_currentLedger.Student.Semester})");
            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine($"Payment Mode     : {entry.PaymentMode}");
            sb.AppendLine($"Linked Penalty   : {(entry.PenaltyID.HasValue ? "#" + entry.PenaltyID.Value : "Account-Wide Settlement")}");
            sb.AppendLine($"Amount Settled   : {entry.PaymentAmount:N2} PKR");
            sb.AppendLine($"Received By      : {entry.ReceivedByName}");
            sb.AppendLine($"Remarks          : {(string.IsNullOrWhiteSpace(entry.Remarks) ? "N/A" : entry.Remarks)}");
            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine($"Total Assessed   : {_currentLedger.TotalAssessedFines:N2} PKR");
            sb.AppendLine($"Total Settled    : {_currentLedger.TotalSettled:N2} PKR");
            sb.AppendLine($"Remaining Due    : {_currentLedger.NetBalanceDue:N2} PKR");
            sb.AppendLine($"Credit Balance   : {_currentLedger.CreditBalance:N2} PKR");
            sb.AppendLine("============================================================");

            string receiptText = sb.ToString();

            using (Form dlg = new Form())
            {
                dlg.Text = $"Settlement Receipt — {entry.ReceiptNo}";
                dlg.Size = new Size(560, 460);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                TextBox txtBody = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Font = new Font("Consolas", 9.5F, FontStyle.Regular),
                    Location = new Point(14, 14),
                    Size = new Size(516, 354),
                    Text = receiptText
                };

                Button btnCopy = new Button
                {
                    Text = "Copy to Clipboard",
                    Location = new Point(14, 378),
                    Size = new Size(145, 32)
                };
                btnCopy.Click += (s, ev) =>
                {
                    Clipboard.SetText(receiptText);
                    MessageBox.Show("Receipt copied to clipboard.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                Button btnSaveTxt = new Button
                {
                    Text = "Save Receipt (.txt)",
                    Location = new Point(168, 378),
                    Size = new Size(150, 32)
                };
                btnSaveTxt.Click += (s, ev) =>
                {
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "Text Files (*.txt)|*.txt";
                        sfd.FileName = $"{entry.ReceiptNo}.txt";
                        if (sfd.ShowDialog(dlg) == DialogResult.OK)
                        {
                            File.WriteAllText(sfd.FileName, receiptText, Encoding.UTF8);
                            MessageBox.Show("Receipt saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                };

                Button btnOk = new Button
                {
                    Text = "Close",
                    DialogResult = DialogResult.OK,
                    Location = new Point(430, 378),
                    Size = new Size(100, 32)
                };

                dlg.Controls.Add(txtBody);
                dlg.Controls.Add(btnCopy);
                dlg.Controls.Add(btnSaveTxt);
                dlg.Controls.Add(btnOk);
                dlg.AcceptButton = btnOk;
                dlg.ShowDialog(this);
            }
        }

        private void btnResetEntry_Click(object sender, EventArgs e)
        {
            ResetEntryInputs();
            ClearDirty();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
