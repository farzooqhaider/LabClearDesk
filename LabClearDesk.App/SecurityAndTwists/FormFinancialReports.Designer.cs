using System.Drawing;
using System.Windows.Forms;

namespace LabClearDesk.App.SecurityAndTwists
{
    partial class FormFinancialReports
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;

        private TabControl tabReports;
        private TabPage tabDefaulters;
        private TabPage tabReceiptsAudit;
        private TabPage tabPolicySchedule;

        // Tab 1: Defaulters
        private Panel pnlDefFilters;
        private Label lblDefDept;
        private ComboBox cmbDefDepartment;
        private Label lblDefMinBal;
        private NumericUpDown nudDefMinBalance;
        private Label lblDefSearch;
        private TextBox txtDefSearch;
        private Button btnDefApply;
        private Button btnDefExport;
        private DataGridView dgvDefaulters;
        private Label lblDefSummary;

        // Tab 2: Payment Receipts Audit
        private Panel pnlRecFilters;
        private Label lblRecFrom;
        private DateTimePicker dtpRecFrom;
        private Label lblRecTo;
        private DateTimePicker dtpRecTo;
        private Label lblRecMode;
        private ComboBox cmbRecMode;
        private Label lblRecSearch;
        private TextBox txtRecSearch;
        private Button btnRecApply;
        private Button btnRecExport;
        private DataGridView dgvReceiptsAudit;
        private Label lblRecSummary;

        // Tab 3: Policies & Blackouts
        private Panel pnlPolFilters;
        private Label lblPolCategory;
        private ComboBox cmbPolCategory;
        private Button btnPolApply;
        private Button btnPolExport;
        private Label lblPolTodayStatus;
        private DataGridView dgvPolicyReport;

        private Button btnClose;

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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();

            tabReports = new TabControl();
            tabDefaulters = new TabPage();
            tabReceiptsAudit = new TabPage();
            tabPolicySchedule = new TabPage();

            pnlDefFilters = new Panel();
            lblDefDept = new Label();
            cmbDefDepartment = new ComboBox();
            lblDefMinBal = new Label();
            nudDefMinBalance = new NumericUpDown();
            lblDefSearch = new Label();
            txtDefSearch = new TextBox();
            btnDefApply = new Button();
            btnDefExport = new Button();
            dgvDefaulters = new DataGridView();
            lblDefSummary = new Label();

            pnlRecFilters = new Panel();
            lblRecFrom = new Label();
            dtpRecFrom = new DateTimePicker();
            lblRecTo = new Label();
            dtpRecTo = new DateTimePicker();
            lblRecMode = new Label();
            cmbRecMode = new ComboBox();
            lblRecSearch = new Label();
            txtRecSearch = new TextBox();
            btnRecApply = new Button();
            btnRecExport = new Button();
            dgvReceiptsAudit = new DataGridView();
            lblRecSummary = new Label();

            pnlPolFilters = new Panel();
            lblPolCategory = new Label();
            cmbPolCategory = new ComboBox();
            btnPolApply = new Button();
            btnPolExport = new Button();
            lblPolTodayStatus = new Label();
            dgvPolicyReport = new DataGridView();

            btnClose = new Button();

