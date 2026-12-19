using SmartLibrary.Controllers;
using SmartLibrary.Data;
using SmartLibrary.Services;
using SmartLibrary.Views;

namespace SmartLibrary;

internal static class Program
{
    /// <summary>
    /// Composition root wiring Data Layer -> Service Layer -> MVC Controllers -> WinForms Views.
    /// Phase 2 uses InMemoryLibraryStore; Phase 3 swaps in SQL Server LocalDB ADO.NET repositories.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Data Layer
        var store = new InMemoryLibraryStore();
        IBookRepository bookRepository = store;
        IMemberRepository memberRepository = store;
        IBorrowRepository borrowRepository = store;
        IActivityLogRepository logRepository = store;

        // Service Layer
        ILibraryValidationService validationService = new LibraryValidationService(bookRepository, memberRepository);
        IBookService bookService = new BookService(bookRepository, borrowRepository, logRepository, validationService);
        IMemberService memberService = new MemberService(memberRepository, borrowRepository, logRepository, validationService);
        IBorrowService borrowService = new BorrowService(bookRepository, memberRepository, borrowRepository, logRepository, validationService);

        // MVC Controllers
        var mainController = new MainDashboardController(bookService, memberService, borrowService, logRepository);
        var bookController = new BookController(bookService);
        var memberController = new MemberController(memberService);
        var borrowController = new BorrowController(borrowService, bookService, memberService);

        // Views
        var mainForm = new MainDashboardForm(
            mainController,
            initialCategory => new BookCatalogForm(bookController, initialCategory),
            () => new MemberManagerForm(memberController),
            txCode => new BorrowReturnForm(borrowController, txCode));

        Application.Run(mainForm);
    }
}
