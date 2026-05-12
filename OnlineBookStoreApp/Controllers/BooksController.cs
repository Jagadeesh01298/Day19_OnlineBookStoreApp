using Microsoft.AspNetCore.Mvc;
using OnlineBookStoreApp.Repositories;
using OnlineBookStoreApp.Services;

namespace OnlineBookStoreApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookRepository _bookRepository;
        private readonly ICartService _cartService;

        public BooksController(IBookRepository bookRepository, ICartService cartService)
        {
            _bookRepository = bookRepository;
            _cartService = cartService;
        }

        public IActionResult Index()
        {
            var books = _bookRepository.GetAllBooks();

            return View(books);
        }

        public IActionResult Details(int id)
        {
            var book = _bookRepository.GetBookById(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        public IActionResult AddToCart(int id)
        {
            var book = _bookRepository.GetBookById(id);

            if (book == null)
            {
                return NotFound();
            }

            _cartService.AddToCart(book);

            return RedirectToPage("/Cart/Index");
        }

        public IActionResult TestError()
        {
            throw new Exception("Testing global exception filter.");
        }
    }
}