            pnlHeader.SuspendLayout();
            tabReports.SuspendLayout();
            tabDefaulters.SuspendLayout();
            tabReceiptsAudit.SuspendLayout();
            tabPolicySchedule.SuspendLayout();
            pnlDefFilters.SuspendLayout();
            pnlRecFilters.SuspendLayout();
            pnlPolFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(nudDefMinBalance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dgvDefaulters)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dgvReceiptsAudit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dgvPolicyReport)).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(27, 54, 93);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1040, 62);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(16, 10);
            lblTitle.Text = "Financial, Settlement & Policy Reports";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(203, 213, 224);
            lblSubtitle.Location = new Point(18, 36);
            lblSubtitle.Text = "Custom Filtered DataGridViews with Live Totals & CSV Export (Twist C & Twist D Reporting)";

            // tabReports
            tabReports.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabReports.Controls.Add(tabDefaulters);
            tabReports.Controls.Add(tabReceiptsAudit);
            tabReports.Controls.Add(tabPolicySchedule);
            tabReports.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point);
            tabReports.Location = new Point(14, 72);
            tabReports.Name = "tabReports";
            tabReports.SelectedIndex = 0;
            tabReports.Size = new Size(1012, 514);

            // ---------------- TAB 1: DEFAULTERS ----------------
            tabDefaulters.BackColor = Color.White;
            tabDefaulters.Controls.Add(lblDefSummary);
            tabDefaulters.Controls.Add(dgvDefaulters);
            tabDefaulters.Controls.Add(pnlDefFilters);
            tabDefaulters.Text = "1. Defaulters & Unpaid Balance Ledger";

            pnlDefFilters.BackColor = Color.FromArgb(248, 250, 252);
            pnlDefFilters.BorderStyle = BorderStyle.FixedSingle;
            pnlDefFilters.Controls.Add(btnDefExport);
            pnlDefFilters.Controls.Add(btnDefApply);
            pnlDefFilters.Controls.Add(txtDefSearch);
            pnlDefFilters.Controls.Add(lblDefSearch);
            pnlDefFilters.Controls.Add(nudDefMinBalance);
            pnlDefFilters.Controls.Add(lblDefMinBal);
            pnlDefFilters.Controls.Add(cmbDefDepartment);
            pnlDefFilters.Controls.Add(lblDefDept);
            pnlDefFilters.Dock = DockStyle.Top;
            pnlDefFilters.Location = new Point(0, 0);
            pnlDefFilters.Size = new Size(1004, 54);

            lblDefDept.AutoSize = true;
            lblDefDept.Location = new Point(10, 18);
            lblDefDept.Text = "Department:";

            cmbDefDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDefDepartment.Location = new Point(88, 14);
            cmbDefDepartment.Size = new Size(175, 23);

            lblDefMinBal.AutoSize = true;
            lblDefMinBal.Location = new Point(276, 18);
            lblDefMinBal.Text = "Min Due (PKR):";

            nudDefMinBalance.DecimalPlaces = 0;
            nudDefMinBalance.Increment = 50;
            nudDefMinBalance.Location = new Point(372, 14);
            nudDefMinBalance.Maximum = 500000;
            nudDefMinBalance.Minimum = 0;
            nudDefMinBalance.Size = new Size(92, 23);
            nudDefMinBalance.Value = 1;

            lblDefSearch.AutoSize = true;
            lblDefSearch.Location = new Point(478, 18);
            lblDefSearch.Text = "RollNo / Name:";

            txtDefSearch.Location = new Point(572, 14);
            txtDefSearch.Size = new Size(165, 23);

            btnDefApply.BackColor = Color.FromArgb(27, 54, 93);
            btnDefApply.FlatStyle = FlatStyle.Flat;
            btnDefApply.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnDefApply.ForeColor = Color.White;
            btnDefApply.Location = new Point(750, 12);
            btnDefApply.Size = new Size(112, 28);
            btnDefApply.Text = "Apply Filter";
            btnDefApply.UseVisualStyleBackColor = false;
            btnDefApply.Click += btnDefApply_Click;

            btnDefExport.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnDefExport.Location = new Point(872, 12);
            btnDefExport.Size = new Size(116, 28);
            btnDefExport.Text = "Export CSV";
            btnDefExport.UseVisualStyleBackColor = true;
            btnDefExport.Click += btnDefExport_Click;

            dgvDefaulters.AllowUserToAddRows = false;
            dgvDefaulters.AllowUserToDeleteRows = false;
            dgvDefaulters.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDefaulters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDefaulters.BackgroundColor = Color.White;
            dgvDefaulters.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDefaulters.Location = new Point(8, 62);
            dgvDefaulters.ReadOnly = true;
            dgvDefaulters.RowHeadersVisible = false;
            dgvDefaulters.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDefaulters.Size = new Size(988, 382);

            lblDefSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblDefSummary.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblDefSummary.ForeColor = Color.FromArgb(185, 28, 28);
            lblDefSummary.Location = new Point(8, 452);
            lblDefSummary.Size = new Size(988, 24);
            lblDefSummary.Text = "Summary: 0 records loaded.";

            // ---------------- TAB 2: RECEIPTS AUDIT ----------------
            tabReceiptsAudit.BackColor = Color.White;
            tabReceiptsAudit.Controls.Add(lblRecSummary);
            tabReceiptsAudit.Controls.Add(dgvReceiptsAudit);
            tabReceiptsAudit.Controls.Add(pnlRecFilters);
            tabReceiptsAudit.Text = "2. Payment Receipts & Waivers Audit";

            pnlRecFilters.BackColor = Color.FromArgb(248, 250, 252);
            pnlRecFilters.BorderStyle = BorderStyle.FixedSingle;
            pnlRecFilters.Controls.Add(btnRecExport);
            pnlRecFilters.Controls.Add(btnRecApply);
            pnlRecFilters.Controls.Add(txtRecSearch);
            pnlRecFilters.Controls.Add(lblRecSearch);
            pnlRecFilters.Controls.Add(cmbRecMode);
            pnlRecFilters.Controls.Add(lblRecMode);
            pnlRecFilters.Controls.Add(dtpRecTo);
            pnlRecFilters.Controls.Add(lblRecTo);
            pnlRecFilters.Controls.Add(dtpRecFrom);
            pnlRecFilters.Controls.Add(lblRecFrom);
            pnlRecFilters.Dock = DockStyle.Top;
            pnlRecFilters.Location = new Point(0, 0);
            pnlRecFilters.Size = new Size(1004, 54);

            lblRecFrom.AutoSize = true;
            lblRecFrom.Location = new Point(10, 18);
            lblRecFrom.Text = "From:";

            dtpRecFrom.Format = DateTimePickerFormat.Short;
            dtpRecFrom.Location = new Point(52, 14);
            dtpRecFrom.Size = new Size(110, 23);

            lblRecTo.AutoSize = true;
            lblRecTo.Location = new Point(172, 18);
            lblRecTo.Text = "To:";

            dtpRecTo.Format = DateTimePickerFormat.Short;
            dtpRecTo.Location = new Point(198, 14);
            dtpRecTo.Size = new Size(110, 23);

            lblRecMode.AutoSize = true;
            lblRecMode.Location = new Point(318, 18);
            lblRecMode.Text = "Mode:";

            cmbRecMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecMode.Location = new Point(362, 14);
            cmbRecMode.Size = new Size(125, 23);

            lblRecSearch.AutoSize = true;
            lblRecSearch.Location = new Point(498, 18);
            lblRecSearch.Text = "Receipt / RollNo:";

            txtRecSearch.Location = new Point(602, 14);
            txtRecSearch.Size = new Size(140, 23);

            btnRecApply.BackColor = Color.FromArgb(27, 54, 93);
            btnRecApply.FlatStyle = FlatStyle.Flat;
            btnRecApply.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnRecApply.ForeColor = Color.White;
            btnRecApply.Location = new Point(754, 12);
            btnRecApply.Size = new Size(110, 28);
            btnRecApply.Text = "Apply Filter";
            btnRecApply.UseVisualStyleBackColor = false;
            btnRecApply.Click += btnRecApply_Click;

            btnRecExport.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnRecExport.Location = new Point(874, 12);
            btnRecExport.Size = new Size(114, 28);
            btnRecExport.Text = "Export CSV";
            btnRecExport.UseVisualStyleBackColor = true;
            btnRecExport.Click += btnRecExport_Click;

            dgvReceiptsAudit.AllowUserToAddRows = false;
            dgvReceiptsAudit.AllowUserToDeleteRows = false;
            dgvReceiptsAudit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReceiptsAudit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReceiptsAudit.BackgroundColor = Color.White;
            dgvReceiptsAudit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceiptsAudit.Location = new Point(8, 62);
            dgvReceiptsAudit.ReadOnly = true;
            dgvReceiptsAudit.RowHeadersVisible = false;
            dgvReceiptsAudit.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceiptsAudit.Size = new Size(988, 382);

            lblRecSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblRecSummary.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblRecSummary.ForeColor = Color.FromArgb(22, 101, 52);
            lblRecSummary.Location = new Point(8, 452);
            lblRecSummary.Size = new Size(988, 24);
            lblRecSummary.Text = "Summary: 0 receipts loaded.";

            // ---------------- TAB 3: POLICIES & BLACKOUTS ----------------
            tabPolicySchedule.BackColor = Color.White;
            tabPolicySchedule.Controls.Add(dgvPolicyReport);
            tabPolicySchedule.Controls.Add(pnlPolFilters);
            tabPolicySchedule.Text = "3. Active Policies & Blackout Schedule";

            pnlPolFilters.BackColor = Color.FromArgb(248, 250, 252);
            pnlPolFilters.BorderStyle = BorderStyle.FixedSingle;
            pnlPolFilters.Controls.Add(lblPolTodayStatus);
            pnlPolFilters.Controls.Add(btnPolExport);
            pnlPolFilters.Controls.Add(btnPolApply);
            pnlPolFilters.Controls.Add(cmbPolCategory);
            pnlPolFilters.Controls.Add(lblPolCategory);
            pnlPolFilters.Dock = DockStyle.Top;
            pnlPolFilters.Location = new Point(0, 0);
            pnlPolFilters.Size = new Size(1004, 54);

            lblPolCategory.AutoSize = true;
            lblPolCategory.Location = new Point(12, 18);
            lblPolCategory.Text = "Policy Category:";

            cmbPolCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPolCategory.Location = new Point(116, 14);
            cmbPolCategory.Size = new Size(165, 23);

            btnPolApply.BackColor = Color.FromArgb(27, 54, 93);
            btnPolApply.FlatStyle = FlatStyle.Flat;
            btnPolApply.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnPolApply.ForeColor = Color.White;
            btnPolApply.Location = new Point(292, 12);
            btnPolApply.Size = new Size(105, 28);
            btnPolApply.Text = "Refresh";
            btnPolApply.UseVisualStyleBackColor = false;
            btnPolApply.Click += btnPolApply_Click;

            btnPolExport.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnPolExport.Location = new Point(406, 12);
            btnPolExport.Size = new Size(110, 28);
            btnPolExport.Text = "Export CSV";
            btnPolExport.UseVisualStyleBackColor = true;
            btnPolExport.Click += btnPolExport_Click;

            lblPolTodayStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPolTodayStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblPolTodayStatus.ForeColor = Color.FromArgb(22, 101, 52);
            lblPolTodayStatus.Location = new Point(536, 16);
            lblPolTodayStatus.Size = new Size(452, 22);
            lblPolTodayStatus.TextAlign = ContentAlignment.MiddleRight;
            lblPolTodayStatus.Text = "Today's Borrowing Status: OPEN";

            dgvPolicyReport.AllowUserToAddRows = false;
            dgvPolicyReport.AllowUserToDeleteRows = false;
            dgvPolicyReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPolicyReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPolicyReport.BackgroundColor = Color.White;
            dgvPolicyReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPolicyReport.Location = new Point(8, 62);
            dgvPolicyReport.ReadOnly = true;
            dgvPolicyReport.RowHeadersVisible = false;
            dgvPolicyReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPolicyReport.Size = new Size(988, 412);

            // btnClose
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnClose.Location = new Point(916, 594);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 32);
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;

            // FormFinancialReports
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1040, 636);
            Controls.Add(btnClose);
            Controls.Add(tabReports);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(960, 580);
            Name = "FormFinancialReports";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Financial & Policy Reports — LabClear Desk";
            Load += FormFinancialReports_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabReports.ResumeLayout(false);
            tabDefaulters.ResumeLayout(false);
            tabReceiptsAudit.ResumeLayout(false);
            tabPolicySchedule.ResumeLayout(false);
            pnlDefFilters.ResumeLayout(false);
            pnlDefFilters.PerformLayout();
            pnlRecFilters.ResumeLayout(false);
            pnlRecFilters.PerformLayout();
            pnlPolFilters.ResumeLayout(false);
            pnlPolFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(nudDefMinBalance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dgvDefaulters)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dgvReceiptsAudit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dgvPolicyReport)).EndInit();
            ResumeLayout(false);
        }
    }
}
