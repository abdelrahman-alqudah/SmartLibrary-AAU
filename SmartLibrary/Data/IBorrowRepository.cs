using SmartLibrary.Models;

namespace SmartLibrary.Data;

public interface IBorrowRepository
{
    List<BorrowTransaction> GetAll();
    BorrowTransaction? GetByCode(string transactionCode);
    List<BorrowTransaction> Search(string? query, LoanStatus? statusFilter);
    bool TransactionCodeExists(string transactionCode);
    int CountActiveLoansByMember(int memberId);
    int CountActiveLoansByBook(int bookId);
    void Insert(BorrowTransaction transaction);
    void Update(BorrowTransaction transaction);
}
