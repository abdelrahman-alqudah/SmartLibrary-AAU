#nullable enable
namespace SmartLibrary.Views;

partial class BorrowReturnForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        gbIssue = new GroupBox();
        lblMember = new Label();
        cmbMember = new ComboBox();
        lblBook = new Label();
        cmbBook = new ComboBox();
        lblIssueInfo = new Label();
        btnIssue = new Button();

        gbReturn = new GroupBox();
        lblSelectedLoan = new Label();
        lblConditions = new Label();
        clbConditions = new CheckedListBox();
        lblFine = new Label();
        btnReturn = new Button();

        gbRecords = new GroupBox();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblStatusFilter = new Label();
        cmbStatusFilter = new ComboBox();
        dgvTransactions = new DataGridView();

        gbIssue.SuspendLayout();
        gbReturn.SuspendLayout();
        gbRecords.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
        SuspendLayout();

        // gbIssue
        gbIssue.BackColor = Color.White;
        gbIssue.Controls.Add(lblMember);
        gbIssue.Controls.Add(cmbMember);
        gbIssue.Controls.Add(lblBook);
        gbIssue.Controls.Add(cmbBook);
        gbIssue.Controls.Add(lblIssueInfo);
        gbIssue.Controls.Add(btnIssue);
        gbIssue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gbIssue.Location = new Point(14, 14);
        gbIssue.Size = new Size(360, 265);
        gbIssue.Text = "1. Issue a Book";

        lblMember.AutoSize = true;
        lblMember.Font = new Font("Segoe UI", 9F);
        lblMember.Location = new Point(18, 30);
        lblMember.Text = "Select Member:";

        cmbMember.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMember.Font = new Font("Segoe UI", 9.5F);
        cmbMember.Location = new Point(18, 50);
        cmbMember.Size = new Size(324, 25);
        cmbMember.SelectedIndexChanged += IssueSelection_Changed;

        lblBook.AutoSize = true;
        lblBook.Font = new Font("Segoe UI", 9F);
        lblBook.Location = new Point(18, 86);
        lblBook.Text = "Select Book:";

        cmbBook.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBook.Font = new Font("Segoe UI", 9.5F);
        cmbBook.Location = new Point(18, 106);
        cmbBook.Size = new Size(324, 25);
        cmbBook.SelectedIndexChanged += IssueSelection_Changed;

        lblIssueInfo.BackColor = Color.FromArgb(239, 246, 255);
        lblIssueInfo.Font = new Font("Segoe UI", 8.8F);
        lblIssueInfo.ForeColor = Color.FromArgb(30, 58, 138);
        lblIssueInfo.Location = new Point(18, 144);
        lblIssueInfo.Padding = new Padding(8, 6, 8, 6);
        lblIssueInfo.Size = new Size(324, 62);
        lblIssueInfo.Text = "Select a Member and Book to see due date & limit.";

        btnIssue.BackColor = Color.FromArgb(16, 135, 92);
        btnIssue.FlatStyle = FlatStyle.Flat;
        btnIssue.ForeColor = Color.White;
        btnIssue.Location = new Point(18, 216);
        btnIssue.Size = new Size(324, 36);
        btnIssue.Text = "Issue Book";
        btnIssue.UseVisualStyleBackColor = false;
        btnIssue.Click += btnIssue_Click;

        // gbReturn
        gbReturn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        gbReturn.BackColor = Color.White;
        gbReturn.Controls.Add(lblSelectedLoan);
        gbReturn.Controls.Add(lblConditions);
        gbReturn.Controls.Add(clbConditions);
        gbReturn.Controls.Add(lblFine);
        gbReturn.Controls.Add(btnReturn);
        gbReturn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gbReturn.Location = new Point(14, 290);
        gbReturn.Size = new Size(360, 336);
        gbReturn.Text = "2. Return Selected Book";

        lblSelectedLoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSelectedLoan.ForeColor = Color.FromArgb(15, 23, 42);
        lblSelectedLoan.Location = new Point(18, 28);
        lblSelectedLoan.Size = new Size(324, 42);
        lblSelectedLoan.Text = "Click an active or overdue row in the table →";

        lblConditions.AutoSize = true;
        lblConditions.Font = new Font("Segoe UI", 8.5F);
        lblConditions.ForeColor = Color.FromArgb(71, 85, 105);
        lblConditions.Location = new Point(18, 76);
        lblConditions.Text = "Condition checks (+3.00 JOD per unchecked item):";

        clbConditions.CheckOnClick = true;
        clbConditions.Font = new Font("Segoe UI", 9.2F);
        clbConditions.Items.AddRange([
            "Cover Intact",
            "All Pages Complete",
            "Barcode Readable",
            "No Water/Pen Damage"
        ]);
        clbConditions.Location = new Point(18, 98);
        clbConditions.Size = new Size(324, 104);
        clbConditions.ItemCheck += clbConditions_ItemCheck;

        lblFine.BackColor = Color.FromArgb(254, 242, 242);
        lblFine.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
        lblFine.ForeColor = Color.FromArgb(190, 38, 52);
        lblFine.Location = new Point(18, 214);
        lblFine.Padding = new Padding(8, 8, 8, 8);
        lblFine.Size = new Size(324, 54);
        lblFine.Text = "Estimated Fine: 0.00 JOD";

        btnReturn.BackColor = Color.FromArgb(37, 99, 235);
        btnReturn.FlatStyle = FlatStyle.Flat;
        btnReturn.ForeColor = Color.White;
        btnReturn.Location = new Point(18, 280);
        btnReturn.Size = new Size(324, 38);
        btnReturn.Text = "Return Book & Calculate Fine";
        btnReturn.UseVisualStyleBackColor = false;
        btnReturn.Click += btnReturn_Click;

        // gbRecords
        gbRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gbRecords.BackColor = Color.White;
        gbRecords.Controls.Add(lblSearch);
        gbRecords.Controls.Add(txtSearch);
        gbRecords.Controls.Add(lblStatusFilter);
        gbRecords.Controls.Add(cmbStatusFilter);
        gbRecords.Controls.Add(dgvTransactions);
        gbRecords.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gbRecords.Location = new Point(388, 14);
        gbRecords.Size = new Size(678, 612);
        gbRecords.Text = "Borrow & Return Records (click a row to return)";

        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9F);
        lblSearch.Location = new Point(16, 32);
        lblSearch.Text = "Search:";

        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Location = new Point(70, 28);
        txtSearch.PlaceholderText = "Code, book, member...";
        txtSearch.Size = new Size(240, 24);
        txtSearch.TextChanged += Filter_Changed;

        lblStatusFilter.AutoSize = true;
        lblStatusFilter.Font = new Font("Segoe UI", 9F);
        lblStatusFilter.Location = new Point(332, 32);
        lblStatusFilter.Text = "Status:";

        cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatusFilter.Font = new Font("Segoe UI", 9.5F);
        cmbStatusFilter.Items.AddRange(["All", "Borrowed", "Overdue", "Returned"]);
        cmbStatusFilter.Location = new Point(384, 28);
        cmbStatusFilter.Size = new Size(140, 25);
        cmbStatusFilter.SelectedIndexChanged += Filter_Changed;

        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.AllowUserToDeleteRows = false;
        dgvTransactions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTransactions.BackgroundColor = Color.White;
        dgvTransactions.Font = new Font("Segoe UI", 9.5F);
        dgvTransactions.Location = new Point(16, 66);
        dgvTransactions.MultiSelect = false;
        dgvTransactions.ReadOnly = true;
        dgvTransactions.RowHeadersVisible = false;
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.Size = new Size(646, 530);
        dgvTransactions.CellClick += dgvTransactions_CellClick;

        // BorrowReturnForm
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1080, 640);
        Controls.Add(gbRecords);
        Controls.Add(gbReturn);
        Controls.Add(gbIssue);
        MinimumSize = new Size(940, 620);
        Name = "BorrowReturnForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Borrow, Return & Fine Desk";

        gbIssue.ResumeLayout(false);
        gbIssue.PerformLayout();
        gbReturn.ResumeLayout(false);
        gbReturn.PerformLayout();
        gbRecords.ResumeLayout(false);
        gbRecords.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
        ResumeLayout(false);
    }

    private GroupBox gbIssue = null!;
    private Label lblMember = null!;
    private ComboBox cmbMember = null!;
    private Label lblBook = null!;
    private ComboBox cmbBook = null!;
    private Label lblIssueInfo = null!;
    private Button btnIssue = null!;
    private GroupBox gbReturn = null!;
    private Label lblSelectedLoan = null!;
    private Label lblConditions = null!;
    private CheckedListBox clbConditions = null!;
    private Label lblFine = null!;
    private Button btnReturn = null!;
    private GroupBox gbRecords = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblStatusFilter = null!;
    private ComboBox cmbStatusFilter = null!;
    private DataGridView dgvTransactions = null!;
}
