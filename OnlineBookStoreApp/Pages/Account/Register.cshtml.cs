using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookStoreApp.Models;

namespace OnlineBookStoreApp.Pages.Account
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public RegisterViewModel RegisterData { get; set; } = new RegisterViewModel();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            HttpContext.Session.SetString("Username", RegisterData.Username);
            HttpContext.Session.SetString("Role", RegisterData.Role);

            return RedirectToAction("Index", "Books");
        }
    }
}