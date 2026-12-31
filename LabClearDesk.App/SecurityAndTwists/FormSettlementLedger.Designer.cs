using System.Drawing;
using System.Windows.Forms;

namespace LabClearDesk.App.SecurityAndTwists
{
    partial class FormSettlementLedger
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;

        private Panel pnlLookup;
        private Label lblRollNoPrompt;
        private TextBox txtRollNo;
        private Button btnLookup;
        private Label lblStudentInfo;

        private Panel pnlCards;
        private Panel cardAssessed;
        private Label lblCardAssessedTitle;
        private Label lblCardAssessedValue;
        private Panel cardSettled;
        private Label lblCardSettledTitle;
        private Label lblCardSettledValue;
        private Panel cardNetDue;
        private Label lblCardNetDueTitle;
        private Label lblCardNetDueValue;
        private Panel cardCredit;
        private Label lblCardCreditTitle;
        private Label lblCardCreditValue;

        private SplitContainer splitGrids;
        private Label lblPenaltiesHeader;
        private DataGridView dgvPenalties;
        private Label lblPaymentsHeader;
        private DataGridView dgvPayments;
        private Button btnViewReceipt;

        private GroupBox grpSettlementEntry;
        private Label lblTargetPenaltyCaption;
        private TextBox txtTargetPenalty;
        private CheckBox chkAccountWide;
        private Label lblAmountCaption;
        private TextBox txtPaymentAmount;
        private Button btnFillExactDue;
        private Label lblModeCaption;
        private ComboBox cmbPaymentMode;
        private Label lblWaiverPolicyInfo;
        private Label lblRemarksCaption;
        private TextBox txtRemarks;
        private Button btnRecordPayment;
        private Button btnResetEntry;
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
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();

            pnlLookup = new Panel();
            lblRollNoPrompt = new Label();
            txtRollNo = new TextBox();
            btnLookup = new Button();
            lblStudentInfo = new Label();

            pnlCards = new Panel();
            cardAssessed = new Panel();
            lblCardAssessedTitle = new Label();
            lblCardAssessedValue = new Label();
            cardSettled = new Panel();
            lblCardSettledTitle = new Label();
            lblCardSettledValue = new Label();
            cardNetDue = new Panel();
            lblCardNetDueTitle = new Label();
            lblCardNetDueValue = new Label();
            cardCredit = new Panel();
            lblCardCreditTitle = new Label();
            lblCardCreditValue = new Label();

            splitGrids = new SplitContainer();
            lblPenaltiesHeader = new Label();
            dgvPenalties = new DataGridView();
            lblPaymentsHeader = new Label();
            dgvPayments = new DataGridView();
            btnViewReceipt = new Button();

