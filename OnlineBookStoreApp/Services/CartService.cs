using System.Text.Json;
using OnlineBookStoreApp.Models;

namespace OnlineBookStoreApp.Services
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private const string CartSessionKey = "CartItems";

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public List<CartItem> GetCartItems()
        {
            string? cartJson = _httpContextAccessor.HttpContext?.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        public void AddToCart(Book book)
        {
            List<CartItem> cartItems = GetCartItems();

            CartItem? existingItem = cartItems.FirstOrDefault(c => c.BookId == book.Id);

            if (existingItem == null)
            {
                cartItems.Add(new CartItem
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Price = book.Price,
                    Quantity = 1
                });
            }
            else
            {
                existingItem.Quantity++;
            }

            SaveCart(cartItems);
        }

        public void RemoveFromCart(int bookId)
        {
            List<CartItem> cartItems = GetCartItems();

            CartItem? item = cartItems.FirstOrDefault(c => c.BookId == bookId);

            if (item != null)
            {
                cartItems.Remove(item);
            }

            SaveCart(cartItems);
        }

        public void ClearCart()
        {
            _httpContextAccessor.HttpContext?.Session.Remove(CartSessionKey);
        }

        private void SaveCart(List<CartItem> cartItems)
        {
            string cartJson = JsonSerializer.Serialize(cartItems);

            _httpContextAccessor.HttpContext?.Session.SetString(CartSessionKey, cartJson);
        }
    }
}
