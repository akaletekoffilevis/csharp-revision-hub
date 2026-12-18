using Domain;

namespace Application;

public record ProductDto(int Id, string Name, decimal Price, string Currency, int Stock);
public record CreateOrderRequest(int ProductId, int Quantity);

public class ProductService
{
    private readonly IRepository<Product> _repo;
    public ProductService(IRepository<Product> repo) => _repo = repo;

    public async Task<IReadOnlyList<ProductDto>> ListAsync()
    {
        var items = await _repo.ListAsync();
        return items.Select(p => new ProductDto(p.Id, p.Name, p.Price.Amount, p.Price.Currency, p.Stock)).ToList();
    }
}

public class OrderService
{
    private readonly IRepository<Product> _productRepo;
    private readonly IRepository<Order> _orderRepo;
    private readonly IUnitOfWork _uow;
    public OrderService(IRepository<Product> productRepo, IRepository<Order> orderRepo, IUnitOfWork uow)
    { _productRepo = productRepo; _orderRepo = orderRepo; _uow = uow; }

    public async Task<Order> CreateOrderAsync(IEnumerable<CreateOrderRequest> items)
    {
        var order = new Order(new Random().Next(1000, 9999));
        foreach (var it in items)
        {
            var product = await _productRepo.GetByIdAsync(it.ProductId)
                ?? throw new KeyNotFoundException($"Product {it.ProductId} not found");
            order.AddItem(product, it.Quantity);
        }
        await _orderRepo.AddAsync(order);
        await _uow.SaveChangesAsync();
        return order;
    }
}