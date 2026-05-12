using Microsoft.AspNetCore.Mvc;
using OnlineBookStoreApp.Filters;
using OnlineBookStoreApp.Models;
using OnlineBookStoreApp.Services;

namespace OnlineBookStoreApp.Controllers
{
    [ServiceFilter(typeof(CustomAuthenticationFilter))]
    public class OrdersController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IAuthService _authService;

        public OrdersController(ICartService cartService, IAuthService authService)
        {
            _cartService = cartService;
            _authService = authService;
        }

        public IActionResult Summary()
        {
            List<CartItem> cartItems = _cartService.GetCartItems();

            if (!cartItems.Any())
            {
                TempData["Message"] = "Your cart is empty.";
                return RedirectToPage("/Cart/Index");
            }

            Order order = new Order
            {
                OrderId = new Random().Next(1000, 9999),
                Username = _authService.GetUsername() ?? "Guest",
                Items = cartItems,
                TotalAmount = cartItems.Sum(i => i.Total),
                OrderDate = DateTime.Now
            };

            return View(order);
        }

        public IActionResult Confirmation()
        {
            _cartService.ClearCart();

            ViewBag.Message = "Your order has been placed successfully.";

            return View();
        }
    }
}
