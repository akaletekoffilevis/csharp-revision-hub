namespace Domain;

// Value object
public record Money(decimal Amount, string Currency)
{
    public Money Add(Money other)
    {
        if (Currency != other.Currency) throw new InvalidOperationException("Currency mismatch");
        return this with { Amount = Amount + other.Amount };
    }
}

// Entity base with identity
public abstract class Entity<TId>
{
    public TId Id { get; protected set; } = default!;
    public override bool Equals(object? obj) => obj is Entity<TId> e && EqualityComparer<TId>.Default.Equals(Id, e.Id);
    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}

public class Product : Entity<int>
{
    public string Name { get; private set; } = "";
    public Money Price { get; private set; } = new(0, "EUR");
    public int Stock { get; private set; }

    private Product() { }
    public Product(int id, string name, Money price, int stock)
    {
        Id = id; Name = name; Price = price; Stock = stock;
    }

    public void DecreaseStock(int qty)
    {
        if (qty > Stock) throw new InvalidOperationException("Not enough stock");
        Stock -= qty;
    }
}

public class OrderItem
{
    public Product Product { get; }
    public int Quantity { get; }
    public Money LineTotal => new(Product.Price.Amount * Quantity, Product.Price.Currency);
    public OrderItem(Product product, int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("qty>0");
        Product = product; Quantity = quantity;
    }
}

public class Order : Entity<int>
{
    private readonly List<OrderItem> _items = new();
    public IReadOnlyList<OrderItem> Items => _items;
    public Money Total => _items.Aggregate(new Money(0, "EUR"), (acc, i) => acc.Add(i.LineTotal));
    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    private Order() { }
    public Order(int id) => Id = id;

    public void AddItem(Product p, int qty)
    {
        p.DecreaseStock(qty);
        _items.Add(new OrderItem(p, qty));
    }
}

// Repository interfaces (ports)
public interface IRepository<T> where T : Entity<int>
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> ListAsync();
    Task AddAsync(T entity);
}

public interface IUnitOfWork { Task<int> SaveChangesAsync(); }