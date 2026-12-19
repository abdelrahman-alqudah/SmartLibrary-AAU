using SmartLibrary.Models;

namespace SmartLibrary.Services;

public interface IBorrowService
{
    int CalculateLoanPeriodDays(MemberType memberType);
    int CalculateMaxBorrowLimit(MemberType memberType);
    decimal CalculateOverdueFine(MemberType memberType, int overdueDays, int missingConditionChecks = 0);
    string GenerateUniqueTransactionCode();
    LibrarySummary CalculateLibrarySummary(IReadOnlyList<Book> books, IReadOnlyList<Member> members, IReadOnlyList<BorrowTransaction> transactions);
    string FormatTransactionReceipt(BorrowTransaction transaction, string eventTitle);

    List<BorrowTransaction> GetAllTransactions();
    List<BorrowTransaction> SearchTransactions(string? query, LoanStatus? statusFilter);
    int RefreshOverdueStatuses();
    (bool Success, string Message, BorrowTransaction? Transaction) IssueBook(int memberId, int bookId);
    (bool Success, string Message, BorrowTransaction? Transaction) ReturnBook(string transactionCode, IReadOnlyList<string> passedConditions, int missingConditionCount);
}
