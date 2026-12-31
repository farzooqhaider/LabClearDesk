using System.Drawing;
using System.Windows.Forms;

namespace LabClearDesk.App.SecurityAndTwists
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblAppTitle;
        private Label lblSubtitle;
        private Panel pnlRoleInfo;
        private Label lblRoleSummary;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Label lblStatusError;
        private Button btnSignIn;
        private Button btnExit;
        private Label lblDemoHint;
        private ErrorProvider errorProvider;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblAppTitle = new Label();
            lblSubtitle = new Label();
            pnlRoleInfo = new Panel();
            lblRoleSummary = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            lblStatusError = new Label();
            btnSignIn = new Button();
            btnExit = new Button();
            lblDemoHint = new Label();
            errorProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlRoleInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(errorProvider)).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(27, 54, 93);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(444, 86);
            pnlHeader.TabIndex = 0;

            // lblAppTitle
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(22, 16);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(165, 30);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "LabClear Desk";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(203, 213, 224);
            lblSubtitle.Location = new Point(24, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(340, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "UET Taxila • Lab Equipment Clearance & Fine Desk";

            // pnlRoleInfo
            pnlRoleInfo.BackColor = Color.FromArgb(235, 244, 255);
            pnlRoleInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlRoleInfo.Controls.Add(lblRoleSummary);
            pnlRoleInfo.Location = new Point(24, 102);
            pnlRoleInfo.Name = "pnlRoleInfo";
            pnlRoleInfo.Size = new Size(396, 44);
            pnlRoleInfo.TabIndex = 1;

            // lblRoleSummary
            lblRoleSummary.Dock = DockStyle.Fill;
            lblRoleSummary.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblRoleSummary.ForeColor = Color.FromArgb(27, 54, 93);
            lblRoleSummary.Location = new Point(0, 0);
            lblRoleSummary.Name = "lblRoleSummary";
            lblRoleSummary.Padding = new Padding(8, 5, 8, 5);
            lblRoleSummary.Size = new Size(394, 42);
            lblRoleSummary.TabIndex = 0;
            lblRoleSummary.Text = "Role Access: Technician (Desk Ops) | Supervisor (Waivers & Repairs) | Admin (Full Policy & Blackout Control)";

            // lblUsername
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblUsername.Location = new Point(24, 162);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(106, 17);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Staff Username";

            // txtUsername
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtUsername.Location = new Point(24, 183);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(376, 25);
            txtUsername.TabIndex = 3;

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblPassword.Location = new Point(24, 222);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(69, 17);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";

            // txtPassword
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(24, 243);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(376, 25);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;

            // chkShowPassword
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            chkShowPassword.Location = new Point(24, 276);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(116, 19);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // lblStatusError
            lblStatusError.BackColor = Color.FromArgb(255, 240, 240);
            lblStatusError.BorderStyle = BorderStyle.FixedSingle;
            lblStatusError.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatusError.ForeColor = Color.FromArgb(180, 30, 30);
            lblStatusError.Location = new Point(24, 304);
            lblStatusError.Name = "lblStatusError";
            lblStatusError.Padding = new Padding(6, 4, 6, 4);
            lblStatusError.Size = new Size(396, 36);
            lblStatusError.TabIndex = 7;
            lblStatusError.TextAlign = ContentAlignment.MiddleLeft;
            lblStatusError.Visible = false;

            // btnSignIn
            btnSignIn.BackColor = Color.FromArgb(27, 54, 93);
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Location = new Point(214, 352);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(100, 34);
            btnSignIn.TabIndex = 8;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += btnSignIn_Click;

            // btnExit
            btnExit.DialogResult = DialogResult.Cancel;
            btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnExit.Location = new Point(320, 352);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 34);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;

            // lblDemoHint
            lblDemoHint.AutoSize = true;
            lblDemoHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point);
            lblDemoHint.ForeColor = Color.FromArgb(100, 110, 125);
            lblDemoHint.Location = new Point(24, 398);
            lblDemoHint.Name = "lblDemoHint";
            lblDemoHint.Size = new Size(372, 13);
            lblDemoHint.TabIndex = 10;
            lblDemoHint.Text = "Seeded Accounts: admin / supervisor / tech1 (see schema_and_seed.sql)";

            // errorProvider
            errorProvider.ContainerControl = this;

            // FormLogin
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnExit;
            ClientSize = new Size(444, 424);
            Controls.Add(lblDemoHint);
            Controls.Add(btnExit);
            Controls.Add(btnSignIn);
            Controls.Add(lblStatusError);
            Controls.Add(chkShowPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(pnlRoleInfo);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staff Authentication — LabClear Desk";
            Load += FormLogin_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlRoleInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(errorProvider)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
