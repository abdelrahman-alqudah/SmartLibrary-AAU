using SmartLibrary.Models;

namespace SmartLibrary.Data;

public interface IBookRepository
{
    List<Book> GetAll();
    Book? GetById(int bookId);
    List<Book> Search(string? query, BookCategory? categoryFilter);
    bool IsbnExists(string isbn, int? excludeBookId = null);
    int Insert(Book book);
    void Update(Book book);
    void Delete(int bookId);
}
