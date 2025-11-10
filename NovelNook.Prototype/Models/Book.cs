namespace NovelNook.Prototype.Models
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public decimal Price { get; set; }
        public int StockLevel { get; set; }
        public int LowStockThreshold { get; set; } = 5;
        public bool IsLowStock => StockLevel <= LowStockThreshold;
    }
}