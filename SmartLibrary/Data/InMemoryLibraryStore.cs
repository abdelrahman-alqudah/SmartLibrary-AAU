using SmartLibrary.Models;

namespace SmartLibrary.Data;

/// <summary>
/// Phase 2 in-memory repository implementing all four library repository contracts with seeded AAU data.
/// Designed so ADO.NET SQL Server LocalDB repositories can replace it cleanly in Phase 3 without changing Services or Views.
/// </summary>
public sealed class InMemoryLibraryStore :
    IBookRepository,
    IMemberRepository,
    IBorrowRepository,
    IActivityLogRepository
{
    private readonly List<Book> _books = [];
    private readonly List<Member> _members = [];
    private readonly List<BorrowTransaction> _transactions = [];
    private readonly List<ActivityLog> _logs = [];

    private int _nextBookId = 1;
    private int _nextMemberId = 1;
    private int _nextLogId = 1;

    public InMemoryLibraryStore()
    {
        SeedInitialData();
    }

    private void SeedInitialData()
    {
        // 8 academic books spanning all 6 categories (including 1 reference-only volume)
        AddSeedBook("978-0-13-468599-1", "Effective C# Programming", "Bill Wagner", BookCategory.ComputerScience, 2023, 5, 4, "CS-A1", false);
        AddSeedBook("978-0-262-04630-5", "Introduction to Algorithms", "Thomas H. Cormen", BookCategory.ComputerScience, 2022, 4, 2, "CS-A2", false);
        AddSeedBook("978-0-13-409341-3", "Digital Design & Architecture", "M. Morris Mano", BookCategory.Engineering, 2021, 3, 2, "EN-B1", false);
        AddSeedBook("978-1-285-74155-0", "Calculus: Early Transcendentals", "James Stewart", BookCategory.Mathematics, 2020, 6, 6, "MA-C1", false);
        AddSeedBook("978-0-14-044913-6", "World Classic Literature Anthology", "Various Authors", BookCategory.Literature, 2019, 3, 3, "LI-D2", false);
        AddSeedBook("978-0-19-538275-4", "History of Islamic Science", "George Saliba", BookCategory.History, 2018, 2, 2, "HI-E1", false);
        AddSeedBook("978-0-321-97361-0", "University Physics with Modern Physics", "Hugh D. Young", BookCategory.Science, 2021, 4, 4, "SC-F1", false);
        AddSeedBook("978-0-07-352332-3", "AAU Reference Encyclopedia of CS", "Editorial Board", BookCategory.ComputerScience, 2024, 2, 2, "REF-01", true);

        // 5 realistic AAU members
        AddSeedMember("202410100", "Abd Elrahman Alqudah", MemberType.Student, "a.alqudah@aau.edu.jo", "079-100-2401", true, DateTime.Today.AddMonths(-8));
        AddSeedMember("202520385", "Rayan Dahdooly", MemberType.Student, "r.dahdooly@aau.edu.jo", "079-203-8512", true, DateTime.Today.AddMonths(-6));
        AddSeedMember("FAC-1042", "Dr. Amr Atef Abd EL-Mageed", MemberType.Faculty, "a.atef@aau.edu.jo", "079-550-1042", true, DateTime.Today.AddYears(-3));
        AddSeedMember("STF-3018", "Eng. Lina Haddad", MemberType.Staff, "l.haddad@aau.edu.jo", "079-612-3018", true, DateTime.Today.AddYears(-2));
        AddSeedMember("202411209", "Omar Al-Khatib", MemberType.Student, "o.khatib@aau.edu.jo", "078-441-1209", true, DateTime.Today.AddMonths(-4));

        // 4 initial borrow transactions (2 active Borrowed, 1 Overdue, 1 Returned)
        _transactions.Add(new BorrowTransaction
        {
            TransactionCode = "LIB-2026-1001",
            BookID = 1,
            BookTitle = _books[0].Title,
            MemberID = 1,
            MemberName = _members[0].FullName,
            MemberType = _members[0].MemberType,
            BorrowDate = DateTime.Today.AddDays(-5),
            DueDate = DateTime.Today.AddDays(9),
            Status = LoanStatus.Borrowed,
            ConditionNotes = "Issued in good condition."
        });

        _transactions.Add(new BorrowTransaction
        {
            TransactionCode = "LIB-2026-1002",
            BookID = 3,
            BookTitle = _books[2].Title,
            MemberID = 3,
            MemberName = _members[2].FullName,
            MemberType = _members[2].MemberType,
            BorrowDate = DateTime.Today.AddDays(-10),
            DueDate = DateTime.Today.AddDays(20),
            Status = LoanStatus.Borrowed,
            ConditionNotes = "Faculty extended loan."
        });

        // Already overdue so alerts and progressive fine preview work immediately
        _transactions.Add(new BorrowTransaction
        {
            TransactionCode = "LIB-2026-1003",
            BookID = 2,
            BookTitle = _books[1].Title,
            MemberID = 5,
            MemberName = _members[4].FullName,
            MemberType = _members[4].MemberType,
            BorrowDate = DateTime.Today.AddDays(-32),
            DueDate = DateTime.Today.AddDays(-18),
            Status = LoanStatus.Overdue,
            ConditionNotes = "Overdue reminder pending."
        });

        _transactions.Add(new BorrowTransaction
        {
            TransactionCode = "LIB-2026-1000",
            BookID = 2,
            BookTitle = _books[1].Title,
            MemberID = 2,
            MemberName = _members[1].FullName,
            MemberType = _members[1].MemberType,
            BorrowDate = DateTime.Today.AddDays(-24),
            DueDate = DateTime.Today.AddDays(-10),
            ReturnDate = DateTime.Today.AddDays(-8),
            FineAmount = 1.00m,
            Status = LoanStatus.Returned,
            ConditionNotes = "Cover Intact, All Pages Complete, Barcode Readable, No Water/Pen Damage"
        });

        // Sync AvailableCopies against active unreturned loans (Books 1, 2, 3 each have 1 active loan)
        for (int i = 0; i < _books.Count; i++)
        {
            int activeLoans = CountActiveLoansByBook(_books[i].BookID);
            _books[i].AvailableCopies = Math.Max(0, _books[i].TotalCopies - activeLoans);
            _books[i].Status = _books[i].ComputeStatus();
        }

        // 5 initial activity logs
        Insert(new ActivityLog { ActionType = "SYSTEM", Details = "Smart Library Management System initialized (Phase 2 GUI & In-Memory Store).", LoggedAt = DateTime.Now.AddMinutes(-45) });
        Insert(new ActivityLog { ActionType = "BORROW", Details = "LIB-2026-1001 issued 'Effective C# Programming' to Abd Elrahman Alqudah.", LoggedAt = DateTime.Now.AddMinutes(-32) });
        Insert(new ActivityLog { ActionType = "BORROW", Details = "LIB-2026-1002 issued 'Digital Design & Architecture' to Dr. Amr Atef Abd EL-Mageed.", LoggedAt = DateTime.Now.AddMinutes(-24) });
        Insert(new ActivityLog { ActionType = "OVERDUE", Details = "ALERT: LIB-2026-1003 ('Introduction to Algorithms') is 18 days overdue for Omar Al-Khatib.", LoggedAt = DateTime.Now.AddMinutes(-15) });
        Insert(new ActivityLog { ActionType = "RETURN", Details = "LIB-2026-1000 returned by Rayan Dahdooly (Late fine collected: 1.00 JOD).", LoggedAt = DateTime.Now.AddMinutes(-5) });
    }

    private void AddSeedBook(
        string isbn, string title, string author, BookCategory category,
        int year, int totalCopies, int availableCopies, string shelf, bool isRefOnly)
    {
        var book = new Book
        {
            BookID = _nextBookId++,
            ISBN = isbn,
            Title = title,
            Author = author,
            Category = category,
            PublishYear = year,
            TotalCopies = totalCopies,
            AvailableCopies = availableCopies,
            ShelfLocation = shelf,
            IsReferenceOnly = isRefOnly
        };
        book.Status = book.ComputeStatus();
        _books.Add(book);
    }

    private void AddSeedMember(
        string universityId, string fullName, MemberType type,
        string email, string phone, bool isActive, DateTime joinedDate)
    {
        _members.Add(new Member
        {
            MemberID = _nextMemberId++,
            UniversityID = universityId,
            FullName = fullName,
            MemberType = type,
            Email = email,
            Phone = phone,
            IsActive = isActive,
            JoinedDate = joinedDate
        });
    }

    // ==================== IBookRepository ====================

    List<Book> IBookRepository.GetAll() => _books.OrderBy(b => b.BookID).ToList();

    Book? IBookRepository.GetById(int bookId) => _books.FirstOrDefault(b => b.BookID == bookId);

    List<Book> IBookRepository.Search(string? query, BookCategory? categoryFilter)
    {
        string q = (query ?? string.Empty).Trim();
        return _books
            .Where(b =>
                (!categoryFilter.HasValue || b.Category == categoryFilter.Value) &&
                (q.Length == 0 ||
                 b.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 b.Author.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 b.ISBN.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 b.ShelfLocation.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(b => b.BookID)
            .ToList();
    }

    public bool IsbnExists(string isbn, int? excludeBookId = null)
    {
        string clean = isbn.Trim();
        return _books.Any(b =>
            string.Equals(b.ISBN, clean, StringComparison.OrdinalIgnoreCase) &&
            (!excludeBookId.HasValue || b.BookID != excludeBookId.Value));
    }

    public int Insert(Book book)
    {
        book.BookID = _nextBookId++;
        book.Status = book.ComputeStatus();
        _books.Add(book);
        return book.BookID;
    }

    public void Update(Book book)
    {
        Book? existing = _books.FirstOrDefault(b => b.BookID == book.BookID);
        if (existing == null) return;

        existing.ISBN = book.ISBN;
        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Category = book.Category;
        existing.PublishYear = book.PublishYear;
        existing.TotalCopies = book.TotalCopies;
        existing.AvailableCopies = book.AvailableCopies;
        existing.ShelfLocation = book.ShelfLocation;
        existing.IsReferenceOnly = book.IsReferenceOnly;
        existing.Status = existing.ComputeStatus();
    }

    void IBookRepository.Delete(int bookId)
    {
        _books.RemoveAll(b => b.BookID == bookId);
    }

    // ==================== IMemberRepository ====================

    List<Member> IMemberRepository.GetAll() => _members.OrderBy(m => m.MemberID).ToList();

    Member? IMemberRepository.GetById(int memberId) => _members.FirstOrDefault(m => m.MemberID == memberId);

    List<Member> IMemberRepository.Search(string? query, MemberType? typeFilter, bool activeOnly)
    {
        string q = (query ?? string.Empty).Trim();
        return _members
            .Where(m =>
                (!typeFilter.HasValue || m.MemberType == typeFilter.Value) &&
                (!activeOnly || m.IsActive) &&
                (q.Length == 0 ||
                 m.FullName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 m.UniversityID.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 m.Email.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(m => m.MemberID)
            .ToList();
    }

    public bool UniversityIdExists(string universityId, int? excludeMemberId = null)
    {
        string clean = universityId.Trim();
        return _members.Any(m =>
            string.Equals(m.UniversityID, clean, StringComparison.OrdinalIgnoreCase) &&
            (!excludeMemberId.HasValue || m.MemberID != excludeMemberId.Value));
    }

    public int Insert(Member member)
    {
        member.MemberID = _nextMemberId++;
        _members.Add(member);
        return member.MemberID;
    }

    public void Update(Member member)
    {
        Member? existing = _members.FirstOrDefault(m => m.MemberID == member.MemberID);
        if (existing == null) return;

        existing.UniversityID = member.UniversityID;
        existing.FullName = member.FullName;
        existing.MemberType = member.MemberType;
        existing.Email = member.Email;
        existing.Phone = member.Phone;
        existing.IsActive = member.IsActive;
    }

    void IMemberRepository.Delete(int memberId)
    {
        _members.RemoveAll(m => m.MemberID == memberId);
    }

    // ==================== IBorrowRepository ====================

    List<BorrowTransaction> IBorrowRepository.GetAll() =>
        _transactions.OrderByDescending(t => t.BorrowDate).ThenByDescending(t => t.TransactionCode).ToList();

    BorrowTransaction? IBorrowRepository.GetByCode(string transactionCode) =>
        _transactions.FirstOrDefault(t => string.Equals(t.TransactionCode, transactionCode.Trim(), StringComparison.OrdinalIgnoreCase));

    List<BorrowTransaction> IBorrowRepository.Search(string? query, LoanStatus? statusFilter)
    {
        string q = (query ?? string.Empty).Trim();
        return _transactions
            .Where(t =>
                (!statusFilter.HasValue || t.Status == statusFilter.Value) &&
                (q.Length == 0 ||
                 t.TransactionCode.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 t.BookTitle.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 t.MemberName.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(t => t.BorrowDate)
            .ThenByDescending(t => t.TransactionCode)
            .ToList();
    }

    public bool TransactionCodeExists(string transactionCode) =>
        _transactions.Any(t => string.Equals(t.TransactionCode, transactionCode.Trim(), StringComparison.OrdinalIgnoreCase));

    public int CountActiveLoansByMember(int memberId) =>
        _transactions.Count(t => t.MemberID == memberId && t.Status != LoanStatus.Returned);

    public int CountActiveLoansByBook(int bookId) =>
        _transactions.Count(t => t.BookID == bookId && t.Status != LoanStatus.Returned);

    public void Insert(BorrowTransaction transaction)
    {
        _transactions.Add(transaction);
    }

    public void Update(BorrowTransaction transaction)
    {
        BorrowTransaction? existing = _transactions.FirstOrDefault(t =>
            string.Equals(t.TransactionCode, transaction.TransactionCode, StringComparison.OrdinalIgnoreCase));
        if (existing == null) return;

        existing.ReturnDate = transaction.ReturnDate;
        existing.FineAmount = transaction.FineAmount;
        existing.ConditionNotes = transaction.ConditionNotes;
        existing.Status = transaction.Status;
    }

    // ==================== IActivityLogRepository ====================

    public List<ActivityLog> GetRecent(int maxCount = 60) =>
        _logs.OrderByDescending(l => l.LoggedAt).ThenByDescending(l => l.LogID).Take(Math.Clamp(maxCount, 1, 500)).ToList();

    public void Insert(ActivityLog log)
    {
        log.LogID = _nextLogId++;
        _logs.Add(log);
    }
}
