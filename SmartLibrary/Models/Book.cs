namespace SmartLibrary.Models;

/// <summary>
/// Represents a book record in the Smart Library catalog.
/// </summary>
public sealed class Book
{
    public int BookID { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public BookCategory Category { get; set; }
    public int PublishYear { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public string ShelfLocation { get; set; } = string.Empty;
    public bool IsReferenceOnly { get; set; }
    public BookStatus Status { get; set; }

    public int BorrowedCopies => Math.Max(0, TotalCopies - AvailableCopies);

    public string DisplayLabel => IsReferenceOnly
        ? $"{Title} [REF ONLY] ({Author})"
        : $"{Title} ({AvailableCopies}/{TotalCopies} avail.)";

    public static string FormatCategory(BookCategory category)
    {
        return category switch
        {
            BookCategory.ComputerScience => "Computer Science",
            _ => category.ToString()
        };
    }

    public BookStatus ComputeStatus()
    {
        if (IsReferenceOnly) return BookStatus.ReferenceOnly;
        if (AvailableCopies <= 0) return BookStatus.CheckedOut;
        if (AvailableCopies == 1) return BookStatus.LowStock;
        return BookStatus.Available;
    }
}

