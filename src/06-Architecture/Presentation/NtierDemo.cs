// --- DAL ---
namespace Dal
{
    public class ProductEntity { public int Id; public string Name = ""; public decimal Price; public int Stock; }
    public class ProductRepository
    {
        private readonly List<ProductEntity> _db = new() { new() { Id = 1, Name = "Pen", Price = 1.5m, Stock = 100 } };
        public ProductEntity? Get(int id) => _db.FirstOrDefault(p => p.Id == id);
        public void Update(ProductEntity p) { }
    }
}

// --- BLL ---
namespace Bll
{
    using Dal;
    public class ProductDto { public int Id; public string Name = ""; public decimal Price; public int Stock; }
    public class ProductService
    {
        private readonly Dal.ProductRepository _repo = new();
        public ProductDto? Get(int id)
        {
            var e = _repo.Get(id);
            if (e is null) return null;
            return new ProductDto { Id = e.Id, Name = e.Name, Price = e.Price, Stock = e.Stock };
        }
        public bool Sell(int id, int qty)
        {
            var e = _repo.Get(id);
            if (e is null || e.Stock < qty) return false;
            e.Stock -= qty; _repo.Update(e); return true;
        }
    }
}

// --- UI ---
public static class NtierDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== N-tier demo ===");
        var svc = new Bll.ProductService();
        var p = svc.Get(1)!;
        Console.WriteLine($"Product: {p.Name} stock={p.Stock}");
        Console.WriteLine("Selling 3...");
        Console.WriteLine(svc.Sell(1, 3) ? "OK" : "FAIL");
        Console.WriteLine($"Stock now: {svc.Get(1)!.Stock}");
    }
}