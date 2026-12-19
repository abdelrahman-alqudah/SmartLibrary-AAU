#nullable enable
namespace SmartLibrary.Views;

partial class MainDashboardForm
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
        components = new System.ComponentModel.Container();
        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem();
        exportCsvMenuItem = new ToolStripMenuItem();
        refreshMenuItem = new ToolStripMenuItem();
        menuSep1 = new ToolStripSeparator();
        exitMenuItem = new ToolStripMenuItem();
        manageMenu = new ToolStripMenuItem();
        booksMenuItem = new ToolStripMenuItem();
        membersMenuItem = new ToolStripMenuItem();
        borrowMenuItem = new ToolStripMenuItem();
        helpMenu = new ToolStripMenuItem();
        rulesMenuItem = new ToolStripMenuItem();
        aboutMenuItem = new ToolStripMenuItem();

        pnlHeader = new Panel();
        lblAppTitle = new Label();
        btnManageBooks = new Button();
        btnManageMembers = new Button();
        btnBorrowReturn = new Button();

        gbOverview = new GroupBox();
        lblTotalBooks = new Label();
        lblAvailableCopies = new Label();
        lblActiveLoans = new Label();
        lblOverdueLoans = new Label();
        lblTotalFines = new Label();
        lblAvailTitle = new Label();
        pbAvailability = new ProgressBar();
        lnkRules = new LinkLabel();

        tabMain = new TabControl();
        tabLoans = new TabPage();
        lblSearch = new Label();
        txtLoanSearch = new TextBox();
        lblStatusFilter = new Label();
        cmbLoanStatus = new ComboBox();
        btnQuickReturn = new Button();
        btnOpenInDesk = new Button();
        dgvLoans = new DataGridView();

        tabCategories = new TabPage();
        lblTreeTitle = new Label();
        tvCategories = new TreeView();
        lblActivityTitle = new Label();
        lvActivity = new ListView();
        colTime = new ColumnHeader();
        colType = new ColumnHeader();
        colDetails = new ColumnHeader();

        statusStrip = new StatusStrip();
        lblStatusInfo = new ToolStripStatusLabel();
        lblClock = new ToolStripStatusLabel();
        tmrClock = new System.Windows.Forms.Timer(components);

        menuStrip.SuspendLayout();
        pnlHeader.SuspendLayout();
        gbOverview.SuspendLayout();
        tabMain.SuspendLayout();
        tabLoans.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLoans).BeginInit();
        tabCategories.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // menuStrip
        menuStrip.Items.AddRange([fileMenu, manageMenu, helpMenu]);
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1050, 24);

        fileMenu.DropDownItems.AddRange([exportCsvMenuItem, refreshMenuItem, menuSep1, exitMenuItem]);
        fileMenu.Text = "&File";
        exportCsvMenuItem.Text = "Export Loans (CSV)...";
        exportCsvMenuItem.Click += exportCsvMenuItem_Click;
        refreshMenuItem.Text = "Refresh";
        refreshMenuItem.Click += refreshMenuItem_Click;
        exitMenuItem.Text = "E&xit";
        exitMenuItem.Click += exitMenuItem_Click;

        manageMenu.DropDownItems.AddRange([booksMenuItem, membersMenuItem, borrowMenuItem]);
        manageMenu.Text = "&Manage";
        booksMenuItem.Text = "Book Catalog...";
        booksMenuItem.Click += btnManageBooks_Click;
        membersMenuItem.Text = "Members...";
        membersMenuItem.Click += btnManageMembers_Click;
        borrowMenuItem.Text = "Borrow & Return Desk...";
        borrowMenuItem.Click += btnBorrowReturn_Click;

        helpMenu.DropDownItems.AddRange([rulesMenuItem, aboutMenuItem]);
        helpMenu.Text = "&Help";
        rulesMenuItem.Text = "Borrowing Rules & Fines";
        rulesMenuItem.Click += rulesMenuItem_Click;
        aboutMenuItem.Text = "About Smart Library";
        aboutMenuItem.Click += aboutMenuItem_Click;

        // pnlHeader
        pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlHeader.BackColor = Color.FromArgb(30, 58, 138);
        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Controls.Add(btnManageBooks);
        pnlHeader.Controls.Add(btnManageMembers);
        pnlHeader.Controls.Add(btnBorrowReturn);
        pnlHeader.Location = new Point(0, 24);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1050, 66);

        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(18, 19);
        lblAppTitle.Text = "Smart Library Management System";

        btnManageBooks.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnManageBooks.BackColor = Color.White;
        btnManageBooks.FlatStyle = FlatStyle.Flat;
        btnManageBooks.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnManageBooks.ForeColor = Color.FromArgb(30, 58, 138);
        btnManageBooks.Location = new Point(620, 16);
        btnManageBooks.Size = new Size(130, 34);
        btnManageBooks.Text = "Manage Books";
        btnManageBooks.UseVisualStyleBackColor = false;
        btnManageBooks.Click += btnManageBooks_Click;

        btnManageMembers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnManageMembers.BackColor = Color.White;
        btnManageMembers.FlatStyle = FlatStyle.Flat;
        btnManageMembers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnManageMembers.ForeColor = Color.FromArgb(30, 58, 138);
        btnManageMembers.Location = new Point(760, 16);
        btnManageMembers.Size = new Size(130, 34);
        btnManageMembers.Text = "Manage Members";
        btnManageMembers.UseVisualStyleBackColor = false;
        btnManageMembers.Click += btnManageMembers_Click;

        btnBorrowReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBorrowReturn.BackColor = Color.FromArgb(16, 135, 92);
        btnBorrowReturn.FlatStyle = FlatStyle.Flat;
        btnBorrowReturn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBorrowReturn.ForeColor = Color.White;
        btnBorrowReturn.Location = new Point(900, 16);
        btnBorrowReturn.Size = new Size(134, 34);
        btnBorrowReturn.Text = "Borrow & Return";
        btnBorrowReturn.UseVisualStyleBackColor = false;
        btnBorrowReturn.Click += btnBorrowReturn_Click;

        // gbOverview
        gbOverview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gbOverview.Controls.Add(lblTotalBooks);
        gbOverview.Controls.Add(lblAvailableCopies);
        gbOverview.Controls.Add(lblActiveLoans);
        gbOverview.Controls.Add(lblOverdueLoans);
        gbOverview.Controls.Add(lblTotalFines);
        gbOverview.Controls.Add(lblAvailTitle);
        gbOverview.Controls.Add(pbAvailability);
        gbOverview.Controls.Add(lnkRules);
        gbOverview.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gbOverview.Location = new Point(16, 102);
        gbOverview.Size = new Size(1018, 92);
        gbOverview.Text = "Library Overview";

        lblTotalBooks.AutoSize = true;
        lblTotalBooks.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalBooks.ForeColor = Color.FromArgb(30, 58, 138);
        lblTotalBooks.Location = new Point(18, 28);
        lblTotalBooks.Text = "Total Books: 0";

        lblAvailableCopies.AutoSize = true;
        lblAvailableCopies.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAvailableCopies.ForeColor = Color.FromArgb(16, 135, 92);
        lblAvailableCopies.Location = new Point(180, 28);
        lblAvailableCopies.Text = "Available Copies: 0 / 0";

        lblActiveLoans.AutoSize = true;
        lblActiveLoans.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblActiveLoans.ForeColor = Color.FromArgb(37, 99, 235);
        lblActiveLoans.Location = new Point(390, 28);
        lblActiveLoans.Text = "Active Loans: 0";

        lblOverdueLoans.AutoSize = true;
        lblOverdueLoans.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblOverdueLoans.ForeColor = Color.FromArgb(190, 38, 52);
        lblOverdueLoans.Location = new Point(550, 28);
        lblOverdueLoans.Text = "Overdue Loans: 0";

        lblTotalFines.AutoSize = true;
        lblTotalFines.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalFines.ForeColor = Color.FromArgb(180, 105, 10);
        lblTotalFines.Location = new Point(730, 28);
        lblTotalFines.Text = "Total Fines: 0.00 JOD";

        lblAvailTitle.AutoSize = true;
        lblAvailTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblAvailTitle.Location = new Point(18, 60);
        lblAvailTitle.Text = "Shelf Availability:";

        pbAvailability.Location = new Point(132, 58);
        pbAvailability.Size = new Size(340, 20);

        lnkRules.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lnkRules.AutoSize = true;
        lnkRules.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lnkRules.Location = new Point(780, 60);
        lnkRules.Text = "View Borrowing Rules & Fine Policy";
        lnkRules.LinkClicked += lnkRules_LinkClicked;

        // tabMain
        tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabMain.Controls.Add(tabLoans);
        tabMain.Controls.Add(tabCategories);
        tabMain.Font = new Font("Segoe UI", 9.5F);
        tabMain.Location = new Point(16, 206);
        tabMain.Size = new Size(1018, 420);

        // tabLoans
        tabLoans.BackColor = Color.White;
        tabLoans.Controls.Add(lblSearch);
        tabLoans.Controls.Add(txtLoanSearch);
        tabLoans.Controls.Add(lblStatusFilter);
        tabLoans.Controls.Add(cmbLoanStatus);
        tabLoans.Controls.Add(btnQuickReturn);
        tabLoans.Controls.Add(btnOpenInDesk);
        tabLoans.Controls.Add(dgvLoans);
        tabLoans.Padding = new Padding(8);
        tabLoans.Text = "Active Loans";

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(14, 18);
        lblSearch.Text = "Search:";

        txtLoanSearch.Location = new Point(68, 14);
        txtLoanSearch.PlaceholderText = "Code, book, member...";
        txtLoanSearch.Size = new Size(210, 24);
        txtLoanSearch.TextChanged += txtLoanSearch_TextChanged;

        lblStatusFilter.AutoSize = true;
        lblStatusFilter.Location = new Point(296, 18);
        lblStatusFilter.Text = "Status:";

        cmbLoanStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLoanStatus.Items.AddRange(["All", "Borrowed", "Overdue", "Returned"]);
        cmbLoanStatus.Location = new Point(348, 14);
        cmbLoanStatus.Size = new Size(130, 25);
        cmbLoanStatus.SelectedIndexChanged += cmbLoanStatus_SelectedIndexChanged;

        btnQuickReturn.BackColor = Color.FromArgb(16, 135, 92);
        btnQuickReturn.FlatStyle = FlatStyle.Flat;
        btnQuickReturn.ForeColor = Color.White;
        btnQuickReturn.Location = new Point(496, 12);
        btnQuickReturn.Size = new Size(118, 29);
        btnQuickReturn.Text = "Quick Return";
        btnQuickReturn.UseVisualStyleBackColor = false;
        btnQuickReturn.Click += btnQuickReturn_Click;

        btnOpenInDesk.BackColor = Color.FromArgb(37, 99, 235);
        btnOpenInDesk.FlatStyle = FlatStyle.Flat;
        btnOpenInDesk.ForeColor = Color.White;
        btnOpenInDesk.Location = new Point(624, 12);
        btnOpenInDesk.Size = new Size(126, 29);
        btnOpenInDesk.Text = "Open in Desk";
        btnOpenInDesk.UseVisualStyleBackColor = false;
        btnOpenInDesk.Click += btnOpenInDesk_Click;

        dgvLoans.AllowUserToAddRows = false;
        dgvLoans.AllowUserToDeleteRows = false;
        dgvLoans.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLoans.BackgroundColor = Color.White;
        dgvLoans.Location = new Point(14, 52);
        dgvLoans.MultiSelect = false;
        dgvLoans.ReadOnly = true;
        dgvLoans.RowHeadersVisible = false;
        dgvLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLoans.Size = new Size(982, 326);
        dgvLoans.CellDoubleClick += dgvLoans_CellDoubleClick;

        // tabCategories
        tabCategories.BackColor = Color.White;
        tabCategories.Controls.Add(lblTreeTitle);
        tabCategories.Controls.Add(tvCategories);
        tabCategories.Controls.Add(lblActivityTitle);
        tabCategories.Controls.Add(lvActivity);
        tabCategories.Padding = new Padding(8);
        tabCategories.Text = "Categories & Activity";

        lblTreeTitle.AutoSize = true;
        lblTreeTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTreeTitle.Location = new Point(14, 14);
        lblTreeTitle.Text = "Books by Category (double-click to open)";

        tvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        tvCategories.Location = new Point(14, 38);
        tvCategories.Size = new Size(340, 338);
        tvCategories.NodeMouseDoubleClick += tvCategories_NodeMouseDoubleClick;

        lblActivityTitle.AutoSize = true;
        lblActivityTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblActivityTitle.Location = new Point(372, 14);
        lblActivityTitle.Text = "Recent Activity Log";

        lvActivity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lvActivity.Columns.AddRange([colTime, colType, colDetails]);
        lvActivity.FullRowSelect = true;
        lvActivity.GridLines = true;
        lvActivity.Location = new Point(372, 38);
        lvActivity.Size = new Size(624, 338);
        lvActivity.View = View.Details;

        colTime.Text = "Time";
        colTime.Width = 135;
        colType.Text = "Type";
        colType.Width = 85;
        colDetails.Text = "Details";
        colDetails.Width = 390;

        // statusStrip
        statusStrip.Items.AddRange([lblStatusInfo, lblClock]);
        statusStrip.Location = new Point(0, 638);
        statusStrip.Size = new Size(1050, 22);

        lblStatusInfo.Spring = true;
        lblStatusInfo.Text = "Ready — Smart Library Management System (Phase 2 GUI)";
        lblStatusInfo.TextAlign = ContentAlignment.MiddleLeft;
        lblClock.Text = "00:00:00";

        // tmrClock
        tmrClock.Interval = 1000;
        tmrClock.Tick += tmrClock_Tick;

        // MainDashboardForm
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1050, 660);
        Controls.Add(tabMain);
        Controls.Add(gbOverview);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(920, 560);
        Name = "MainDashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Smart Library Management System";

        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        gbOverview.ResumeLayout(false);
        gbOverview.PerformLayout();
        tabMain.ResumeLayout(false);
        tabLoans.ResumeLayout(false);
        tabLoans.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLoans).EndInit();
        tabCategories.ResumeLayout(false);
        tabCategories.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip menuStrip = null!;
    private ToolStripMenuItem fileMenu = null!;
    private ToolStripMenuItem exportCsvMenuItem = null!;
    private ToolStripMenuItem refreshMenuItem = null!;
    private ToolStripSeparator menuSep1 = null!;
    private ToolStripMenuItem exitMenuItem = null!;
    private ToolStripMenuItem manageMenu = null!;
    private ToolStripMenuItem booksMenuItem = null!;
    private ToolStripMenuItem membersMenuItem = null!;
    private ToolStripMenuItem borrowMenuItem = null!;
    private ToolStripMenuItem helpMenu = null!;
    private ToolStripMenuItem rulesMenuItem = null!;
    private ToolStripMenuItem aboutMenuItem = null!;
    private Panel pnlHeader = null!;
    private Label lblAppTitle = null!;
    private Button btnManageBooks = null!;
    private Button btnManageMembers = null!;
    private Button btnBorrowReturn = null!;
    private GroupBox gbOverview = null!;
    private Label lblTotalBooks = null!;
    private Label lblAvailableCopies = null!;
    private Label lblActiveLoans = null!;
    private Label lblOverdueLoans = null!;
    private Label lblTotalFines = null!;
    private Label lblAvailTitle = null!;
    private ProgressBar pbAvailability = null!;
    private LinkLabel lnkRules = null!;
    private TabControl tabMain = null!;
    private TabPage tabLoans = null!;
    private Label lblSearch = null!;
    private TextBox txtLoanSearch = null!;
    private Label lblStatusFilter = null!;
    private ComboBox cmbLoanStatus = null!;
    private Button btnQuickReturn = null!;
    private Button btnOpenInDesk = null!;
    private DataGridView dgvLoans = null!;
    private TabPage tabCategories = null!;
    private Label lblTreeTitle = null!;
    private TreeView tvCategories = null!;
    private Label lblActivityTitle = null!;
    private ListView lvActivity = null!;
    private ColumnHeader colTime = null!;
    private ColumnHeader colType = null!;
    private ColumnHeader colDetails = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatusInfo = null!;
    private ToolStripStatusLabel lblClock = null!;
    private System.Windows.Forms.Timer tmrClock = null!;
}
