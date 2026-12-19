using System.Text;
using SmartLibrary.Data;
using SmartLibrary.Models;
using SmartLibrary.Services;

namespace SmartLibrary.Controllers;

/// <summary>
/// MVC Controller coordinating MainDashboardForm with Book, Member, Borrow Services and Activity Logs.
/// </summary>
public sealed class MainDashboardController
{
    private readonly IBookService _bookService;
    private readonly IMemberService _memberService;
    private readonly IBorrowService _borrowService;
    private readonly IActivityLogRepository _logRepo;

    public List<Book> Books { get; private set; } = [];
    public List<Member> Members { get; private set; } = [];
    public List<BorrowTransaction> AllTransactions { get; private set; } = [];
    public List<BorrowTransaction> FilteredTransactions { get; private set; } = [];
    public List<ActivityLog> RecentLogs { get; private set; } = [];
    public LibrarySummary Summary { get; private set; } = new();

    public MainDashboardController(
        IBookService bookService,
        IMemberService memberService,
        IBorrowService borrowService,
        IActivityLogRepository logRepo)
    {
        _bookService = bookService;
        _memberService = memberService;
        _borrowService = borrowService;
        _logRepo = logRepo;
    }

    public void RefreshAll(string? loanQuery = null, LoanStatus? statusFilter = null)
    {
        _borrowService.RefreshOverdueStatuses();
        Books = _bookService.GetAllBooks();
        Members = _memberService.GetAllMembers();
        AllTransactions = _borrowService.GetAllTransactions();
        FilteredTransactions = _borrowService.SearchTransactions(loanQuery, statusFilter);
        RecentLogs = _logRepo.GetRecent(60);
        Summary = _borrowService.CalculateLibrarySummary(Books, Members, AllTransactions);
    }

    public void FilterLoans(string? query, LoanStatus? statusFilter)
    {
        FilteredTransactions = _borrowService.SearchTransactions(query, statusFilter);
    }

    public int CheckOverdueTick()
    {
        int flagged = _borrowService.RefreshOverdueStatuses();
        if (flagged > 0)
        {
            RefreshAll();
        }
        return flagged;
    }

    public (bool Success, string Message, string Receipt) QuickReturnBook(string transactionCode)
    {
        string[] defaultPassed = ["Cover Intact", "All Pages Complete", "Barcode Readable", "No Water/Pen Damage"];
        var result = _borrowService.ReturnBook(transactionCode, defaultPassed, missingConditionCount: 0);
        if (!result.Success || result.Transaction == null)
        {
            return (false, result.Message, string.Empty);
        }

        string receipt = _borrowService.FormatTransactionReceipt(result.Transaction, "QUICK RETURN RECEIPT");
        RefreshAll();
        return (true, result.Message, receipt);
    }

    public void ExportReportCsv(string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("TransactionCode,BookTitle,MemberName,MemberType,BorrowDate,DueDate,ReturnDate,OverdueDays,FineJOD,Status");

        List<BorrowTransaction> transactions = _borrowService.GetAllTransactions();
        for (int i = 0; i < transactions.Count; i++)
        {
            BorrowTransaction tx = transactions[i];
            sb.AppendLine(
                $"\"{tx.TransactionCode}\",\"{tx.BookTitle.Replace("\"", "\"\"")}\"," +
                $"\"{tx.MemberName.Replace("\"", "\"\"")}\",\"{tx.MemberType}\"," +
                $"\"{tx.BorrowDate:yyyy-MM-dd}\",\"{tx.DueDate:yyyy-MM-dd}\"," +
                $"\"{(tx.ReturnDate.HasValue ? tx.ReturnDate.Value.ToString("yyyy-MM-dd") : string.Empty)}\"," +
                $"{tx.OverdueDays},{tx.FineAmount:0.00},\"{tx.Status}\"");
        }

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
    }
}
