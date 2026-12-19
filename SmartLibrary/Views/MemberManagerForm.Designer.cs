#nullable enable
namespace SmartLibrary.Views;

partial class MemberManagerForm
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
        gbDetails = new GroupBox();
        lblUniversityId = new Label();
        txtUniversityId = new TextBox();
        lblFullName = new Label();
        txtFullName = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        gbTier = new GroupBox();
        rbStudent = new RadioButton();
        rbFaculty = new RadioButton();
        rbStaff = new RadioButton();
        lblPolicy = new Label();
        chkActive = new CheckBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();

        gbList = new GroupBox();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblTypeFilter = new Label();
        cmbTypeFilter = new ComboBox();
        chkActiveOnly = new CheckBox();
        dgvMembers = new DataGridView();

        gbDetails.SuspendLayout();
        gbTier.SuspendLayout();
        gbList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
        SuspendLayout();

        // gbDetails
        gbDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        gbDetails.BackColor = Color.White;
        gbDetails.Controls.Add(lblUniversityId);
        gbDetails.Controls.Add(txtUniversityId);
        gbDetails.Controls.Add(lblFullName);
        gbDetails.Controls.Add(txtFullName);
        gbDetails.Controls.Add(lblEmail);
        gbDetails.Controls.Add(txtEmail);
        gbDetails.Controls.Add(lblPhone);
        gbDetails.Controls.Add(txtPhone);
        gbDetails.Controls.Add(gbTier);
        gbDetails.Controls.Add(lblPolicy);
        gbDetails.Controls.Add(chkActive);
        gbDetails.Controls.Add(btnAdd);
        gbDetails.Controls.Add(btnUpdate);
        gbDetails.Controls.Add(btnDelete);
        gbDetails.Controls.Add(btnClear);
        gbDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gbDetails.Location = new Point(14, 14);
        gbDetails.Size = new Size(340, 572);
        gbDetails.Text = "Member Details";

        lblUniversityId.AutoSize = true;
        lblUniversityId.Font = new Font("Segoe UI", 9F);
        lblUniversityId.Location = new Point(18, 30);
        lblUniversityId.Text = "University ID:";

        txtUniversityId.Font = new Font("Segoe UI", 9.5F);
        txtUniversityId.Location = new Point(18, 50);
        txtUniversityId.PlaceholderText = "e.g. 202410100";
        txtUniversityId.Size = new Size(304, 24);

        lblFullName.AutoSize = true;
        lblFullName.Font = new Font("Segoe UI", 9F);
        lblFullName.Location = new Point(18, 86);
        lblFullName.Text = "Full Name:";

        txtFullName.Font = new Font("Segoe UI", 9.5F);
        txtFullName.Location = new Point(18, 106);
        txtFullName.PlaceholderText = "Enter member name";
        txtFullName.Size = new Size(304, 24);

        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 9F);
        lblEmail.Location = new Point(18, 142);
        lblEmail.Text = "Email:";

        txtEmail.Font = new Font("Segoe UI", 9.5F);
        txtEmail.Location = new Point(18, 162);
        txtEmail.PlaceholderText = "name@aau.edu.jo";
        txtEmail.Size = new Size(304, 24);

        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("Segoe UI", 9F);
        lblPhone.Location = new Point(18, 198);
        lblPhone.Text = "Phone:";

        txtPhone.Font = new Font("Segoe UI", 9.5F);
        txtPhone.Location = new Point(18, 218);
        txtPhone.PlaceholderText = "079-000-0000";
        txtPhone.Size = new Size(304, 24);

        gbTier.Controls.Add(rbStudent);
        gbTier.Controls.Add(rbFaculty);
        gbTier.Controls.Add(rbStaff);
        gbTier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        gbTier.Location = new Point(18, 258);
        gbTier.Size = new Size(304, 58);
        gbTier.Text = "Member Type";

        rbStudent.AutoSize = true;
        rbStudent.Checked = true;
        rbStudent.Font = new Font("Segoe UI", 9F);
        rbStudent.Location = new Point(14, 25);
        rbStudent.Text = "Student";
        rbStudent.CheckedChanged += Tier_CheckedChanged;

        rbFaculty.AutoSize = true;
        rbFaculty.Font = new Font("Segoe UI", 9F);
        rbFaculty.Location = new Point(108, 25);
        rbFaculty.Text = "Faculty";
        rbFaculty.CheckedChanged += Tier_CheckedChanged;

        rbStaff.AutoSize = true;
        rbStaff.Font = new Font("Segoe UI", 9F);
        rbStaff.Location = new Point(206, 25);
        rbStaff.Text = "Staff";
        rbStaff.CheckedChanged += Tier_CheckedChanged;

        lblPolicy.BackColor = Color.FromArgb(239, 246, 255);
        lblPolicy.Font = new Font("Segoe UI", 8.8F);
        lblPolicy.ForeColor = Color.FromArgb(30, 58, 138);
        lblPolicy.Location = new Point(18, 326);
        lblPolicy.Padding = new Padding(8, 6, 8, 6);
        lblPolicy.Size = new Size(304, 52);
        lblPolicy.Text = "Max 3 books | 14 days | 0.50 JOD/day fine";

        chkActive.AutoSize = true;
        chkActive.Checked = true;
        chkActive.Font = new Font("Segoe UI", 9F);
        chkActive.ForeColor = Color.FromArgb(16, 135, 92);
        chkActive.Location = new Point(18, 394);
        chkActive.Text = "Account Active (can borrow books)";

        btnAdd.BackColor = Color.FromArgb(16, 135, 92);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(18, 438);
        btnAdd.Size = new Size(146, 38);
        btnAdd.Text = "Add Member";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(176, 438);
        btnUpdate.Size = new Size(146, 38);
        btnUpdate.Text = "Update Member";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.BackColor = Color.FromArgb(190, 38, 52);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(18, 488);
        btnDelete.Size = new Size(146, 38);
        btnDelete.Text = "Delete Member";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.ForeColor = Color.Black;
        btnClear.Location = new Point(176, 488);
        btnClear.Size = new Size(146, 38);
        btnClear.Text = "Clear Form";
        btnClear.Click += btnClear_Click;

        // gbList
        gbList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gbList.BackColor = Color.White;
        gbList.Controls.Add(lblSearch);
        gbList.Controls.Add(txtSearch);
        gbList.Controls.Add(lblTypeFilter);
        gbList.Controls.Add(cmbTypeFilter);
        gbList.Controls.Add(chkActiveOnly);
        gbList.Controls.Add(dgvMembers);
        gbList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gbList.Location = new Point(368, 14);
        gbList.Size = new Size(638, 572);
        gbList.Text = "Members List (click a row to edit)";

        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9F);
        lblSearch.Location = new Point(16, 32);
        lblSearch.Text = "Search:";

        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Location = new Point(70, 28);
        txtSearch.PlaceholderText = "Name, ID, email...";
        txtSearch.Size = new Size(210, 24);
        txtSearch.TextChanged += Filter_Changed;

        lblTypeFilter.AutoSize = true;
        lblTypeFilter.Font = new Font("Segoe UI", 9F);
        lblTypeFilter.Location = new Point(296, 32);
        lblTypeFilter.Text = "Type:";

        cmbTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTypeFilter.Font = new Font("Segoe UI", 9.5F);
        cmbTypeFilter.Items.AddRange(["All", "Student", "Faculty", "Staff"]);
        cmbTypeFilter.Location = new Point(338, 28);
        cmbTypeFilter.Size = new Size(125, 25);
        cmbTypeFilter.SelectedIndexChanged += Filter_Changed;

        chkActiveOnly.AutoSize = true;
        chkActiveOnly.Font = new Font("Segoe UI", 9F);
        chkActiveOnly.Location = new Point(478, 30);
        chkActiveOnly.Text = "Active Only";
        chkActiveOnly.CheckedChanged += Filter_Changed;

        dgvMembers.AllowUserToAddRows = false;
        dgvMembers.AllowUserToDeleteRows = false;
        dgvMembers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMembers.BackgroundColor = Color.White;
        dgvMembers.Font = new Font("Segoe UI", 9.5F);
        dgvMembers.Location = new Point(16, 66);
        dgvMembers.MultiSelect = false;
        dgvMembers.ReadOnly = true;
        dgvMembers.RowHeadersVisible = false;
        dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMembers.Size = new Size(606, 490);
        dgvMembers.CellClick += dgvMembers_CellClick;

        // MemberManagerForm
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1020, 600);
        Controls.Add(gbList);
        Controls.Add(gbDetails);
        MinimumSize = new Size(880, 560);
        Name = "MemberManagerForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Member Management";

        gbDetails.ResumeLayout(false);
        gbDetails.PerformLayout();
        gbTier.ResumeLayout(false);
        gbTier.PerformLayout();
        gbList.ResumeLayout(false);
        gbList.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
        ResumeLayout(false);
    }

    private GroupBox gbDetails = null!;
    private Label lblUniversityId = null!;
    private TextBox txtUniversityId = null!;
    private Label lblFullName = null!;
    private TextBox txtFullName = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblPhone = null!;
    private TextBox txtPhone = null!;
    private GroupBox gbTier = null!;
    private RadioButton rbStudent = null!;
    private RadioButton rbFaculty = null!;
    private RadioButton rbStaff = null!;
    private Label lblPolicy = null!;
    private CheckBox chkActive = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnClear = null!;
    private GroupBox gbList = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblTypeFilter = null!;
    private ComboBox cmbTypeFilter = null!;
    private CheckBox chkActiveOnly = null!;
    private DataGridView dgvMembers = null!;
}
