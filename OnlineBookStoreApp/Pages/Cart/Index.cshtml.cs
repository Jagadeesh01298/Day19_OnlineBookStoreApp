using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookStoreApp.Models;
using OnlineBookStoreApp.Services;

namespace OnlineBookStoreApp.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly ICartService _cartService;

        public IndexModel(ICartService cartService)
        {
            _cartService = cartService;
        }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        public decimal TotalAmount { get; set; }

        public void OnGet()
        {
            LoadCart();
        }

        public IActionResult OnPostRemove(int bookId)
        {
            _cartService.RemoveFromCart(bookId);

            return RedirectToPage();
        }

        private void LoadCart()
        {
            CartItems = _cartService.GetCartItems();

            TotalAmount = CartItems.Sum(i => i.Total);
        }
    }
}
