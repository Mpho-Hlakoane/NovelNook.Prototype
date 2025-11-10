using NovelNook.Prototype.Models;

namespace NovelNook.Prototype.Services
{
    public class MockDataService
    {
        public List<Book> GetBooks() => new() {
      new() { ISBN="9780001", Title="Quiet Fire", Author="A. Stone", Genre="Fiction", Price=249.00M, StockLevel=3 },
      new() { ISBN="9780002", Title="Systems Thinking", Author="E. Ng", Genre="Non-Fiction", Price=299.00M, StockLevel=18 },
      new() { ISBN="9780003", Title="Azure Patterns", Author="M. Khoza", Genre="Tech", Price=459.00M, StockLevel=5 }
    };
        public List<Event> GetEvents() => new() {
      new() { EventId=1, Title="Author Talk: A. Stone", Description="In-store Q&A", Date=DateTime.Today.AddDays(10), IsOnline=false },
      new() { EventId=2, Title="Live Stream: Cloud Books", Description="Online reading", Date=DateTime.Today.AddDays(20), IsOnline=true }
    };
        public List<Supplier> GetSuppliers() => new() {
      new() { SupplierId=1, Name="PageWide Distributors", ContactInfo="orders@pagewide.com", PromotionNote="Buy 20 get 10% off" }
    };
    }
}
