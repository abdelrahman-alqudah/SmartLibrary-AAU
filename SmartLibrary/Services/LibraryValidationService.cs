using SmartLibrary.Data;
using SmartLibrary.Models;

namespace SmartLibrary.Services;

/// <summary>
/// Centralizes input validation and borrowing eligibility rules using explicit if / else-if / else statements.
/// </summary>
public sealed class LibraryValidationService : ILibraryValidationService
{
    private readonly IBookRepository _bookRepo;
    private readonly IMemberRepository _memberRepo;

    public LibraryValidationService(IBookRepository bookRepo, IMemberRepository memberRepo)
    {
        _bookRepo = bookRepo;
        _memberRepo = memberRepo;
    }

    public ValidationResult ValidateBookInput(Book book, int? editingBookId)
    {
        if (string.IsNullOrWhiteSpace(book.ISBN) || book.ISBN.Trim().Length < 5)
        {
            return ValidationResult.Fail("ISBN is required (minimum 5 characters).", nameof(book.ISBN));
        }
        else if (_bookRepo.IsbnExists(book.ISBN, editingBookId))
        {
            return ValidationResult.Fail($"A book with ISBN '{book.ISBN.Trim()}' already exists.", nameof(book.ISBN));
        }

        if (string.IsNullOrWhiteSpace(book.Title) || book.Title.Trim().Length < 2)
        {
            return ValidationResult.Fail("Book title is required (minimum 2 characters).", nameof(book.Title));
        }

        if (string.IsNullOrWhiteSpace(book.Author) || book.Author.Trim().Length < 2)
        {
            return ValidationResult.Fail("Author name is required (minimum 2 characters).", nameof(book.Author));
        }

        if (book.PublishYear < 1800 || book.PublishYear > DateTime.Today.Year + 1)
        {
            return ValidationResult.Fail($"Publish year must be between 1800 and {DateTime.Today.Year + 1}.", nameof(book.PublishYear));
        }

        if (book.TotalCopies < 1 || book.TotalCopies > 500)
        {
            return ValidationResult.Fail("Total copies must be between 1 and 500.", nameof(book.TotalCopies));
        }

        if (string.IsNullOrWhiteSpace(book.ShelfLocation))
        {
            return ValidationResult.Fail("Shelf location is required (e.g., CS-A1).", nameof(book.ShelfLocation));
        }

        return ValidationResult.Success();
    }

    public ValidationResult ValidateMemberInput(Member member, int? editingMemberId)
    {
        if (string.IsNullOrWhiteSpace(member.UniversityID) || member.UniversityID.Trim().Length < 4)
        {
            return ValidationResult.Fail("University ID is required (minimum 4 characters).", nameof(member.UniversityID));
        }
        else if (_memberRepo.UniversityIdExists(member.UniversityID, editingMemberId))
        {
            return ValidationResult.Fail($"Member with University ID '{member.UniversityID.Trim()}' already exists.", nameof(member.UniversityID));
        }

        if (string.IsNullOrWhiteSpace(member.FullName) || member.FullName.Trim().Length < 3)
        {
            return ValidationResult.Fail("Full name is required (minimum 3 characters).", nameof(member.FullName));
        }

        if (string.IsNullOrWhiteSpace(member.Email) || !member.Email.Contains('@') || !member.Email.Contains('.'))
        {
            return ValidationResult.Fail("Please enter a valid email address (e.g., student@aau.edu.jo).", nameof(member.Email));
        }

        if (string.IsNullOrWhiteSpace(member.Phone) || member.Phone.Trim().Length < 7)
        {
            return ValidationResult.Fail("Please enter a valid phone number (minimum 7 digits).", nameof(member.Phone));
        }

        return ValidationResult.Success();
    }

    public ValidationResult ValidateBorrowEligibility(
        Member? member,
        Book? book,
        int activeLoansForMember,
        int maxAllowedLoans)
    {
        if (member == null)
        {
            return ValidationResult.Fail("Please select a library member.", nameof(member));
        }
        else if (!member.IsActive)
        {
            return ValidationResult.Fail($"Member '{member.FullName}' is suspended/inactive and cannot borrow books.", nameof(member));
        }

        if (book == null)
        {
            return ValidationResult.Fail("Please select a book from the catalog.", nameof(book));
        }
        else if (book.IsReferenceOnly)
        {
            return ValidationResult.Fail($"'{book.Title}' is marked Reference-Only and cannot leave the library.", nameof(book));
        }
        else if (book.AvailableCopies <= 0)
        {
            return ValidationResult.Fail($"No copies of '{book.Title}' are currently available on the shelf.", nameof(book));
        }

        if (activeLoansForMember >= maxAllowedLoans)
        {
            return ValidationResult.Fail(
                $"{member.FullName} ({member.MemberType}) has reached the maximum borrowing limit of {maxAllowedLoans} active book(s).",
                nameof(member));
        }

        return ValidationResult.Success();
    }
}
