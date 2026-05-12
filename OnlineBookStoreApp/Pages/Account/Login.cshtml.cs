using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookStoreApp.Models;

namespace OnlineBookStoreApp.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginViewModel LoginData { get; set; } = new LoginViewModel();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (LoginData.Username == "admin" && LoginData.Password == "admin123")
            {
                HttpContext.Session.SetString("Username", "admin");
                HttpContext.Session.SetString("Role", "Admin");

                return RedirectToAction("Index", "Books");
            }

            if (LoginData.Username == "user" && LoginData.Password == "password")
            {
                HttpContext.Session.SetString("Username", "user");
                HttpContext.Session.SetString("Role", "User");

                return RedirectToAction("Index", "Books");
            }

            ModelState.AddModelError("", "Invalid username or password.");

            return Page();
        }
    }
}