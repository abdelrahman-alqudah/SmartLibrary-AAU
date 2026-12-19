using SmartLibrary.Controllers;
using SmartLibrary.Models;

namespace SmartLibrary.Views;

/// <summary>
/// Simple Borrow, Return & Fine Desk form ready for Visual Studio Form Designer.
/// </summary>
public partial class BorrowReturnForm : Form
{
    private readonly BorrowController _controller = null!;
    private List<Member> _members = [];
    private List<Book> _books = [];
    private List<BorrowTransaction> _transactions = [];
    private BorrowTransaction? _selectedTx;

    // Parameterless constructor for Visual Studio Form Designer
    public BorrowReturnForm()
    {
        InitializeComponent();
    }

    public BorrowReturnForm(BorrowController controller, string? preselectedCode = null)
    {
        _controller = controller;
        InitializeComponent();

        for (int i = 0; i < clbConditions.Items.Count; i++)
        {
            clbConditions.SetItemChecked(i, true);
        }

        cmbStatusFilter.SelectedIndex = 0;
        LoadDropdowns();
        LoadTransactions();

        if (!string.IsNullOrWhiteSpace(preselectedCode))
        {
            SelectTransactionByCode(preselectedCode);
        }
    }

    private void LoadDropdowns()
    {
        _members = _controller.LoadMembers();
        _books = _controller.LoadBooks();

        cmbMember.Items.Clear();
        foreach (Member m in _members) cmbMember.Items.Add(m);
        cmbMember.DisplayMember = nameof(Member.DisplayLabel);
        if (cmbMember.Items.Count > 0) cmbMember.SelectedIndex = 0;

        cmbBook.Items.Clear();
        foreach (Book b in _books) cmbBook.Items.Add(b);
        cmbBook.DisplayMember = nameof(Book.DisplayLabel);
        if (cmbBook.Items.Count > 0) cmbBook.SelectedIndex = 0;

        UpdateIssuePreview();
    }

    private void LoadTransactions()
    {
        LoanStatus? statusFilter = cmbStatusFilter.SelectedIndex switch
        {
            1 => LoanStatus.Borrowed,
            2 => LoanStatus.Overdue,
            3 => LoanStatus.Returned,
            _ => null
        };

        _transactions = _controller.SearchTransactions(txtSearch.Text, statusFilter);
        dgvTransactions.DataSource = _transactions.Select(t => new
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

        for (int i = 0; i < dgvTransactions.Rows.Count && i < _transactions.Count; i++)
        {
            if (_transactions[i].Status == LoanStatus.Overdue)
            {
                dgvTransactions.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
            }
        }
    }

    private void SelectTransactionByCode(string code)
    {
        for (int i = 0; i < _transactions.Count; i++)
        {
            if (string.Equals(_transactions[i].TransactionCode, code, StringComparison.OrdinalIgnoreCase))
            {
                ShowSelectedTransaction(_transactions[i]);
                if (i < dgvTransactions.Rows.Count)
                {
                    dgvTransactions.Rows[i].Selected = true;
                }
                return;
            }
        }
    }

    private void ShowSelectedTransaction(BorrowTransaction tx)
    {
        _selectedTx = tx;
        lblSelectedLoan.Text = $"{tx.TransactionCode} — {tx.BookTitle}\nMember: {tx.MemberName} | Due: {tx.DueDate:yyyy-MM-dd}";

        for (int i = 0; i < clbConditions.Items.Count; i++)
        {
            clbConditions.SetItemChecked(i, true);
        }

        UpdateFinePreview();
    }

    private void UpdateIssuePreview()
    {
        if (_controller == null) return;
        lblIssueInfo.Text = _controller.PreviewIssueDetails(cmbMember.SelectedItem as Member, cmbBook.SelectedItem as Book);
    }

    private void UpdateFinePreview()
    {
        if (_controller == null || _selectedTx == null) return;

        if (_selectedTx.Status == LoanStatus.Returned)
        {
            lblFine.BackColor = Color.FromArgb(236, 253, 245);
            lblFine.ForeColor = Color.FromArgb(16, 135, 92);
            lblFine.Text = $"Returned on {_selectedTx.ReturnDate:yyyy-MM-dd} | Paid Fine: {_selectedTx.FineAmount:0.00} JOD";
            return;
        }

        int missing = clbConditions.Items.Count - clbConditions.CheckedItems.Count;
        decimal fine = _controller.PreviewReturnFine(_selectedTx.MemberType, _selectedTx.OverdueDays, missing);
        lblFine.BackColor = fine > 0 ? Color.FromArgb(254, 242, 242) : Color.FromArgb(236, 253, 245);
        lblFine.ForeColor = fine > 0 ? Color.FromArgb(190, 38, 52) : Color.FromArgb(16, 135, 92);
        lblFine.Text = $"Overdue: {_selectedTx.OverdueDays} day(s) | Missing checks: {missing}\nEstimated Fine: {fine:0.00} JOD";
    }

    private void btnIssue_Click(object? sender, EventArgs e)
    {
        if (cmbMember.SelectedItem is not Member member || cmbBook.SelectedItem is not Book book)
        {
            MessageBox.Show("Select both a Member and a Book first.", "Issue Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = _controller.IssueBook(member.MemberID, book.BookID);
        if (!res.Success)
        {
            MessageBox.Show(res.Message, "Cannot Issue Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show(res.Receipt, "Book Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadDropdowns();
        LoadTransactions();
    }

    private void btnReturn_Click(object? sender, EventArgs e)
    {
        if (_selectedTx == null)
        {
            MessageBox.Show("Click a loan row in the table first.", "Return Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        List<string> passed = [];
        for (int i = 0; i < clbConditions.CheckedItems.Count; i++)
        {
            passed.Add(clbConditions.CheckedItems[i]?.ToString() ?? string.Empty);
        }
        int missing = clbConditions.Items.Count - passed.Count;

        var res = _controller.ReturnBook(_selectedTx.TransactionCode, passed, missing);
        if (!res.Success)
        {
            MessageBox.Show(res.Message, "Return Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show(res.Receipt, "Book Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadDropdowns();
        LoadTransactions();
        SelectTransactionByCode(_selectedTx.TransactionCode);
    }

    private void dgvTransactions_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.RowIndex < _transactions.Count)
        {
            ShowSelectedTransaction(_transactions[e.RowIndex]);
        }
    }

    private void IssueSelection_Changed(object? sender, EventArgs e)
    {
        UpdateIssuePreview();
    }

    private void clbConditions_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (_controller == null || !IsHandleCreated) return;
        BeginInvoke(UpdateFinePreview);
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (_controller == null) return;
        LoadTransactions();
    }
}
