using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LabClearDesk.App.Core;
using LabClearDesk.App.Core.Models;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Admin-controlled Policy & Blackout Rules Manager implementing Twist D.
    /// Inherits BaseTrackedForm for automatic dirty-state FormClosing protection.
    /// Authored by Member 3.
    /// </summary>
    public partial class FormPolicyConfig : BaseTrackedForm
    {
        private readonly PolicyRepository _policyRepository = new PolicyRepository();
        private List<PolicyConfigEntry> _thresholds = new List<PolicyConfigEntry>();
        private List<PolicyConfigEntry> _blackouts = new List<PolicyConfigEntry>();
        private bool _isLoadingSelection;

        public FormPolicyConfig()
        {
            InitializeComponent();
            UnsavedChangesMessage = "You have unsaved policy edits. Close anyway and discard your changes?";
        }

        private void FormPolicyConfig_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyRolePermissions();
                RegisterDirtyTracking(grpEditThreshold);
                RegisterDirtyTracking(grpAddBlackout);
                LoadAllPoliciesFromDb();
                ClearDirty();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Failed to Load Policy Configuration");
            }
        }

        private void ApplyRolePermissions()
        {
            bool canEdit = UserSession.IsAdmin;
            lblRoleAccessBanner.Visible = !canEdit;

            txtThresholdValue.ReadOnly = !canEdit;
            txtThresholdDesc.ReadOnly = !canEdit;
            btnSaveThreshold.Enabled = canEdit;
            btnResetThreshold.Enabled = canEdit;

            txtBlackoutKey.ReadOnly = !canEdit;
            txtBlackoutTitle.ReadOnly = !canEdit;
            txtBlackoutDesc.ReadOnly = !canEdit;
            dtpBlackoutStart.Enabled = canEdit;
            dtpBlackoutEnd.Enabled = canEdit;
            btnAddBlackout.Enabled = canEdit;
            btnToggleBlackout.Enabled = canEdit;
            btnDeleteBlackout.Enabled = canEdit;
        }

        private void LoadAllPoliciesFromDb()
        {
            RunWithoutDirtyTracking(() =>
            {
                _thresholds = _policyRepository.GetThresholdPolicies();
                _blackouts = _policyRepository.GetBlackoutPolicies(activeOnly: false);

                BindThresholdGrid();
                BindBlackoutGrid();
                RefreshTodayBlackoutBanner();
            });
        }

        private void BindThresholdGrid()
        {
            string previouslySelectedKey = txtThresholdKey.Text;

            dgvThresholds.DataSource = null;
            dgvThresholds.Columns.Clear();
            dgvThresholds.AutoGenerateColumns = false;

            dgvThresholds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PolicyKey", HeaderText = "Policy Key", FillWeight = 22 });
            dgvThresholds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PolicyValue", HeaderText = "Current Value", FillWeight = 14 });
            dgvThresholds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DataType", HeaderText = "Type", FillWeight = 10 });
            dgvThresholds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Rule Description", FillWeight = 38 });
            dgvThresholds.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LastUpdatedAt",
                HeaderText = "Last Updated",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" }
            });

            dgvThresholds.DataSource = _thresholds;

            if (dgvThresholds.Rows.Count > 0)
            {
                int targetIndex = 0;
                if (!string.IsNullOrWhiteSpace(previouslySelectedKey))
                {
                    for (int i = 0; i < _thresholds.Count; i++)
                    {
                        if (string.Equals(_thresholds[i].PolicyKey, previouslySelectedKey, StringComparison.OrdinalIgnoreCase))
                        {
                            targetIndex = i;
                            break;
                        }
                    }
                }

                dgvThresholds.Rows[targetIndex].Selected = true;
                PopulateThresholdEditor(_thresholds[targetIndex]);
            }
        }

        private void BindBlackoutGrid()
        {
            dgvBlackouts.DataSource = null;
            dgvBlackouts.Columns.Clear();
            dgvBlackouts.AutoGenerateColumns = false;

            dgvBlackouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PolicyKey", HeaderText = "Blackout Key", FillWeight = 20 });
            dgvBlackouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PolicyValue", HeaderText = "Reason / Event", FillWeight = 24 });
            dgvBlackouts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StartDate",
                HeaderText = "Start Date",
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });
            dgvBlackouts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EndDate",
                HeaderText = "End Date",
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });
            dgvBlackouts.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "Active", FillWeight = 8 });
            dgvBlackouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Notes", FillWeight = 24 });

            dgvBlackouts.DataSource = _blackouts;
        }

        private void RefreshTodayBlackoutBanner()
        {
            if (PolicyService.IsDateBlackedOut(DateTime.Today, out string blackoutReason))
            {
                lblBlackoutStatus.BackColor = Color.FromArgb(185, 28, 28);
                lblBlackoutStatus.Text = $"BLACKOUT ACTIVE TODAY: {blackoutReason}";
            }
            else
            {
                lblBlackoutStatus.BackColor = Color.FromArgb(22, 120, 68);
                lblBlackoutStatus.Text = "Today's Borrowing Status: OPEN (No Active Blackout)";
            }
        }

        private void PopulateThresholdEditor(PolicyConfigEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            _isLoadingSelection = true;
            RunWithoutDirtyTracking(() =>
            {
                ValidationHelper.ClearAll(errorProvider, grpEditThreshold);
                txtThresholdKey.Text = entry.PolicyKey;
                txtThresholdType.Text = entry.DataType;
                txtThresholdValue.Text = entry.PolicyValue;
                txtThresholdDesc.Text = entry.Description;
            });
            _isLoadingSelection = false;
        }

        private void dgvThresholds_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoadingSelection || dgvThresholds.SelectedRows.Count == 0)
            {
                return;
            }

            if (dgvThresholds.SelectedRows[0].DataBoundItem is PolicyConfigEntry selected)
            {
                PopulateThresholdEditor(selected);
            }
        }

        private void btnSaveThreshold_Click(object sender, EventArgs e)
        {
            try
            {
                UserSession.EnsureAdmin("update threshold policies");
                ValidationHelper.ClearAll(errorProvider, grpEditThreshold);

                if (string.IsNullOrWhiteSpace(txtThresholdKey.Text))
                {
                    MessageBox.Show("Select a threshold row to edit first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string dataType = txtThresholdType.Text.Trim().ToUpperInvariant();
                string normalizedValue;

                if (dataType == "INT")
                {
                    if (!ValidationHelper.RequirePositiveInt(txtThresholdValue, errorProvider, "Policy Value", out int intVal))
                    {
                        return;
                    }
                    normalizedValue = intVal.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    if (!ValidationHelper.RequireNonNegativeDecimal(txtThresholdValue, errorProvider, "Policy Value", out decimal decVal))
                    {
                        return;
                    }
                    if (txtThresholdKey.Text.IndexOf("Percent", StringComparison.OrdinalIgnoreCase) >= 0 && decVal > 100m)
                    {
                        errorProvider.SetError(txtThresholdValue, "Percentage policy cannot exceed 100%.");
                        return;
                    }
                    normalizedValue = decVal.ToString("0.00", CultureInfo.InvariantCulture);
                }

                if (!ValidationHelper.RequireText(txtThresholdDesc, errorProvider, "Description"))
                {
                    return;
                }

                _policyRepository.UpdateThresholdPolicy(
                    txtThresholdKey.Text.Trim(),
                    normalizedValue,
                    txtThresholdDesc.Text.Trim(),
                    UserSession.StaffID);

                LoadAllPoliciesFromDb();
                ClearDirty();
                PolicyService.NotifyPoliciesUpdated();

                lblThresholdFeedback.ForeColor = Color.FromArgb(22, 101, 52);
                lblThresholdFeedback.Text = $"Saved '{txtThresholdKey.Text}' = {normalizedValue} at {DateTime.Now:HH:mm:ss}. Live across all desks.";
                MessageBox.Show(
                    $"Policy '{txtThresholdKey.Text}' has been updated to '{normalizedValue}' and reloaded live.",
                    "Policy Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Threshold Save Failed");
            }
        }

        private void btnResetThreshold_Click(object sender, EventArgs e)
        {
            if (dgvThresholds.SelectedRows.Count > 0 &&
                dgvThresholds.SelectedRows[0].DataBoundItem is PolicyConfigEntry selected)
            {
                PopulateThresholdEditor(selected);
                ClearDirty();
                lblThresholdFeedback.ForeColor = Color.FromArgb(75, 85, 99);
                lblThresholdFeedback.Text = "Unsaved edits discarded.";
            }
        }

        private void btnAddBlackout_Click(object sender, EventArgs e)
        {
            try
            {
                UserSession.EnsureAdmin("add a blackout window");
                ValidationHelper.ClearAll(errorProvider, grpAddBlackout);

                bool validKey = ValidationHelper.RequireText(txtBlackoutKey, errorProvider, "Rule Key");
                bool validTitle = ValidationHelper.RequireText(txtBlackoutTitle, errorProvider, "Blackout Reason");
                bool validDates = ValidationHelper.RequireDateOrder(
                    dtpBlackoutStart,
                    dtpBlackoutEnd,
                    errorProvider,
                    "End Date must be on or after Start Date.");

                if (!validKey || !validTitle || !validDates)
                {
                    return;
                }

                _policyRepository.AddBlackoutWindow(
                    txtBlackoutKey.Text.Trim(),
                    txtBlackoutTitle.Text.Trim(),
                    dtpBlackoutStart.Value.Date,
                    dtpBlackoutEnd.Value.Date,
                    string.IsNullOrWhiteSpace(txtBlackoutDesc.Text) ? txtBlackoutTitle.Text.Trim() : txtBlackoutDesc.Text.Trim(),
                    UserSession.StaffID);

                RunWithoutDirtyTracking(() =>
                {
                    txtBlackoutKey.Clear();
                    txtBlackoutTitle.Clear();
                    txtBlackoutDesc.Clear();
                    dtpBlackoutStart.Value = DateTime.Today;
                    dtpBlackoutEnd.Value = DateTime.Today.AddDays(1);
                });

                LoadAllPoliciesFromDb();
                ClearDirty();
                PolicyService.NotifyPoliciesUpdated();

                lblBlackoutFeedback.ForeColor = Color.FromArgb(22, 101, 52);
                lblBlackoutFeedback.Text = $"Blackout window added and enforced live as of {DateTime.Now:HH:mm:ss}.";
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Add Blackout Window Failed");
            }
        }

        private void btnToggleBlackout_Click(object sender, EventArgs e)
        {
            try
            {
                UserSession.EnsureAdmin("toggle blackout status");
                if (dgvBlackouts.SelectedRows.Count == 0 ||
                    !(dgvBlackouts.SelectedRows[0].DataBoundItem is PolicyConfigEntry selected))
                {
                    MessageBox.Show("Select a blackout window first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                bool nextState = !selected.IsActive;
                _policyRepository.SetBlackoutActiveStatus(selected.PolicyKey, nextState, UserSession.StaffID);
                LoadAllPoliciesFromDb();
                PolicyService.NotifyPoliciesUpdated();

                lblBlackoutFeedback.ForeColor = Color.FromArgb(22, 101, 52);
                lblBlackoutFeedback.Text = $"Blackout '{selected.PolicyKey}' is now {(nextState ? "ACTIVE" : "INACTIVE")}.";
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Toggle Blackout Failed");
            }
        }

        private void btnDeleteBlackout_Click(object sender, EventArgs e)
        {
            try
            {
                UserSession.EnsureAdmin("delete a blackout window");
                if (dgvBlackouts.SelectedRows.Count == 0 ||
                    !(dgvBlackouts.SelectedRows[0].DataBoundItem is PolicyConfigEntry selected))
                {
                    MessageBox.Show("Select a blackout window to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Permanently delete blackout rule '{selected.PolicyKey}' ({selected.PolicyValue})?",
                    "Confirm Blackout Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                _policyRepository.DeleteBlackoutWindow(selected.PolicyKey);
                LoadAllPoliciesFromDb();
                PolicyService.NotifyPoliciesUpdated();

                lblBlackoutFeedback.ForeColor = Color.FromArgb(180, 40, 40);
                lblBlackoutFeedback.Text = $"Blackout rule '{selected.PolicyKey}' deleted.";
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Delete Blackout Failed");
            }
        }

        private void btnRefreshAll_Click(object sender, EventArgs e)
        {
            if (IsDirty && !ConfirmDiscardChanges())
            {
                return;
            }

            try
            {
                LoadAllPoliciesFromDb();
                ClearDirty();
                lblThresholdFeedback.Text = $"Policies reloaded live from SQL Server at {DateTime.Now:HH:mm:ss}.";
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Reload Failed");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
