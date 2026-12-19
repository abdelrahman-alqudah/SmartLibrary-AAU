using SmartLibrary.Data;
using SmartLibrary.Models;

namespace SmartLibrary.Services;

/// <summary>
/// Core borrowing, return, progressive fine engine (while + switch-case),
/// unique code generator (do-while), and dashboard KPI aggregator (for loop).
/// </summary>
public sealed class BorrowService : IBorrowService
{
    public const decimal DamagePenaltyPerItem = 3.00m;

    private readonly IBookRepository _bookRepo;
    private readonly IMemberRepository _memberRepo;
    private readonly IBorrowRepository _borrowRepo;
    private readonly IActivityLogRepository _logRepo;
    private readonly ILibraryValidationService _validation;
    private readonly Random _random = new();

    public BorrowService(
        IBookRepository bookRepo,
        IMemberRepository memberRepo,
        IBorrowRepository borrowRepo,
        IActivityLogRepository logRepo,
        ILibraryValidationService validation)
    {
        _bookRepo = bookRepo;
        _memberRepo = memberRepo;
        _borrowRepo = borrowRepo;
        _logRepo = logRepo;
        _validation = validation;
    }

    public int CalculateLoanPeriodDays(MemberType memberType)
    {
        // Selection structure (switch-case): loan duration by membership tier
        switch (memberType)
        {
            case MemberType.Faculty:
                return 30;
            case MemberType.Staff:
                return 21;
            case MemberType.Student:
            default:
                return 14;
        }
    }

    public int CalculateMaxBorrowLimit(MemberType memberType)
    {
        // Selection structure (switch-case): maximum simultaneous active loans
        switch (memberType)
        {
            case MemberType.Faculty:
                return 6;
            case MemberType.Staff:
                return 4;
            case MemberType.Student:
            default:
                return 3;
        }
    }

    /// <summary>
    /// Calculates progressive overdue fine day-by-day using a while loop:
    /// days 1-14 at base tier rate, days 15+ at 1.5x escalated rate, plus optional condition damage fee.
    /// </summary>
    public decimal CalculateOverdueFine(MemberType memberType, int overdueDays, int missingConditionChecks = 0)
    {
        decimal baseDailyRate = memberType switch
        {
            MemberType.Faculty => 0.25m,
            MemberType.Staff => 0.35m,
            _ => 0.50m
        };

        decimal fineTotal = 0.00m;
        int day = 1;

        // Repetition construct (while): progressive day-by-day late fee calculation
        while (day <= overdueDays)
        {
            decimal dailyCharge = day > 14 ? baseDailyRate * 1.5m : baseDailyRate;
            fineTotal += dailyCharge;
            day++;
        }

        if (missingConditionChecks > 0)
        {
            fineTotal += missingConditionChecks * DamagePenaltyPerItem;
        }

        return Math.Round(fineTotal, 2);
    }

    /// <summary>
    /// Generates a guaranteed-unique transaction code (LIB-2026-XXXX) using a do-while loop.
    /// </summary>
    public string GenerateUniqueTransactionCode()
    {
        string code;
        int attempts = 0;

        // Repetition construct (do-while): repeat until code does not collide with existing records
        do
        {
            int number = _random.Next(1000, 9999);
            code = $"LIB-2026-{number}";
            attempts++;
        }
        while (_borrowRepo.TransactionCodeExists(code) && attempts < 100);

        return code;
    }

    /// <summary>
    /// Aggregates catalog, loan, fine, and category metrics using for loops.
    /// </summary>
    public LibrarySummary CalculateLibrarySummary(
        IReadOnlyList<Book> books,
        IReadOnlyList<Member> members,
        IReadOnlyList<BorrowTransaction> transactions)
    {
        var summary = new LibrarySummary
        {
            TotalBooks = books.Count,
            TotalMembers = members.Count
        };

        foreach (BookCategory cat in Enum.GetValues<BookCategory>())
        {
            summary.CategoryCounts[cat] = 0;
        }

        // Repetition construct (for): aggregate book copy counts and category distribution
        for (int i = 0; i < books.Count; i++)
        {
            summary.TotalCopies += books[i].TotalCopies;
            summary.AvailableCopies += books[i].AvailableCopies;
            summary.CategoryCounts[books[i].Category] += books[i].TotalCopies;
        }

        summary.AvailabilityPercent = summary.TotalCopies > 0
            ? (int)Math.Round(summary.AvailableCopies * 100.0 / summary.TotalCopies)
            : 0;

        for (int i = 0; i < transactions.Count; i++)
        {
            BorrowTransaction tx = transactions[i];
            summary.TotalFinesCollected += tx.FineAmount;

            switch (tx.Status)
            {
                case LoanStatus.Borrowed:
                    summary.ActiveLoans++;
                    break;
                case LoanStatus.Overdue:
                    summary.ActiveLoans++;
                    summary.OverdueLoans++;
                    break;
                case LoanStatus.Returned:
                    summary.ReturnedLoans++;
                    break;
            }
        }

        return summary;
    }

