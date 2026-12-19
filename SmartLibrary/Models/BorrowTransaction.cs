namespace SmartLibrary.Models;

/// <summary>
/// Represents a book borrow or return transaction with overdue tracking and fine details.
/// </summary>
public sealed class BorrowTransaction
{
    public string TransactionCode { get; set; } = string.Empty;
    public int BookID { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int MemberID { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public MemberType MemberType { get; set; }
    public DateTime BorrowDate { get; set; } = DateTime.Today;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public decimal FineAmount { get; set; }
    public string ConditionNotes { get; set; } = string.Empty;
    public LoanStatus Status { get; set; } = LoanStatus.Borrowed;

    public int OverdueDays
    {
        get
        {
            DateTime referenceDate = ReturnDate ?? DateTime.Today;
            int days = (referenceDate.Date - DueDate.Date).Days;
            return Math.Max(0, days);
        }
    }
}

