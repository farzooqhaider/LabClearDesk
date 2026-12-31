using System.Drawing;
using System.Windows.Forms;

namespace LabClearDesk.App.SecurityAndTwists
{
    partial class FormPolicyConfig
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopBanner;
        private Label lblTitle;
        private Label lblBlackoutStatus;
        private Label lblRoleAccessBanner;
        private TabControl tabPolicies;
        private TabPage tabThresholds;
        private TabPage tabBlackouts;

        // Thresholds Tab controls
        private DataGridView dgvThresholds;
        private GroupBox grpEditThreshold;
        private Label lblKeyCaption;
        private TextBox txtThresholdKey;
        private Label lblTypeCaption;
        private TextBox txtThresholdType;
        private Label lblValueCaption;
        private TextBox txtThresholdValue;
        private Label lblDescCaption;
        private TextBox txtThresholdDesc;
        private Button btnSaveThreshold;
        private Button btnResetThreshold;
        private Label lblThresholdFeedback;

        // Blackouts Tab controls
        private DataGridView dgvBlackouts;
        private GroupBox grpAddBlackout;
        private Label lblBlkKey;
        private TextBox txtBlackoutKey;
        private Label lblBlkTitle;
        private TextBox txtBlackoutTitle;
        private Label lblBlkStart;
        private DateTimePicker dtpBlackoutStart;
        private Label lblBlkEnd;
        private DateTimePicker dtpBlackoutEnd;
        private Label lblBlkDesc;
        private TextBox txtBlackoutDesc;
        private Button btnAddBlackout;
        private Button btnToggleBlackout;
        private Button btnDeleteBlackout;
        private Label lblBlackoutFeedback;

        private Button btnRefreshAll;
        private Button btnClose;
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
            pnlTopBanner = new Panel();
            lblTitle = new Label();
            lblBlackoutStatus = new Label();
            lblRoleAccessBanner = new Label();
            tabPolicies = new TabControl();
            tabThresholds = new TabPage();
            tabBlackouts = new TabPage();

            dgvThresholds = new DataGridView();
            grpEditThreshold = new GroupBox();
            lblKeyCaption = new Label();
            txtThresholdKey = new TextBox();
            lblTypeCaption = new Label();
            txtThresholdType = new TextBox();
            lblValueCaption = new Label();
            txtThresholdValue = new TextBox();
            lblDescCaption = new Label();
            txtThresholdDesc = new TextBox();
            btnSaveThreshold = new Button();
            btnResetThreshold = new Button();
            lblThresholdFeedback = new Label();

            dgvBlackouts = new DataGridView();
            grpAddBlackout = new GroupBox();
            lblBlkKey = new Label();
            txtBlackoutKey = new TextBox();
            lblBlkTitle = new Label();
            txtBlackoutTitle = new TextBox();
            lblBlkStart = new Label();
            dtpBlackoutStart = new DateTimePicker();
            lblBlkEnd = new Label();
            dtpBlackoutEnd = new DateTimePicker();
            lblBlkDesc = new Label();
            txtBlackoutDesc = new TextBox();
            btnAddBlackout = new Button();
            btnToggleBlackout = new Button();
            btnDeleteBlackout = new Button();
            lblBlackoutFeedback = new Label();

            btnRefreshAll = new Button();
            btnClose = new Button();
            errorProvider = new ErrorProvider(components);

