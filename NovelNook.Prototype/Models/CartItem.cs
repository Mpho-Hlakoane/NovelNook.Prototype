namespace NovelNook.Prototype.Models
{
    public class CartItem
    {
        public Book Book { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => Book.Price * Quantity;
    }
}