            grpSettlementEntry = new GroupBox();
            lblTargetPenaltyCaption = new Label();
            txtTargetPenalty = new TextBox();
            chkAccountWide = new CheckBox();
            lblAmountCaption = new Label();
            txtPaymentAmount = new TextBox();
            btnFillExactDue = new Button();
            lblModeCaption = new Label();
            cmbPaymentMode = new ComboBox();
            lblWaiverPolicyInfo = new Label();
            lblRemarksCaption = new Label();
            txtRemarks = new TextBox();
            btnRecordPayment = new Button();
            btnResetEntry = new Button();
            btnClose = new Button();
            errorProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlLookup.SuspendLayout();
            pnlCards.SuspendLayout();
            cardAssessed.SuspendLayout();
            cardSettled.SuspendLayout();
            cardNetDue.SuspendLayout();
            cardCredit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(splitGrids)).BeginInit();
            splitGrids.Panel1.SuspendLayout();
            splitGrids.Panel2.SuspendLayout();
            splitGrids.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvPenalties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dgvPayments)).BeginInit();
            grpSettlementEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(errorProvider)).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(27, 54, 93);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1040, 62);
            pnlHeader.TabIndex = 0;

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(16, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Text = "Split & Partial Fine Settlement Ledger (Twist C)";

            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(203, 213, 224);
            lblHeaderSubtitle.Location = new Point(18, 36);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Text = "Child Payment Ledger • Partial Installments • Credit Balances • Role-Gated WaiverCredits";

            // pnlLookup
            pnlLookup.BackColor = Color.White;
            pnlLookup.BorderStyle = BorderStyle.FixedSingle;
            pnlLookup.Dock = DockStyle.Top;
            pnlLookup.Controls.Add(lblStudentInfo);
            pnlLookup.Controls.Add(btnLookup);
            pnlLookup.Controls.Add(txtRollNo);
            pnlLookup.Controls.Add(lblRollNoPrompt);
            pnlLookup.Location = new Point(0, 62);
            pnlLookup.Name = "pnlLookup";
            pnlLookup.Size = new Size(1040, 48);
            pnlLookup.TabIndex = 1;

            lblRollNoPrompt.AutoSize = true;
            lblRollNoPrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblRollNoPrompt.Location = new Point(16, 14);
            lblRollNoPrompt.Name = "lblRollNoPrompt";
            lblRollNoPrompt.Text = "Student Roll No:";

            txtRollNo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtRollNo.Location = new Point(132, 10);
            txtRollNo.MaxLength = 20;
            txtRollNo.Name = "txtRollNo";
            txtRollNo.PlaceholderText = "e.g., 23-CS-03";
            txtRollNo.Size = new Size(150, 25);
            txtRollNo.TabIndex = 0;
            txtRollNo.KeyDown += txtRollNo_KeyDown;

            btnLookup.BackColor = Color.FromArgb(44, 82, 130);
            btnLookup.FlatStyle = FlatStyle.Flat;
            btnLookup.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnLookup.ForeColor = Color.White;
            btnLookup.Location = new Point(290, 9);
            btnLookup.Name = "btnLookup";
            btnLookup.Size = new Size(120, 28);
            btnLookup.TabIndex = 1;
            btnLookup.Text = "Load Ledger";
            btnLookup.UseVisualStyleBackColor = false;
            btnLookup.Click += btnLookup_Click;

            lblStudentInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStudentInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblStudentInfo.ForeColor = Color.FromArgb(27, 54, 93);
            lblStudentInfo.Location = new Point(426, 13);
            lblStudentInfo.Name = "lblStudentInfo";
            lblStudentInfo.Size = new Size(598, 22);
            lblStudentInfo.Text = "Enter a student Roll No (try 23-CS-03, 23-CS-05, or 23-CS-06) to inspect fines and record settlements.";

            // pnlCards
            pnlCards.BackColor = Color.FromArgb(245, 247, 250);
            pnlCards.Controls.Add(cardCredit);
            pnlCards.Controls.Add(cardNetDue);
            pnlCards.Controls.Add(cardSettled);
            pnlCards.Controls.Add(cardAssessed);
            pnlCards.Dock = DockStyle.Top;
            pnlCards.Location = new Point(0, 110);
            pnlCards.Name = "pnlCards";
            pnlCards.Size = new Size(1040, 76);
            pnlCards.TabIndex = 2;

            // Card 1: Total Assessed
            cardAssessed.BackColor = Color.White;
            cardAssessed.BorderStyle = BorderStyle.FixedSingle;
            cardAssessed.Controls.Add(lblCardAssessedValue);
            cardAssessed.Controls.Add(lblCardAssessedTitle);
            cardAssessed.Location = new Point(14, 8);
            cardAssessed.Name = "cardAssessed";
            cardAssessed.Size = new Size(242, 60);

            lblCardAssessedTitle.AutoSize = true;
            lblCardAssessedTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblCardAssessedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardAssessedTitle.Location = new Point(10, 7);
            lblCardAssessedTitle.Text = "TOTAL ASSESSED FINES";

            lblCardAssessedValue.AutoSize = true;
            lblCardAssessedValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblCardAssessedValue.ForeColor = Color.FromArgb(27, 54, 93);
            lblCardAssessedValue.Location = new Point(10, 26);
            lblCardAssessedValue.Text = "0.00 PKR";

            // Card 2: Total Settled
            cardSettled.BackColor = Color.White;
            cardSettled.BorderStyle = BorderStyle.FixedSingle;
            cardSettled.Controls.Add(lblCardSettledValue);
            cardSettled.Controls.Add(lblCardSettledTitle);
            cardSettled.Location = new Point(270, 8);
            cardSettled.Name = "cardSettled";
            cardSettled.Size = new Size(242, 60);

            lblCardSettledTitle.AutoSize = true;
            lblCardSettledTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblCardSettledTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardSettledTitle.Location = new Point(10, 7);
            lblCardSettledTitle.Text = "TOTAL SETTLED / WAIVED";

            lblCardSettledValue.AutoSize = true;
            lblCardSettledValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblCardSettledValue.ForeColor = Color.FromArgb(22, 101, 52);
            lblCardSettledValue.Location = new Point(10, 26);
            lblCardSettledValue.Text = "0.00 PKR";

            // Card 3: Net Balance Due
            cardNetDue.BackColor = Color.White;
            cardNetDue.BorderStyle = BorderStyle.FixedSingle;
            cardNetDue.Controls.Add(lblCardNetDueValue);
            cardNetDue.Controls.Add(lblCardNetDueTitle);
            cardNetDue.Location = new Point(526, 8);
            cardNetDue.Name = "cardNetDue";
            cardNetDue.Size = new Size(242, 60);

            lblCardNetDueTitle.AutoSize = true;
            lblCardNetDueTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblCardNetDueTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardNetDueTitle.Location = new Point(10, 7);
            lblCardNetDueTitle.Text = "NET BALANCE DUE";

            lblCardNetDueValue.AutoSize = true;
            lblCardNetDueValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblCardNetDueValue.ForeColor = Color.FromArgb(185, 28, 28);
            lblCardNetDueValue.Location = new Point(10, 26);
            lblCardNetDueValue.Text = "0.00 PKR";

            // Card 4: Credit Balance
            cardCredit.BackColor = Color.White;
            cardCredit.BorderStyle = BorderStyle.FixedSingle;
            cardCredit.Controls.Add(lblCardCreditValue);
            cardCredit.Controls.Add(lblCardCreditTitle);
            cardCredit.Location = new Point(782, 8);
            cardCredit.Name = "cardCredit";
            cardCredit.Size = new Size(244, 60);

            lblCardCreditTitle.AutoSize = true;
            lblCardCreditTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblCardCreditTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardCreditTitle.Location = new Point(10, 7);
            lblCardCreditTitle.Text = "STUDENT CREDIT BALANCE";

            lblCardCreditValue.AutoSize = true;
            lblCardCreditValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblCardCreditValue.ForeColor = Color.FromArgb(15, 118, 110);
            lblCardCreditValue.Location = new Point(10, 26);
            lblCardCreditValue.Text = "0.00 PKR";

            // splitGrids
            splitGrids.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitGrids.Location = new Point(14, 192);
            splitGrids.Name = "splitGrids";
            splitGrids.Size = new Size(1012, 264);
            splitGrids.SplitterDistance = 500;
            splitGrids.TabIndex = 3;

            // Left Panel: Penalties
            splitGrids.Panel1.Controls.Add(dgvPenalties);
            splitGrids.Panel1.Controls.Add(lblPenaltiesHeader);

            lblPenaltiesHeader.AutoSize = true;
            lblPenaltiesHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblPenaltiesHeader.ForeColor = Color.FromArgb(27, 54, 93);
            lblPenaltiesHeader.Location = new Point(2, 4);
            lblPenaltiesHeader.Text = "1. Itemized Penalties (PenaltyLedger Debits)";

            dgvPenalties.AllowUserToAddRows = false;
            dgvPenalties.AllowUserToDeleteRows = false;
            dgvPenalties.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPenalties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPenalties.BackgroundColor = Color.White;
            dgvPenalties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPenalties.Location = new Point(0, 26);
            dgvPenalties.MultiSelect = false;
            dgvPenalties.Name = "dgvPenalties";
            dgvPenalties.ReadOnly = true;
            dgvPenalties.RowHeadersVisible = false;
            dgvPenalties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPenalties.Size = new Size(498, 236);
            dgvPenalties.TabIndex = 0;
            dgvPenalties.SelectionChanged += dgvPenalties_SelectionChanged;

            // Right Panel: Payment Receipts
            splitGrids.Panel2.Controls.Add(btnViewReceipt);
            splitGrids.Panel2.Controls.Add(dgvPayments);
            splitGrids.Panel2.Controls.Add(lblPaymentsHeader);

            lblPaymentsHeader.AutoSize = true;
            lblPaymentsHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblPaymentsHeader.ForeColor = Color.FromArgb(22, 101, 52);
            lblPaymentsHeader.Location = new Point(2, 4);
            lblPaymentsHeader.Text = "2. Split Payments & Waiver Receipts (PenaltyPayments Credits)";

            btnViewReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewReceipt.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnViewReceipt.Location = new Point(368, 0);
            btnViewReceipt.Name = "btnViewReceipt";
            btnViewReceipt.Size = new Size(138, 24);
            btnViewReceipt.Text = "View / Copy Receipt";
            btnViewReceipt.UseVisualStyleBackColor = true;
            btnViewReceipt.Click += btnViewReceipt_Click;

            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToDeleteRows = false;
            dgvPayments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Location = new Point(0, 26);
            dgvPayments.MultiSelect = false;
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(506, 236);
            dgvPayments.TabIndex = 1;
            dgvPayments.CellDoubleClick += dgvPayments_CellDoubleClick;

            // grpSettlementEntry
            grpSettlementEntry.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpSettlementEntry.BackColor = Color.White;
            grpSettlementEntry.Controls.Add(btnClose);
            grpSettlementEntry.Controls.Add(btnResetEntry);
            grpSettlementEntry.Controls.Add(btnRecordPayment);
            grpSettlementEntry.Controls.Add(txtRemarks);
            grpSettlementEntry.Controls.Add(lblRemarksCaption);
            grpSettlementEntry.Controls.Add(lblWaiverPolicyInfo);
            grpSettlementEntry.Controls.Add(cmbPaymentMode);
            grpSettlementEntry.Controls.Add(lblModeCaption);
            grpSettlementEntry.Controls.Add(btnFillExactDue);
            grpSettlementEntry.Controls.Add(txtPaymentAmount);
            grpSettlementEntry.Controls.Add(lblAmountCaption);
            grpSettlementEntry.Controls.Add(chkAccountWide);
            grpSettlementEntry.Controls.Add(txtTargetPenalty);
            grpSettlementEntry.Controls.Add(lblTargetPenaltyCaption);
            grpSettlementEntry.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            grpSettlementEntry.Location = new Point(14, 464);
            grpSettlementEntry.Name = "grpSettlementEntry";
            grpSettlementEntry.Size = new Size(1012, 166);
            grpSettlementEntry.TabIndex = 4;
            grpSettlementEntry.TabStop = false;
            grpSettlementEntry.Text = "Record Split / Partial Settlement Entry";

            lblTargetPenaltyCaption.AutoSize = true;
            lblTargetPenaltyCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblTargetPenaltyCaption.Location = new Point(14, 26);
            lblTargetPenaltyCaption.Text = "Linked Penalty ID:";

            txtTargetPenalty.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtTargetPenalty.Location = new Point(14, 46);
            txtTargetPenalty.Name = "txtTargetPenalty";
            txtTargetPenalty.ReadOnly = true;
            txtTargetPenalty.Size = new Size(140, 24);

            chkAccountWide.AutoSize = true;
            chkAccountWide.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            chkAccountWide.Location = new Point(14, 74);
            chkAccountWide.Name = "chkAccountWide";
            chkAccountWide.Text = "Account-wide (no specific ID)";
            chkAccountWide.UseVisualStyleBackColor = true;
            chkAccountWide.CheckedChanged += chkAccountWide_CheckedChanged;

            lblAmountCaption.AutoSize = true;
            lblAmountCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblAmountCaption.Location = new Point(214, 26);
            lblAmountCaption.Text = "Settlement Amount (PKR):";

            txtPaymentAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            txtPaymentAmount.Location = new Point(214, 46);
            txtPaymentAmount.MaxLength = 15;
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(155, 25);
            txtPaymentAmount.TabIndex = 1;

            btnFillExactDue.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnFillExactDue.Location = new Point(376, 46);
            btnFillExactDue.Name = "btnFillExactDue";
            btnFillExactDue.Size = new Size(110, 25);
            btnFillExactDue.TabIndex = 2;
            btnFillExactDue.Text = "Fill Exact Due";
            btnFillExactDue.UseVisualStyleBackColor = true;
            btnFillExactDue.Click += btnFillExactDue_Click;

            lblModeCaption.AutoSize = true;
            lblModeCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblModeCaption.Location = new Point(504, 26);
            lblModeCaption.Text = "Payment Mode:";

            cmbPaymentMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMode.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cmbPaymentMode.Location = new Point(504, 46);
            cmbPaymentMode.Name = "cmbPaymentMode";
            cmbPaymentMode.Size = new Size(168, 24);
            cmbPaymentMode.TabIndex = 3;
            cmbPaymentMode.SelectedIndexChanged += cmbPaymentMode_SelectedIndexChanged;

            lblWaiverPolicyInfo.AutoSize = false;
            lblWaiverPolicyInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point);
            lblWaiverPolicyInfo.ForeColor = Color.FromArgb(44, 82, 130);
            lblWaiverPolicyInfo.Location = new Point(686, 26);
            lblWaiverPolicyInfo.Name = "lblWaiverPolicyInfo";
            lblWaiverPolicyInfo.Size = new Size(312, 48);
            lblWaiverPolicyInfo.Text = "Partial payments allowed. Overpayments automatically accumulate as Credit Balance.";

            lblRemarksCaption.AutoSize = true;
            lblRemarksCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblRemarksCaption.Location = new Point(14, 102);
            lblRemarksCaption.Text = "Receipt Remarks / Challan Ref / Waiver Justification:";

            txtRemarks.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtRemarks.Location = new Point(14, 122);
            txtRemarks.MaxLength = 300;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(578, 24);
            txtRemarks.TabIndex = 4;

            btnRecordPayment.BackColor = Color.FromArgb(22, 101, 52);
            btnRecordPayment.FlatStyle = FlatStyle.Flat;
            btnRecordPayment.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnRecordPayment.ForeColor = Color.White;
            btnRecordPayment.Location = new Point(606, 114);
            btnRecordPayment.Name = "btnRecordPayment";
            btnRecordPayment.Size = new Size(186, 36);
            btnRecordPayment.TabIndex = 5;
            btnRecordPayment.Text = "Commit Settlement";
            btnRecordPayment.UseVisualStyleBackColor = false;
            btnRecordPayment.Click += btnRecordPayment_Click;

            btnResetEntry.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnResetEntry.Location = new Point(802, 116);
            btnResetEntry.Name = "btnResetEntry";
            btnResetEntry.Size = new Size(94, 32);
            btnResetEntry.TabIndex = 6;
            btnResetEntry.Text = "Clear";
            btnResetEntry.UseVisualStyleBackColor = true;
            btnResetEntry.Click += btnResetEntry_Click;

            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnClose.Location = new Point(904, 116);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(94, 32);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;

            errorProvider.ContainerControl = this;

            // FormSettlementLedger
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1040, 642);
            Controls.Add(grpSettlementEntry);
            Controls.Add(splitGrids);
            Controls.Add(pnlCards);
            Controls.Add(pnlLookup);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(960, 600);
            Name = "FormSettlementLedger";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Split & Partial Fine Settlement Ledger — LabClear Desk";
            Load += FormSettlementLedger_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlLookup.ResumeLayout(false);
            pnlLookup.PerformLayout();
            pnlCards.ResumeLayout(false);
            cardAssessed.ResumeLayout(false);
            cardAssessed.PerformLayout();
            cardSettled.ResumeLayout(false);
            cardSettled.PerformLayout();
            cardNetDue.ResumeLayout(false);
            cardNetDue.PerformLayout();
            cardCredit.ResumeLayout(false);
            cardCredit.PerformLayout();
            splitGrids.Panel1.ResumeLayout(false);
            splitGrids.Panel1.PerformLayout();
            splitGrids.Panel2.ResumeLayout(false);
            splitGrids.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(splitGrids)).EndInit();
            splitGrids.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dgvPenalties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dgvPayments)).EndInit();
            grpSettlementEntry.ResumeLayout(false);
            grpSettlementEntry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(errorProvider)).EndInit();
            ResumeLayout(false);
        }
    }
}
