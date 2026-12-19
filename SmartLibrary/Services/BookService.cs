using SmartLibrary.Data;
using SmartLibrary.Models;

namespace SmartLibrary.Services;

/// <summary>
/// Manages catalog CRUD operations and inventory integrity rules.
/// </summary>
public sealed class BookService : IBookService
{
    private readonly IBookRepository _bookRepo;
    private readonly IBorrowRepository _borrowRepo;
    private readonly IActivityLogRepository _logRepo;
    private readonly ILibraryValidationService _validation;

    public BookService(
        IBookRepository bookRepo,
        IBorrowRepository borrowRepo,
        IActivityLogRepository logRepo,
        ILibraryValidationService validation)
    {
        _bookRepo = bookRepo;
        _borrowRepo = borrowRepo;
        _logRepo = logRepo;
        _validation = validation;
    }

    public List<Book> GetAllBooks() => _bookRepo.GetAll();

    public List<Book> SearchBooks(string? query, BookCategory? categoryFilter) =>
        _bookRepo.Search(query, categoryFilter);

    public Book? GetBookById(int bookId) => _bookRepo.GetById(bookId);

    public (bool Success, string Message) AddBook(Book book)
    {
        ValidationResult validation = _validation.ValidateBookInput(book, editingBookId: null);
        if (!validation.IsValid)
        {
            return (false, validation.ErrorMessage);
        }

        book.ISBN = book.ISBN.Trim();
        book.Title = book.Title.Trim();
        book.Author = book.Author.Trim();
        book.ShelfLocation = book.ShelfLocation.Trim().ToUpperInvariant();
        book.AvailableCopies = book.TotalCopies;
        book.Status = book.ComputeStatus();

        _bookRepo.Insert(book);
        _logRepo.Insert(new ActivityLog
        {
            ActionType = "CATALOG",
            Details = $"Added book '{book.Title}' ({book.TotalCopies} copies, shelf {book.ShelfLocation}).",
            LoggedAt = DateTime.Now
        });

        return (true, $"Book '{book.Title}' added to catalog.");
    }

    public (bool Success, string Message) UpdateBook(Book book)
    {
        Book? existing = _bookRepo.GetById(book.BookID);
        if (existing == null)
        {
            return (false, "Selected book was not found in the catalog.");
        }

        ValidationResult validation = _validation.ValidateBookInput(book, editingBookId: book.BookID);
        if (!validation.IsValid)
        {
            return (false, validation.ErrorMessage);
        }

        int activeLoans = _borrowRepo.CountActiveLoansByBook(book.BookID);
        if (book.TotalCopies < activeLoans)
        {
            return (false, $"Total copies ({book.TotalCopies}) cannot be less than currently borrowed copies ({activeLoans}).");
        }

        if (book.IsReferenceOnly && activeLoans > 0)
        {
            return (false, $"Cannot mark '{book.Title}' as Reference-Only while {activeLoans} copy/copies are currently borrowed.");
        }

        book.ISBN = book.ISBN.Trim();
        book.Title = book.Title.Trim();
        book.Author = book.Author.Trim();
        book.ShelfLocation = book.ShelfLocation.Trim().ToUpperInvariant();
        book.AvailableCopies = book.TotalCopies - activeLoans;
        book.Status = book.ComputeStatus();

        _bookRepo.Update(book);
        _logRepo.Insert(new ActivityLog
        {
            ActionType = "CATALOG",
            Details = $"Updated book '{book.Title}' ({book.AvailableCopies}/{book.TotalCopies} available).",
            LoggedAt = DateTime.Now
        });

        return (true, $"Book '{book.Title}' updated successfully.");
    }

    public (bool Success, string Message) DeleteBook(int bookId)
    {
        Book? existing = _bookRepo.GetById(bookId);
        if (existing == null)
        {
            return (false, "Selected book was not found.");
        }

        int activeLoans = _borrowRepo.CountActiveLoansByBook(bookId);
        if (activeLoans > 0)
        {
            return (false, $"Cannot delete '{existing.Title}' because {activeLoans} copy/copies are currently borrowed.");
        }

        _bookRepo.Delete(bookId);
        _logRepo.Insert(new ActivityLog
        {
            ActionType = "WARNING",
            Details = $"Removed book '{existing.Title}' (ISBN: {existing.ISBN}) from catalog.",
            LoggedAt = DateTime.Now
        });

        return (true, $"Book '{existing.Title}' deleted.");
    }
}