            pnlTopBanner.SuspendLayout();
            tabPolicies.SuspendLayout();
            tabThresholds.SuspendLayout();
            tabBlackouts.SuspendLayout();
            grpEditThreshold.SuspendLayout();
            grpAddBlackout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvThresholds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dgvBlackouts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(errorProvider)).BeginInit();
            SuspendLayout();

            // pnlTopBanner
            pnlTopBanner.BackColor = Color.FromArgb(27, 54, 93);
            pnlTopBanner.Controls.Add(lblBlackoutStatus);
            pnlTopBanner.Controls.Add(lblTitle);
            pnlTopBanner.Dock = DockStyle.Top;
            pnlTopBanner.Location = new Point(0, 0);
            pnlTopBanner.Name = "pnlTopBanner";
            pnlTopBanner.Size = new Size(924, 62);
            pnlTopBanner.TabIndex = 0;

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(16, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(430, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Policy & Blackout Rules Manager (Twist D)";

            // lblBlackoutStatus
            lblBlackoutStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBlackoutStatus.AutoSize = false;
            lblBlackoutStatus.BackColor = Color.FromArgb(30, 120, 70);
            lblBlackoutStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblBlackoutStatus.ForeColor = Color.White;
            lblBlackoutStatus.Location = new Point(560, 14);
            lblBlackoutStatus.Name = "lblBlackoutStatus";
            lblBlackoutStatus.Padding = new Padding(8, 0, 8, 0);
            lblBlackoutStatus.Size = new Size(348, 34);
            lblBlackoutStatus.TabIndex = 1;
            lblBlackoutStatus.Text = "Today's Borrowing Status: OPEN (No Active Blackout)";
            lblBlackoutStatus.TextAlign = ContentAlignment.MiddleCenter;

            // lblRoleAccessBanner
            lblRoleAccessBanner.BackColor = Color.FromArgb(255, 244, 214);
            lblRoleAccessBanner.BorderStyle = BorderStyle.FixedSingle;
            lblRoleAccessBanner.Dock = DockStyle.Top;
            lblRoleAccessBanner.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblRoleAccessBanner.ForeColor = Color.FromArgb(140, 80, 0);
            lblRoleAccessBanner.Location = new Point(0, 62);
            lblRoleAccessBanner.Name = "lblRoleAccessBanner";
            lblRoleAccessBanner.Padding = new Padding(16, 6, 16, 6);
            lblRoleAccessBanner.Size = new Size(924, 30);
            lblRoleAccessBanner.TabIndex = 1;
            lblRoleAccessBanner.Text = "View-Only Mode: Only Admin accounts can modify database-driven thresholds or blackout schedules.";
            lblRoleAccessBanner.Visible = false;

            // tabPolicies
            tabPolicies.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabPolicies.Controls.Add(tabThresholds);
            tabPolicies.Controls.Add(tabBlackouts);
            tabPolicies.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            tabPolicies.Location = new Point(14, 100);
            tabPolicies.Name = "tabPolicies";
            tabPolicies.SelectedIndex = 0;
            tabPolicies.Size = new Size(896, 464);
            tabPolicies.TabIndex = 2;

            // tabThresholds
            tabThresholds.BackColor = Color.White;
            tabThresholds.Controls.Add(lblThresholdFeedback);
            tabThresholds.Controls.Add(grpEditThreshold);
            tabThresholds.Controls.Add(dgvThresholds);
            tabThresholds.Location = new Point(4, 26);
            tabThresholds.Name = "tabThresholds";
            tabThresholds.Padding = new Padding(8);
            tabThresholds.Size = new Size(888, 434);
            tabThresholds.TabIndex = 0;
            tabThresholds.Text = "Business Thresholds (Zero Hardcoded Constants)";

            // dgvThresholds
            dgvThresholds.AllowUserToAddRows = false;
            dgvThresholds.AllowUserToDeleteRows = false;
            dgvThresholds.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvThresholds.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThresholds.BackgroundColor = Color.White;
            dgvThresholds.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThresholds.Location = new Point(10, 10);
            dgvThresholds.MultiSelect = false;
            dgvThresholds.Name = "dgvThresholds";
            dgvThresholds.ReadOnly = true;
            dgvThresholds.RowHeadersVisible = false;
            dgvThresholds.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThresholds.Size = new Size(868, 224);
            dgvThresholds.TabIndex = 0;
            dgvThresholds.SelectionChanged += dgvThresholds_SelectionChanged;

            // grpEditThreshold
            grpEditThreshold.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpEditThreshold.Controls.Add(btnResetThreshold);
            grpEditThreshold.Controls.Add(btnSaveThreshold);
            grpEditThreshold.Controls.Add(txtThresholdDesc);
            grpEditThreshold.Controls.Add(lblDescCaption);
            grpEditThreshold.Controls.Add(txtThresholdValue);
            grpEditThreshold.Controls.Add(lblValueCaption);
            grpEditThreshold.Controls.Add(txtThresholdType);
            grpEditThreshold.Controls.Add(lblTypeCaption);
            grpEditThreshold.Controls.Add(txtThresholdKey);
            grpEditThreshold.Controls.Add(lblKeyCaption);
            grpEditThreshold.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            grpEditThreshold.Location = new Point(10, 242);
            grpEditThreshold.Name = "grpEditThreshold";
            grpEditThreshold.Size = new Size(868, 150);
            grpEditThreshold.TabIndex = 1;
            grpEditThreshold.TabStop = false;
            grpEditThreshold.Text = "Edit Selected Threshold Policy";

            // lblKeyCaption
            lblKeyCaption.AutoSize = true;
            lblKeyCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblKeyCaption.Location = new Point(14, 28);
            lblKeyCaption.Name = "lblKeyCaption";
            lblKeyCaption.Size = new Size(65, 15);
            lblKeyCaption.Text = "Policy Key:";

            // txtThresholdKey
            txtThresholdKey.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            txtThresholdKey.Location = new Point(14, 46);
            txtThresholdKey.Name = "txtThresholdKey";
            txtThresholdKey.ReadOnly = true;
            txtThresholdKey.Size = new Size(220, 24);
            txtThresholdKey.TabIndex = 0;

            // lblTypeCaption
            lblTypeCaption.AutoSize = true;
            lblTypeCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblTypeCaption.Location = new Point(250, 28);
            lblTypeCaption.Name = "lblTypeCaption";
            lblTypeCaption.Size = new Size(63, 15);
            lblTypeCaption.Text = "Data Type:";

            // txtThresholdType
            txtThresholdType.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtThresholdType.Location = new Point(250, 46);
            txtThresholdType.Name = "txtThresholdType";
            txtThresholdType.ReadOnly = true;
            txtThresholdType.Size = new Size(110, 24);
            txtThresholdType.TabIndex = 1;

            // lblValueCaption
            lblValueCaption.AutoSize = true;
            lblValueCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblValueCaption.Location = new Point(378, 28);
            lblValueCaption.Name = "lblValueCaption";
            lblValueCaption.Size = new Size(106, 15);
            lblValueCaption.Text = "Numeric Value:";

            // txtThresholdValue
            txtThresholdValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtThresholdValue.Location = new Point(378, 46);
            txtThresholdValue.MaxLength = 40;
            txtThresholdValue.Name = "txtThresholdValue";
            txtThresholdValue.Size = new Size(180, 24);
            txtThresholdValue.TabIndex = 2;

            // lblDescCaption
            lblDescCaption.AutoSize = true;
            lblDescCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblDescCaption.Location = new Point(14, 82);
            lblDescCaption.Name = "lblDescCaption";
            lblDescCaption.Size = new Size(110, 15);
            lblDescCaption.Text = "Policy Description:";

            // txtThresholdDesc
            txtThresholdDesc.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtThresholdDesc.Location = new Point(14, 100);
            txtThresholdDesc.MaxLength = 300;
            txtThresholdDesc.Name = "txtThresholdDesc";
            txtThresholdDesc.Size = new Size(544, 24);
            txtThresholdDesc.TabIndex = 3;

            // btnSaveThreshold
            btnSaveThreshold.BackColor = Color.FromArgb(27, 54, 93);
            btnSaveThreshold.FlatStyle = FlatStyle.Flat;
            btnSaveThreshold.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnSaveThreshold.ForeColor = Color.White;
            btnSaveThreshold.Location = new Point(588, 44);
            btnSaveThreshold.Name = "btnSaveThreshold";
            btnSaveThreshold.Size = new Size(262, 34);
            btnSaveThreshold.TabIndex = 4;
            btnSaveThreshold.Text = "Save Threshold to PolicyConfig";
            btnSaveThreshold.UseVisualStyleBackColor = false;
            btnSaveThreshold.Click += btnSaveThreshold_Click;

            // btnResetThreshold
            btnResetThreshold.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnResetThreshold.Location = new Point(588, 92);
            btnResetThreshold.Name = "btnResetThreshold";
            btnResetThreshold.Size = new Size(262, 32);
            btnResetThreshold.TabIndex = 5;
            btnResetThreshold.Text = "Discard Unsaved Edit";
            btnResetThreshold.UseVisualStyleBackColor = true;
            btnResetThreshold.Click += btnResetThreshold_Click;

            // lblThresholdFeedback
            lblThresholdFeedback.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblThresholdFeedback.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblThresholdFeedback.ForeColor = Color.FromArgb(22, 101, 52);
            lblThresholdFeedback.Location = new Point(10, 400);
            lblThresholdFeedback.Name = "lblThresholdFeedback";
            lblThresholdFeedback.Size = new Size(868, 24);
            lblThresholdFeedback.TabIndex = 2;
            lblThresholdFeedback.Text = "Ready — Changes saved here take effect immediately on Issuance, Inspection, and Settlement desks.";

            // tabBlackouts
            tabBlackouts.BackColor = Color.White;
            tabBlackouts.Controls.Add(lblBlackoutFeedback);
            tabBlackouts.Controls.Add(btnDeleteBlackout);
            tabBlackouts.Controls.Add(btnToggleBlackout);
            tabBlackouts.Controls.Add(grpAddBlackout);
            tabBlackouts.Controls.Add(dgvBlackouts);
            tabBlackouts.Location = new Point(4, 26);
            tabBlackouts.Name = "tabBlackouts";
            tabBlackouts.Padding = new Padding(8);
            tabBlackouts.Size = new Size(888, 434);
            tabBlackouts.TabIndex = 1;
            tabBlackouts.Text = "Blackout Date Windows (Borrowing Freeze)";

            // dgvBlackouts
            dgvBlackouts.AllowUserToAddRows = false;
            dgvBlackouts.AllowUserToDeleteRows = false;
            dgvBlackouts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBlackouts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBlackouts.BackgroundColor = Color.White;
            dgvBlackouts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBlackouts.Location = new Point(10, 10);
            dgvBlackouts.MultiSelect = false;
            dgvBlackouts.Name = "dgvBlackouts";
            dgvBlackouts.ReadOnly = true;
            dgvBlackouts.RowHeadersVisible = false;
            dgvBlackouts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBlackouts.Size = new Size(868, 186);
            dgvBlackouts.TabIndex = 0;

            // btnToggleBlackout
            btnToggleBlackout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnToggleBlackout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnToggleBlackout.Location = new Point(10, 204);
            btnToggleBlackout.Name = "btnToggleBlackout";
            btnToggleBlackout.Size = new Size(210, 30);
            btnToggleBlackout.TabIndex = 1;
            btnToggleBlackout.Text = "Toggle Selected Active / Inactive";
            btnToggleBlackout.UseVisualStyleBackColor = true;
            btnToggleBlackout.Click += btnToggleBlackout_Click;

            // btnDeleteBlackout
            btnDeleteBlackout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteBlackout.BackColor = Color.FromArgb(180, 40, 40);
            btnDeleteBlackout.FlatStyle = FlatStyle.Flat;
            btnDeleteBlackout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnDeleteBlackout.ForeColor = Color.White;
            btnDeleteBlackout.Location = new Point(230, 204);
            btnDeleteBlackout.Name = "btnDeleteBlackout";
            btnDeleteBlackout.Size = new Size(190, 30);
            btnDeleteBlackout.TabIndex = 2;
            btnDeleteBlackout.Text = "Delete Selected Window";
            btnDeleteBlackout.UseVisualStyleBackColor = false;
            btnDeleteBlackout.Click += btnDeleteBlackout_Click;

            // grpAddBlackout
            grpAddBlackout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpAddBlackout.Controls.Add(btnAddBlackout);
            grpAddBlackout.Controls.Add(txtBlackoutDesc);
            grpAddBlackout.Controls.Add(lblBlkDesc);
            grpAddBlackout.Controls.Add(dtpBlackoutEnd);
            grpAddBlackout.Controls.Add(lblBlkEnd);
            grpAddBlackout.Controls.Add(dtpBlackoutStart);
            grpAddBlackout.Controls.Add(lblBlkStart);
            grpAddBlackout.Controls.Add(txtBlackoutTitle);
            grpAddBlackout.Controls.Add(lblBlkTitle);
            grpAddBlackout.Controls.Add(txtBlackoutKey);
            grpAddBlackout.Controls.Add(lblBlkKey);
            grpAddBlackout.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            grpAddBlackout.Location = new Point(10, 242);
            grpAddBlackout.Name = "grpAddBlackout";
            grpAddBlackout.Size = new Size(868, 152);
            grpAddBlackout.TabIndex = 3;
            grpAddBlackout.TabStop = false;
            grpAddBlackout.Text = "Schedule New Blackout Date Window";

            // lblBlkKey
            lblBlkKey.AutoSize = true;
            lblBlkKey.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblBlkKey.Location = new Point(14, 26);
            lblBlkKey.Name = "lblBlkKey";
            lblBlkKey.Size = new Size(138, 15);
            lblBlkKey.Text = "Rule Key (e.g., VIVA_DAY):";

            // txtBlackoutKey
            txtBlackoutKey.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtBlackoutKey.Location = new Point(14, 44);
            txtBlackoutKey.MaxLength = 45;
            txtBlackoutKey.Name = "txtBlackoutKey";
            txtBlackoutKey.Size = new Size(190, 24);
            txtBlackoutKey.TabIndex = 0;

            // lblBlkTitle
            lblBlkTitle.AutoSize = true;
            lblBlkTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblBlkTitle.Location = new Point(218, 26);
            lblBlkTitle.Name = "lblBlkTitle";
            lblBlkTitle.Size = new Size(125, 15);
            lblBlkTitle.Text = "Blackout Reason Title:";

            // txtBlackoutTitle
            txtBlackoutTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtBlackoutTitle.Location = new Point(218, 44);
            txtBlackoutTitle.MaxLength = 100;
            txtBlackoutTitle.Name = "txtBlackoutTitle";
            txtBlackoutTitle.Size = new Size(260, 24);
            txtBlackoutTitle.TabIndex = 1;

            // lblBlkStart
            lblBlkStart.AutoSize = true;
            lblBlkStart.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblBlkStart.Location = new Point(494, 26);
            lblBlkStart.Name = "lblBlkStart";
            lblBlkStart.Size = new Size(65, 15);
            lblBlkStart.Text = "Start Date:";

            // dtpBlackoutStart
            dtpBlackoutStart.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dtpBlackoutStart.Format = DateTimePickerFormat.Short;
            dtpBlackoutStart.Location = new Point(494, 44);
            dtpBlackoutStart.Name = "dtpBlackoutStart";
            dtpBlackoutStart.Size = new Size(165, 24);
            dtpBlackoutStart.TabIndex = 2;

            // lblBlkEnd
            lblBlkEnd.AutoSize = true;
            lblBlkEnd.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblBlkEnd.Location = new Point(675, 26);
            lblBlkEnd.Name = "lblBlkEnd";
            lblBlkEnd.Size = new Size(60, 15);
            lblBlkEnd.Text = "End Date:";

            // dtpBlackoutEnd
            dtpBlackoutEnd.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dtpBlackoutEnd.Format = DateTimePickerFormat.Short;
            dtpBlackoutEnd.Location = new Point(675, 44);
            dtpBlackoutEnd.Name = "dtpBlackoutEnd";
            dtpBlackoutEnd.Size = new Size(175, 24);
            dtpBlackoutEnd.TabIndex = 3;

            // lblBlkDesc
            lblBlkDesc.AutoSize = true;
            lblBlkDesc.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblBlkDesc.Location = new Point(14, 80);
            lblBlkDesc.Name = "lblBlkDesc";
            lblBlkDesc.Size = new Size(110, 15);
            lblBlkDesc.Text = "Detailed Notes:";

            // txtBlackoutDesc
            txtBlackoutDesc.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtBlackoutDesc.Location = new Point(14, 98);
            txtBlackoutDesc.MaxLength = 300;
            txtBlackoutDesc.Name = "txtBlackoutDesc";
            txtBlackoutDesc.Size = new Size(645, 24);
            txtBlackoutDesc.TabIndex = 4;

            // btnAddBlackout
            btnAddBlackout.BackColor = Color.FromArgb(27, 54, 93);
            btnAddBlackout.FlatStyle = FlatStyle.Flat;
            btnAddBlackout.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddBlackout.ForeColor = Color.White;
            btnAddBlackout.Location = new Point(675, 92);
            btnAddBlackout.Name = "btnAddBlackout";
            btnAddBlackout.Size = new Size(175, 34);
            btnAddBlackout.TabIndex = 5;
            btnAddBlackout.Text = "+ Add Blackout Window";
            btnAddBlackout.UseVisualStyleBackColor = false;
            btnAddBlackout.Click += btnAddBlackout_Click;

            // lblBlackoutFeedback
            lblBlackoutFeedback.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblBlackoutFeedback.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblBlackoutFeedback.ForeColor = Color.FromArgb(22, 101, 52);
            lblBlackoutFeedback.Location = new Point(10, 400);
            lblBlackoutFeedback.Name = "lblBlackoutFeedback";
            lblBlackoutFeedback.Size = new Size(868, 24);
            lblBlackoutFeedback.TabIndex = 4;
            lblBlackoutFeedback.Text = "Tip: Add an active blackout window covering today's date to verify live blocking on the Issuance Desk.";

            // btnRefreshAll
            btnRefreshAll.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefreshAll.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnRefreshAll.Location = new Point(14, 574);
            btnRefreshAll.Name = "btnRefreshAll";
            btnRefreshAll.Size = new Size(150, 32);
            btnRefreshAll.TabIndex = 3;
            btnRefreshAll.Text = "Reload from Database";
            btnRefreshAll.UseVisualStyleBackColor = true;
            btnRefreshAll.Click += btnRefreshAll_Click;

            // btnClose
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnClose.Location = new Point(800, 574);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 32);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;

            // errorProvider
            errorProvider.ContainerControl = this;

            // FormPolicyConfig
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(924, 618);
            Controls.Add(btnClose);
            Controls.Add(btnRefreshAll);
            Controls.Add(tabPolicies);
            Controls.Add(lblRoleAccessBanner);
            Controls.Add(pnlTopBanner);
            MinimumSize = new Size(860, 580);
            Name = "FormPolicyConfig";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Policy & Blackout Rules Manager — LabClear Desk";
            Load += FormPolicyConfig_Load;

            pnlTopBanner.ResumeLayout(false);
            pnlTopBanner.PerformLayout();
            tabPolicies.ResumeLayout(false);
            tabThresholds.ResumeLayout(false);
            tabBlackouts.ResumeLayout(false);
            grpEditThreshold.ResumeLayout(false);
            grpEditThreshold.PerformLayout();
            grpAddBlackout.ResumeLayout(false);
            grpAddBlackout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvThresholds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dgvBlackouts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(errorProvider)).EndInit();
            ResumeLayout(false);
        }
    }
}
