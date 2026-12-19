using SmartLibrary.Models;
using SmartLibrary.Services;

namespace SmartLibrary.Controllers;

/// <summary>
/// MVC Controller mediating between BorrowReturnForm and Borrow/Book/Member services.
/// </summary>
public sealed class BorrowController
{
    private readonly IBorrowService _borrowService;
    private readonly IBookService _bookService;
    private readonly IMemberService _memberService;

    public BorrowController(
        IBorrowService borrowService,
        IBookService bookService,
        IMemberService memberService)
    {
        _borrowService = borrowService;
        _bookService = bookService;
        _memberService = memberService;
    }

    public List<Member> LoadMembers() => _memberService.GetAllMembers();

    public List<Book> LoadBooks() => _bookService.GetAllBooks();

    public List<BorrowTransaction> LoadTransactions() => _borrowService.GetAllTransactions();

    public List<BorrowTransaction> SearchTransactions(string? query, LoanStatus? statusFilter) =>
        _borrowService.SearchTransactions(query, statusFilter);

    public string PreviewIssueDetails(Member? member, Book? book)
    {
        if (member == null || book == null)
        {
            return "Select a Member and a Book to preview loan policy and due date.";
        }

        int loanDays = _borrowService.CalculateLoanPeriodDays(member.MemberType);
        int maxLoans = _borrowService.CalculateMaxBorrowLimit(member.MemberType);
        int activeLoans = _memberService.GetActiveLoanCount(member.MemberID);
        DateTime due = DateTime.Today.AddDays(loanDays);

        string bookNote = book.IsReferenceOnly
            ? "BLOCKED: Reference-Only volume"
            : (book.AvailableCopies <= 0 ? "BLOCKED: Out of stock (0 available)" : $"{book.AvailableCopies}/{book.TotalCopies} copies available");

        return
            $"Tier: {member.MemberType} ({activeLoans}/{maxLoans} active loans) | Loan Period: {loanDays} days\n" +
            $"Due Date if Issued Today: {due:yyyy-MM-dd} | Book: {bookNote}";
    }

    public decimal PreviewReturnFine(MemberType memberType, int overdueDays, int missingConditionChecks) =>
        _borrowService.CalculateOverdueFine(memberType, overdueDays, missingConditionChecks);

    public (bool Success, string Message, string Receipt) IssueBook(int memberId, int bookId)
    {
        var result = _borrowService.IssueBook(memberId, bookId);
        string receipt = result.Transaction != null
            ? _borrowService.FormatTransactionReceipt(result.Transaction, "BOOK ISSUE RECEIPT")
            : string.Empty;
        return (result.Success, result.Message, receipt);
    }

    public (bool Success, string Message, string Receipt) ReturnBook(
        string transactionCode,
        IReadOnlyList<string> passedConditions,
        int missingConditionCount)
    {
        var result = _borrowService.ReturnBook(transactionCode, passedConditions, missingConditionCount);
        string receipt = result.Transaction != null
            ? _borrowService.FormatTransactionReceipt(result.Transaction, "BOOK RETURN & FINE RECEIPT")
            : string.Empty;
        return (result.Success, result.Message, receipt);
    }
}
