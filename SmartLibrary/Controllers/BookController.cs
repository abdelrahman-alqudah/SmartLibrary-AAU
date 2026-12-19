using SmartLibrary.Models;
using SmartLibrary.Services;

namespace SmartLibrary.Controllers;

/// <summary>
/// MVC Controller mediating between BookCatalogForm and BookService.
/// </summary>
public sealed class BookController
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    public List<Book> LoadAllBooks() => _bookService.GetAllBooks();

    public List<Book> SearchBooks(string? query, BookCategory? categoryFilter) =>
        _bookService.SearchBooks(query, categoryFilter);

    public (bool Success, string Message) AddBook(Book book) =>
        _bookService.AddBook(book);

    public (bool Success, string Message) UpdateBook(Book book) =>
        _bookService.UpdateBook(book);

    public (bool Success, string Message) DeleteBook(int bookId) =>
        _bookService.DeleteBook(bookId);
}
