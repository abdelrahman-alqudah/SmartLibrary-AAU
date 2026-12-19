#nullable enable
namespace SmartLibrary.Views;

partial class BookCatalogForm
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
        pbBookCover = new PictureBox();
        lblIsbn = new Label();
        txtIsbn = new TextBox();
        lblTitle = new Label();
        txtTitle = new TextBox();
        lblAuthor = new Label();
        txtAuthor = new TextBox();
        lblCategory = new Label();
        cmbCategory = new ComboBox();
        lblYear = new Label();
        txtYear = new TextBox();
        lblCopies = new Label();
        txtCopies = new TextBox();
        lblShelf = new Label();
        txtShelf = new TextBox();
        chkReferenceOnly = new CheckBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();

        gbList = new GroupBox();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblCategoryFilter = new Label();
        cmbCategoryFilter = new ComboBox();
        dgvBooks = new DataGridView();

        gbDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pbBookCover).BeginInit();
        gbList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
        SuspendLayout();

        // gbDetails
        gbDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        gbDetails.BackColor = Color.White;
        gbDetails.Controls.Add(pbBookCover);
        gbDetails.Controls.Add(lblIsbn);
        gbDetails.Controls.Add(txtIsbn);
        gbDetails.Controls.Add(lblTitle);
        gbDetails.Controls.Add(txtTitle);
        gbDetails.Controls.Add(lblAuthor);
        gbDetails.Controls.Add(txtAuthor);
        gbDetails.Controls.Add(lblCategory);
        gbDetails.Controls.Add(cmbCategory);
        gbDetails.Controls.Add(lblYear);
        gbDetails.Controls.Add(txtYear);
        gbDetails.Controls.Add(lblCopies);
        gbDetails.Controls.Add(txtCopies);
        gbDetails.Controls.Add(lblShelf);
        gbDetails.Controls.Add(txtShelf);
        gbDetails.Controls.Add(chkReferenceOnly);
        gbDetails.Controls.Add(btnAdd);
        gbDetails.Controls.Add(btnUpdate);
        gbDetails.Controls.Add(btnDelete);
        gbDetails.Controls.Add(btnClear);
        gbDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gbDetails.Location = new Point(14, 14);
        gbDetails.Size = new Size(340, 592);
        gbDetails.Text = "Book Details";

        pbBookCover.BorderStyle = BorderStyle.FixedSingle;
        pbBookCover.Location = new Point(18, 28);
        pbBookCover.Size = new Size(304, 68);
        pbBookCover.SizeMode = PictureBoxSizeMode.StretchImage;

        lblIsbn.AutoSize = true;
        lblIsbn.Font = new Font("Segoe UI", 9F);
        lblIsbn.Location = new Point(18, 108);
        lblIsbn.Text = "ISBN:";

        txtIsbn.Font = new Font("Segoe UI", 9.5F);
        txtIsbn.Location = new Point(18, 128);
        txtIsbn.PlaceholderText = "e.g. 978-0-13-468599-1";
        txtIsbn.Size = new Size(304, 24);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 9F);
        lblTitle.Location = new Point(18, 160);
        lblTitle.Text = "Title:";

        txtTitle.Font = new Font("Segoe UI", 9.5F);
        txtTitle.Location = new Point(18, 180);
        txtTitle.PlaceholderText = "Enter book title";
        txtTitle.Size = new Size(304, 24);
        txtTitle.TextChanged += BookPreview_Changed;

        lblAuthor.AutoSize = true;
        lblAuthor.Font = new Font("Segoe UI", 9F);
        lblAuthor.Location = new Point(18, 212);
        lblAuthor.Text = "Author:";

        txtAuthor.Font = new Font("Segoe UI", 9.5F);
        txtAuthor.Location = new Point(18, 232);
        txtAuthor.PlaceholderText = "Enter author name";
        txtAuthor.Size = new Size(304, 24);
        txtAuthor.TextChanged += BookPreview_Changed;

        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI", 9F);
        lblCategory.Location = new Point(18, 264);
        lblCategory.Text = "Category:";

        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Segoe UI", 9.5F);
        cmbCategory.Location = new Point(18, 284);
        cmbCategory.Size = new Size(304, 25);
        cmbCategory.SelectedIndexChanged += BookPreview_Changed;

        lblYear.AutoSize = true;
        lblYear.Font = new Font("Segoe UI", 9F);
        lblYear.Location = new Point(18, 320);
        lblYear.Text = "Publish Year:";

        txtYear.Font = new Font("Segoe UI", 9.5F);
        txtYear.Location = new Point(18, 340);
        txtYear.Size = new Size(144, 24);

        lblCopies.AutoSize = true;
        lblCopies.Font = new Font("Segoe UI", 9F);
        lblCopies.Location = new Point(178, 320);
        lblCopies.Text = "Total Copies:";

        txtCopies.Font = new Font("Segoe UI", 9.5F);
        txtCopies.Location = new Point(178, 340);
        txtCopies.Size = new Size(144, 24);

        lblShelf.AutoSize = true;
        lblShelf.Font = new Font("Segoe UI", 9F);
        lblShelf.Location = new Point(18, 374);
        lblShelf.Text = "Shelf Location:";

        txtShelf.Font = new Font("Segoe UI", 9.5F);
        txtShelf.Location = new Point(18, 394);
        txtShelf.PlaceholderText = "e.g. CS-A1";
        txtShelf.Size = new Size(304, 24);

        chkReferenceOnly.AutoSize = true;
        chkReferenceOnly.Font = new Font("Segoe UI", 9F);
        chkReferenceOnly.ForeColor = Color.FromArgb(180, 105, 10);
        chkReferenceOnly.Location = new Point(18, 432);
        chkReferenceOnly.Text = "Reference-Only (cannot be borrowed)";
        chkReferenceOnly.CheckedChanged += BookPreview_Changed;

        btnAdd.BackColor = Color.FromArgb(16, 135, 92);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(18, 476);
        btnAdd.Size = new Size(146, 38);
        btnAdd.Text = "Add Book";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(176, 476);
        btnUpdate.Size = new Size(146, 38);
        btnUpdate.Text = "Update Book";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.BackColor = Color.FromArgb(190, 38, 52);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(18, 526);
        btnDelete.Size = new Size(146, 38);
        btnDelete.Text = "Delete Book";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.ForeColor = Color.Black;
        btnClear.Location = new Point(176, 526);
        btnClear.Size = new Size(146, 38);
        btnClear.Text = "Clear Form";
        btnClear.Click += btnClear_Click;

        // gbList
        gbList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gbList.BackColor = Color.White;
        gbList.Controls.Add(lblSearch);
        gbList.Controls.Add(txtSearch);
        gbList.Controls.Add(lblCategoryFilter);
        gbList.Controls.Add(cmbCategoryFilter);
        gbList.Controls.Add(dgvBooks);
        gbList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gbList.Location = new Point(368, 14);
        gbList.Size = new Size(658, 592);
        gbList.Text = "Books List (click a row to edit)";

        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9F);
        lblSearch.Location = new Point(16, 32);
        lblSearch.Text = "Search:";

        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Location = new Point(70, 28);
        txtSearch.PlaceholderText = "Title, author, ISBN, shelf...";
        txtSearch.Size = new Size(240, 24);
        txtSearch.TextChanged += Filter_Changed;

        lblCategoryFilter.AutoSize = true;
        lblCategoryFilter.Font = new Font("Segoe UI", 9F);
        lblCategoryFilter.Location = new Point(332, 32);
        lblCategoryFilter.Text = "Category:";

        cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoryFilter.Font = new Font("Segoe UI", 9.5F);
        cmbCategoryFilter.Location = new Point(398, 28);
        cmbCategoryFilter.Size = new Size(180, 25);
        cmbCategoryFilter.SelectedIndexChanged += Filter_Changed;

        dgvBooks.AllowUserToAddRows = false;
        dgvBooks.AllowUserToDeleteRows = false;
        dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBooks.BackgroundColor = Color.White;
        dgvBooks.Font = new Font("Segoe UI", 9.5F);
        dgvBooks.Location = new Point(16, 66);
        dgvBooks.MultiSelect = false;
        dgvBooks.ReadOnly = true;
        dgvBooks.RowHeadersVisible = false;
        dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBooks.Size = new Size(626, 510);
        dgvBooks.CellClick += dgvBooks_CellClick;

        // BookCatalogForm
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1040, 620);
        Controls.Add(gbList);
        Controls.Add(gbDetails);
        MinimumSize = new Size(900, 600);
        Name = "BookCatalogForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Book Catalog Management";

        gbDetails.ResumeLayout(false);
        gbDetails.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pbBookCover).EndInit();
        gbList.ResumeLayout(false);
        gbList.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
        ResumeLayout(false);
    }

    private GroupBox gbDetails = null!;
    private PictureBox pbBookCover = null!;
    private Label lblIsbn = null!;
    private TextBox txtIsbn = null!;
    private Label lblTitle = null!;
    private TextBox txtTitle = null!;
    private Label lblAuthor = null!;
    private TextBox txtAuthor = null!;
    private Label lblCategory = null!;
    private ComboBox cmbCategory = null!;
    private Label lblYear = null!;
    private TextBox txtYear = null!;
    private Label lblCopies = null!;
    private TextBox txtCopies = null!;
    private Label lblShelf = null!;
    private TextBox txtShelf = null!;
    private CheckBox chkReferenceOnly = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnClear = null!;
    private GroupBox gbList = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblCategoryFilter = null!;
    private ComboBox cmbCategoryFilter = null!;
    private DataGridView dgvBooks = null!;
}
