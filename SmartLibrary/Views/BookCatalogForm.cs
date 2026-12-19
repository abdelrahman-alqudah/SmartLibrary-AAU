using SmartLibrary.Controllers;
using SmartLibrary.Models;

namespace SmartLibrary.Views;

/// <summary>
/// Simple Book Catalog CRUD form ready for Visual Studio Form Designer.
/// </summary>
public partial class BookCatalogForm : Form
{
    private readonly BookController _controller = null!;
    private List<Book> _books = [];
    private int? _selectedBookId;

    // Parameterless constructor for Visual Studio Form Designer
    public BookCatalogForm()
    {
        InitializeComponent();
    }

    public BookCatalogForm(BookController controller, BookCategory? initialCategory = null)
    {
        _controller = controller;
        InitializeComponent();

        cmbCategory.DataSource = Enum.GetValues<BookCategory>();
        cmbCategoryFilter.Items.Add("All");
        foreach (BookCategory cat in Enum.GetValues<BookCategory>())
        {
            cmbCategoryFilter.Items.Add(Book.FormatCategory(cat));
        }
        cmbCategoryFilter.SelectedIndex = initialCategory.HasValue
            ? cmbCategoryFilter.Items.IndexOf(Book.FormatCategory(initialCategory.Value))
            : 0;

        LoadBooks();
        ClearForm();
    }

    private void LoadBooks()
    {
        BookCategory? filter = null;
        if (cmbCategoryFilter.SelectedIndex > 0)
        {
            string selected = cmbCategoryFilter.SelectedItem?.ToString() ?? string.Empty;
            foreach (BookCategory cat in Enum.GetValues<BookCategory>())
            {
                if (Book.FormatCategory(cat) == selected)
                {
                    filter = cat;
                    break;
                }
            }
        }

        _books = _controller.SearchBooks(txtSearch.Text, filter);
        dgvBooks.DataSource = _books.Select(b => new
        {
            ID = b.BookID,
            ISBN = b.ISBN,
            Title = b.Title,
            Author = b.Author,
            Category = Book.FormatCategory(b.Category),
            Year = b.PublishYear,
            Available = $"{b.AvailableCopies}/{b.TotalCopies}",
            Shelf = b.ShelfLocation,
            Status = b.Status.ToString()
        }).ToList();
    }

    private void ClearForm()
    {
        _selectedBookId = null;
        txtIsbn.Clear();
        txtTitle.Clear();
        txtAuthor.Clear();
        cmbCategory.SelectedIndex = 0;
        txtYear.Text = DateTime.Today.Year.ToString();
        txtCopies.Text = "3";
        txtShelf.Clear();
        chkReferenceOnly.Checked = false;
        UpdateCoverBadge();
    }

    private void UpdateCoverBadge()
    {
        BookCategory category = cmbCategory.SelectedItem is BookCategory c ? c : BookCategory.ComputerScience;
        Color color = category switch
        {
            BookCategory.ComputerScience => Color.FromArgb(37, 99, 235),
            BookCategory.Engineering => Color.FromArgb(109, 40, 217),
            BookCategory.Mathematics => Color.FromArgb(16, 135, 92),
            BookCategory.Literature => Color.FromArgb(196, 121, 10),
            BookCategory.History => Color.FromArgb(146, 64, 14),
            _ => Color.FromArgb(14, 116, 144)
        };

        var bmp = new Bitmap(pbBookCover.Width, pbBookCover.Height);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.Clear(color);
            string title = string.IsNullOrWhiteSpace(txtTitle.Text) ? "New Book" : txtTitle.Text.Trim();
            string sub = $"{Book.FormatCategory(category)} | {(chkReferenceOnly.Checked ? "REFERENCE ONLY" : "Borrowable")}";
            g.DrawString(title, new Font("Segoe UI", 11F, FontStyle.Bold), Brushes.White, new RectangleF(10, 10, bmp.Width - 20, 28));
            g.DrawString(sub, new Font("Segoe UI", 8.5F), Brushes.WhiteSmoke, new PointF(10, 42));
        }

        Image? old = pbBookCover.Image;
        pbBookCover.Image = bmp;
        old?.Dispose();
    }

    private bool TryReadBookFromForm(out Book? book)
    {
        book = null;
        if (!int.TryParse(txtYear.Text.Trim(), out int year))
        {
            MessageBox.Show("Publish Year must be a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtYear.Focus();
            return false;
        }
        if (!int.TryParse(txtCopies.Text.Trim(), out int copies))
        {
            MessageBox.Show("Total Copies must be a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCopies.Focus();
            return false;
        }

        book = new Book
        {
            ISBN = txtIsbn.Text.Trim(),
            Title = txtTitle.Text.Trim(),
            Author = txtAuthor.Text.Trim(),
            Category = cmbCategory.SelectedItem is BookCategory cat ? cat : BookCategory.ComputerScience,
            PublishYear = year,
            TotalCopies = copies,
            ShelfLocation = txtShelf.Text.Trim(),
            IsReferenceOnly = chkReferenceOnly.Checked
        };
        return true;
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!TryReadBookFromForm(out Book? book)) return;
        var res = _controller.AddBook(book!);
        MessageBox.Show(res.Message, "Add Book", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success)
        {
            LoadBooks();
            ClearForm();
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!_selectedBookId.HasValue)
        {
            MessageBox.Show("Click a book row in the table first.", "Update Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!TryReadBookFromForm(out Book? book)) return;
        book!.BookID = _selectedBookId.Value;

        var res = _controller.UpdateBook(book);
        MessageBox.Show(res.Message, "Update Book", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success) LoadBooks();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!_selectedBookId.HasValue)
        {
            MessageBox.Show("Click a book row in the table first.", "Delete Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show($"Delete '{txtTitle.Text}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var res = _controller.DeleteBook(_selectedBookId.Value);
        MessageBox.Show(res.Message, "Delete Book", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success)
        {
            LoadBooks();
            ClearForm();
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private void dgvBooks_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _books.Count) return;

        Book b = _books[e.RowIndex];
        _selectedBookId = b.BookID;
        txtIsbn.Text = b.ISBN;
        txtTitle.Text = b.Title;
        txtAuthor.Text = b.Author;
        cmbCategory.SelectedItem = b.Category;
        txtYear.Text = b.PublishYear.ToString();
        txtCopies.Text = b.TotalCopies.ToString();
        txtShelf.Text = b.ShelfLocation;
        chkReferenceOnly.Checked = b.IsReferenceOnly;
        UpdateCoverBadge();
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (_controller == null) return;
        LoadBooks();
    }

    private void BookPreview_Changed(object? sender, EventArgs e)
    {
        if (_controller == null) return;
        UpdateCoverBadge();
    }
}
