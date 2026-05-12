namespace OnlineBookStoreApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public string Username { get; set; } = string.Empty;

        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; }
    }
}
