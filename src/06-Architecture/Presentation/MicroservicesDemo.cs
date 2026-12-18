using System.Collections.Concurrent;

namespace Presentation;

// --- Shared contract (events) ---
public record OrderCreatedEvent(int OrderId, int ProductId, int Quantity);

// --- In-memory message bus ---
public class EventBus
{
    private readonly ConcurrentDictionary<Type, List<Delegate>> _subs = new();
    public void Subscribe<T>(Action<T> handler) => _subs.GetOrAdd(typeof(T), _ => new()).Add(new Action<object>(e => handler((T)e)));
    public void Publish<T>(T evt) { if (_subs.TryGetValue(typeof(T), out var hs)) foreach (var h in hs) ((Action<object>)h)(evt!); }
}

// --- Catalog service ---
public class CatalogService
{
    private readonly Dictionary<int, int> _stock = new() { [1] = 100 };
    public CatalogService(EventBus bus)
    {
        bus.Subscribe<OrderCreatedEvent>(e =>
        {
            if (_stock.TryGetValue(e.ProductId, out var s)) { _stock[e.ProductId] = s - e.Quantity; Console.WriteLine($"[Catalog] stock updated: product {e.ProductId} -> {_stock[e.ProductId]}"); }
        });
    }
    public int GetStock(int id) => _stock.TryGetValue(id, out var s) ? s : 0;
}

// --- Ordering service ---
public class OrderingService
{
    private readonly EventBus _bus;
    private int _nextId = 1;
    public OrderingService(EventBus bus) => _bus = bus;
    public void CreateOrder(int productId, int qty)
    {
        var id = _nextId++;
        Console.WriteLine($"[Ordering] order {id} created: product {productId} x{qty}");
        _bus.Publish(new OrderCreatedEvent(id, productId, qty));
    }
}

public static class MicroservicesDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== Microservices demo (in-memory bus) ===");
        var bus = new EventBus();
        var catalog = new CatalogService(bus);
        var ordering = new OrderingService(bus);
        Console.WriteLine($"Initial stock product 1: {catalog.GetStock(1)}");
        ordering.CreateOrder(1, 5);
        Console.WriteLine($"Final stock product 1: {catalog.GetStock(1)}");
    }
}