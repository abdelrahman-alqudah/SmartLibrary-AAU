using SmartLibrary.Models;

namespace SmartLibrary.Services;

public interface ILibraryValidationService
{
    ValidationResult ValidateBookInput(Book book, int? editingBookId);
    ValidationResult ValidateMemberInput(Member member, int? editingMemberId);
    ValidationResult ValidateBorrowEligibility(Member? member, Book? book, int activeLoansForMember, int maxAllowedLoans);
}
