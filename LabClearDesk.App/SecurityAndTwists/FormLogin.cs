using System;
using System.Windows.Forms;
using LabClearDesk.App.Core;
using LabClearDesk.App.Core.Models;

namespace LabClearDesk.App.SecurityAndTwists
{
    /// <summary>
    /// Standard WinForms staff login dialog authenticating against LabStaff via SHA-256.
    /// Authored by Member 3.
    /// </summary>
    public partial class FormLogin : Form
    {
        private readonly AuthRepository _authRepository = new AuthRepository();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            lblStatusError.Visible = false;
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            lblStatusError.Visible = false;
            ValidationHelper.ClearAll(errorProvider, this);

            bool hasUser = ValidationHelper.RequireText(txtUsername, errorProvider, "Username");
            bool hasPass = ValidationHelper.RequireText(txtPassword, errorProvider, "Password");
            if (!hasUser || !hasPass)
            {
                ShowInlineError("Please complete all required login fields.");
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnSignIn.Enabled = false;

                LabStaff authenticatedStaff = _authRepository.Authenticate(
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    out string failureReason);

                if (authenticatedStaff == null)
                {
                    ShowInlineError(failureReason);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                UserSession.StartSession(authenticatedStaff);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Authentication Error");
            }
            finally
            {
                btnSignIn.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ShowInlineError(string message)
        {
            lblStatusError.Text = message;
            lblStatusError.Visible = true;
        }
    }
}
