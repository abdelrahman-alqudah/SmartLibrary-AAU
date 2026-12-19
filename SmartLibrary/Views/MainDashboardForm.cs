using SmartLibrary.Controllers;
using SmartLibrary.Models;

namespace SmartLibrary.Views;

/// <summary>
/// Main Library Dashboard form with clean, beginner-friendly event handlers.
/// </summary>
public partial class MainDashboardForm : Form
{
    private readonly MainDashboardController _controller = null!;
    private readonly Func<BookCategory?, BookCatalogForm> _bookFormFactory = null!;
    private readonly Func<MemberManagerForm> _memberFormFactory = null!;
    private readonly Func<string?, BorrowReturnForm> _borrowFormFactory = null!;

    // Parameterless constructor for Visual Studio Form Designer
    public MainDashboardForm()
    {
        InitializeComponent();
    }

    public MainDashboardForm(
        MainDashboardController controller,
        Func<BookCategory?, BookCatalogForm> bookFormFactory,
        Func<MemberManagerForm> memberFormFactory,
        Func<string?, BorrowReturnForm> borrowFormFactory)
    {
        _controller = controller;
        _bookFormFactory = bookFormFactory;
        _memberFormFactory = memberFormFactory;
        _borrowFormFactory = borrowFormFactory;

        InitializeComponent();
        cmbLoanStatus.SelectedIndex = 0;
        RefreshDashboard();
        tmrClock.Start();
    }

    private void RefreshDashboard()
    {
        _controller.RefreshAll(txtLoanSearch.Text, GetSelectedStatusFilter());

        LibrarySummary s = _controller.Summary;
        lblTotalBooks.Text = $"Total Books: {s.TotalBooks}";
        lblAvailableCopies.Text = $"Available Copies: {s.AvailableCopies} / {s.TotalCopies}";
        lblActiveLoans.Text = $"Active Loans: {s.ActiveLoans}";
        lblOverdueLoans.Text = $"Overdue Loans: {s.OverdueLoans}";
        lblTotalFines.Text = $"Total Fines: {s.TotalFinesCollected:0.00} JOD";
        pbAvailability.Value = Math.Clamp(s.AvailabilityPercent, 0, 100);

        LoadLoansTable();
        LoadCategoriesTree();
        LoadActivityList();
    }

    private void LoadLoansTable()
    {
        dgvLoans.DataSource = _controller.FilteredTransactions.Select(t => new
        {
            Code = t.TransactionCode,
            Book = t.BookTitle,
            Member = t.MemberName,
            Tier = t.MemberType.ToString(),
            DueDate = t.DueDate.ToString("yyyy-MM-dd"),
            OverdueDays = t.OverdueDays,
            Fine = $"{t.FineAmount:0.00} JOD",
            Status = t.Status.ToString()
        }).ToList();

        for (int i = 0; i < dgvLoans.Rows.Count && i < _controller.FilteredTransactions.Count; i++)
        {
            if (_controller.FilteredTransactions[i].Status == LoanStatus.Overdue)
            {
                dgvLoans.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
            }
        }
    }

    private void LoadCategoriesTree()
    {
        tvCategories.Nodes.Clear();
        foreach (BookCategory cat in Enum.GetValues<BookCategory>())
        {
            var books = _controller.Books.Where(b => b.Category == cat).ToList();
            var catNode = new TreeNode($"{Book.FormatCategory(cat)} ({books.Count})") { Tag = cat };
            foreach (Book b in books)
            {
                catNode.Nodes.Add(new TreeNode($"{b.Title} [{b.AvailableCopies}/{b.TotalCopies}]") { Tag = b });
            }
            tvCategories.Nodes.Add(catNode);
            catNode.Expand();
        }
    }

    private void LoadActivityList()
    {
        lvActivity.Items.Clear();
        foreach (ActivityLog log in _controller.RecentLogs)
        {
            var item = new ListViewItem(log.LoggedAt.ToString("yyyy-MM-dd HH:mm"));
            item.SubItems.Add(log.ActionType);
            item.SubItems.Add(log.Details);
            lvActivity.Items.Add(item);
        }
    }

    private LoanStatus? GetSelectedStatusFilter() => cmbLoanStatus.SelectedIndex switch
    {
        1 => LoanStatus.Borrowed,
        2 => LoanStatus.Overdue,
        3 => LoanStatus.Returned,
        _ => null
    };

