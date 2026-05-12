using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookStoreApp.Models;
using OnlineBookStoreApp.Repositories;

namespace OnlineBookStoreApp.Pages.Admin
{
    public class AddBookModel : PageModel
    {
        private readonly IBookRepository _bookRepository;

        public AddBookModel(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        [BindProperty]
        public Book Book { get; set; } = new Book();

        public IActionResult OnGet()
        {
            string? role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            string? role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _bookRepository.AddBook(Book);

            return RedirectToAction("Index", "Books");
        }
    }
}