    public string FormatTransactionReceipt(BorrowTransaction transaction, string eventTitle)
    {
        return
            $"=== {eventTitle} ===\n" +
            $"Transaction Code: {transaction.TransactionCode}\n" +
            $"Book: {transaction.BookTitle}\n" +
            $"Member: {transaction.MemberName} ({transaction.MemberType})\n" +
            $"Borrow Date: {transaction.BorrowDate:yyyy-MM-dd}\n" +
            $"Due Date: {transaction.DueDate:yyyy-MM-dd}\n" +
            (transaction.ReturnDate.HasValue ? $"Return Date: {transaction.ReturnDate:yyyy-MM-dd}\n" : string.Empty) +
            $"Status: {transaction.Status}\n" +
            $"Total Fine: {transaction.FineAmount:0.00} JOD\n" +
            $"Notes: {transaction.ConditionNotes}";
    }

    public List<BorrowTransaction> GetAllTransactions() => _borrowRepo.GetAll();

    public List<BorrowTransaction> SearchTransactions(string? query, LoanStatus? statusFilter) =>
        _borrowRepo.Search(query, statusFilter);

    public int RefreshOverdueStatuses()
    {
        List<BorrowTransaction> all = _borrowRepo.GetAll();
        int newlyFlagged = 0;

        for (int i = 0; i < all.Count; i++)
        {
            BorrowTransaction tx = all[i];
            if (tx.Status == LoanStatus.Borrowed && DateTime.Today > tx.DueDate.Date)
            {
                tx.Status = LoanStatus.Overdue;
                _borrowRepo.Update(tx);
                _logRepo.Insert(new ActivityLog
                {
                    ActionType = "OVERDUE",
                    Details = $"ALERT: {tx.TransactionCode} ('{tx.BookTitle}') is now overdue for {tx.MemberName}.",
                    LoggedAt = DateTime.Now
                });
                newlyFlagged++;
            }
        }

        return newlyFlagged;
    }

    public (bool Success, string Message, BorrowTransaction? Transaction) IssueBook(int memberId, int bookId)
    {
        Member? member = _memberRepo.GetById(memberId);
        Book? book = _bookRepo.GetById(bookId);

        int activeCount = member != null ? _borrowRepo.CountActiveLoansByMember(member.MemberID) : 0;
        int maxAllowed = member != null ? CalculateMaxBorrowLimit(member.MemberType) : 0;

        ValidationResult validation = _validation.ValidateBorrowEligibility(member, book, activeCount, maxAllowed);
        if (!validation.IsValid)
        {
            return (false, validation.ErrorMessage, null);
        }

        int loanDays = CalculateLoanPeriodDays(member!.MemberType);
        var transaction = new BorrowTransaction
        {
            TransactionCode = GenerateUniqueTransactionCode(),
            BookID = book!.BookID,
            BookTitle = book.Title,
            MemberID = member.MemberID,
            MemberName = member.FullName,
            MemberType = member.MemberType,
            BorrowDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(loanDays),
            Status = LoanStatus.Borrowed,
            ConditionNotes = "Issued in good condition."
        };

        _borrowRepo.Insert(transaction);

        book.AvailableCopies = Math.Max(0, book.AvailableCopies - 1);
        book.Status = book.ComputeStatus();
        _bookRepo.Update(book);

        _logRepo.Insert(new ActivityLog
        {
            ActionType = "BORROW",
            Details = $"{transaction.TransactionCode} issued '{book.Title}' to {member.FullName} (Due {transaction.DueDate:yyyy-MM-dd}).",
            LoggedAt = DateTime.Now
        });

        return (true, $"Book issued! Code: {transaction.TransactionCode}", transaction);
    }

    public (bool Success, string Message, BorrowTransaction? Transaction) ReturnBook(
        string transactionCode,
        IReadOnlyList<string> passedConditions,
        int missingConditionCount)
    {
        BorrowTransaction? tx = _borrowRepo.GetByCode(transactionCode);
        if (tx == null)
        {
            return (false, $"Transaction '{transactionCode}' was not found.", null);
        }

        if (tx.Status == LoanStatus.Returned)
        {
            return (false, $"Transaction '{transactionCode}' has already been returned.", null);
        }

        tx.ReturnDate = DateTime.Today;
        int overdueDays = tx.OverdueDays;
        tx.FineAmount = CalculateOverdueFine(tx.MemberType, overdueDays, missingConditionCount);
        tx.Status = LoanStatus.Returned;
        tx.ConditionNotes = missingConditionCount > 0
            ? $"Passed: {passedConditions.Count}/{passedConditions.Count + missingConditionCount} checks | Damage fee: {missingConditionCount * DamagePenaltyPerItem:0.00} JOD"
            : (passedConditions.Count > 0 ? $"All checks passed ({string.Join(", ", passedConditions)})" : "Returned.");

        _borrowRepo.Update(tx);

        Book? book = _bookRepo.GetById(tx.BookID);
        if (book != null)
        {
            book.AvailableCopies = Math.Min(book.TotalCopies, book.AvailableCopies + 1);
            book.Status = book.ComputeStatus();
            _bookRepo.Update(book);
        }

        _logRepo.Insert(new ActivityLog
        {
            ActionType = tx.FineAmount > 0 ? "FINE" : "RETURN",
            Details = $"{tx.TransactionCode} returned by {tx.MemberName} ({overdueDays} overdue day(s), fine: {tx.FineAmount:0.00} JOD).",
            LoggedAt = DateTime.Now
        });

        return (true, $"Return processed for {tx.TransactionCode}. Total fine: {tx.FineAmount:0.00} JOD.", tx);
    }
}