    private void txtLoanSearch_TextChanged(object? sender, EventArgs e)
    {
        if (_controller == null) return;
        _controller.FilterLoans(txtLoanSearch.Text, GetSelectedStatusFilter());
        LoadLoansTable();
    }

    private void cmbLoanStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_controller == null) return;
        _controller.FilterLoans(txtLoanSearch.Text, GetSelectedStatusFilter());
        LoadLoansTable();
    }

    private void btnManageBooks_Click(object? sender, EventArgs e)
    {
        OpenBookCatalog(null);
    }

    private void btnManageMembers_Click(object? sender, EventArgs e)
    {
        using MemberManagerForm form = _memberFormFactory();
        form.ShowDialog(this);
        RefreshDashboard();
    }

    private void btnBorrowReturn_Click(object? sender, EventArgs e)
    {
        OpenBorrowDesk(null);
    }

    private void btnQuickReturn_Click(object? sender, EventArgs e)
    {
        string? code = dgvLoans.CurrentRow?.Cells["Code"]?.Value?.ToString();
        if (string.IsNullOrWhiteSpace(code))
        {
            MessageBox.Show("Please select a loan row first.", "Quick Return", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = _controller.QuickReturnBook(code);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Quick Return", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        RefreshDashboard();
        MessageBox.Show(result.Receipt, "Book Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnOpenInDesk_Click(object? sender, EventArgs e)
    {
        string? code = dgvLoans.CurrentRow?.Cells["Code"]?.Value?.ToString();
        OpenBorrowDesk(code);
    }

    private void dgvLoans_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            string? code = dgvLoans.Rows[e.RowIndex].Cells["Code"]?.Value?.ToString();
            OpenBorrowDesk(code);
        }
    }

    private void tvCategories_NodeMouseDoubleClick(object? sender, TreeNodeMouseClickEventArgs e)
    {
        if (e.Node?.Tag is BookCategory cat)
        {
            OpenBookCatalog(cat);
        }
        else if (e.Node?.Tag is Book book)
        {
            OpenBookCatalog(book.Category);
        }
    }

    private void OpenBookCatalog(BookCategory? category)
    {
        using BookCatalogForm form = _bookFormFactory(category);
        form.ShowDialog(this);
        RefreshDashboard();
    }

    private void OpenBorrowDesk(string? txCode)
    {
        using BorrowReturnForm form = _borrowFormFactory(txCode);
        form.ShowDialog(this);
        RefreshDashboard();
    }

    private void tmrClock_Tick(object? sender, EventArgs e)
    {
        lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        if (_controller != null && _controller.CheckOverdueTick() > 0)
        {
            RefreshDashboard();
        }
    }

    private void exportCsvMenuItem_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV Files (*.csv)|*.csv",
            FileName = $"SmartLibrary_Loans_{DateTime.Now:yyyyMMdd}.csv"
        };
        if (sfd.ShowDialog(this) == DialogResult.OK)
        {
            _controller.ExportReportCsv(sfd.FileName);
            MessageBox.Show($"Saved to:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void refreshMenuItem_Click(object? sender, EventArgs e)
    {
        RefreshDashboard();
    }

    private void exitMenuItem_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void lnkRules_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        ShowBorrowingRules();
    }

    private void rulesMenuItem_Click(object? sender, EventArgs e)
    {
        ShowBorrowingRules();
    }

    private void aboutMenuItem_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Smart Library Management System (Desktop Edition)\n" +
            "Amman Arab University — Department of Computer Science\n\n" +
            "Course: 40722106 – Visual Programming (Sem. 1 – 2026/2027)\n" +
            "Instructor: D. Amr Atef Abd EL-Mageed\n\n" +
            "Team Members:\n" +
            "1. Abd Elrahman Alqudah — 202410100\n" +
            "2. Rayan Dahdooly — 202520385",
            "About Smart Library",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private static void ShowBorrowingRules()
    {
        MessageBox.Show(
            "BORROWING RULES & LATE FINE POLICY\n" +
            "----------------------------------\n" +
            "• Student: Max 3 books | 14 days | 0.50 JOD/day fine\n" +
            "• Faculty: Max 6 books | 30 days | 0.25 JOD/day fine\n" +
            "• Staff:   Max 4 books | 21 days | 0.35 JOD/day fine\n\n" +
            "• After 14 overdue days, the daily fine increases by 1.5x.\n" +
            "• Each unchecked return condition adds 3.00 JOD.\n" +
            "• Reference-Only books cannot be borrowed.",
            "Borrowing Rules & Fines",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
