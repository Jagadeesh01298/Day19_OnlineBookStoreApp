using OnlineBookStoreApp.Models;

namespace OnlineBookStoreApp.Services
{
    public interface ICartService
    {
        List<CartItem> GetCartItems();

        void AddToCart(Book book);

        void RemoveFromCart(int bookId);

        void ClearCart();
    }
}