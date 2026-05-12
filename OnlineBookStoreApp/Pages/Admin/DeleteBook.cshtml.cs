using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookStoreApp.Models;
using OnlineBookStoreApp.Repositories;

namespace OnlineBookStoreApp.Pages.Admin
{
    public class DeleteBookModel : PageModel
    {
        private readonly IBookRepository _bookRepository;

        public DeleteBookModel(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public Book Book { get; set; } = new Book();

        public IActionResult OnGet(int id)
        {
            string? role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            Book? existingBook = _bookRepository.GetBookById(id);

            if (existingBook == null)
            {
                return NotFound();
            }

            Book = existingBook;

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            string? role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            _bookRepository.DeleteBook(id);

            return RedirectToAction("Index", "Books");
        }
    }
}
