using SmartLibrary.Models;

namespace SmartLibrary.Services;

public interface IBookService
{
    List<Book> GetAllBooks();
    List<Book> SearchBooks(string? query, BookCategory? categoryFilter);
    Book? GetBookById(int bookId);
    (bool Success, string Message) AddBook(Book book);
    (bool Success, string Message) UpdateBook(Book book);
    (bool Success, string Message) DeleteBook(int bookId);
}
