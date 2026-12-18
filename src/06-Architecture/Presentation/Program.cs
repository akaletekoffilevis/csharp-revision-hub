using Application;
using Domain;
using Infrastructure;

// Composition root (DI by hand for clarity)
var productRepo = new InMemoryRepository<Product>();
var orderRepo = new InMemoryRepository<Order>();
var uow = new InMemoryUnitOfWork();

// seed
await productRepo.AddAsync(new Product(1, "Pen", new Money(1.5m, "EUR"), 100));
await productRepo.AddAsync(new Product(2, "Notebook", new Money(5.0m, "EUR"), 50));
await uow.SaveChangesAsync();

var productService = new ProductService(productRepo);
var orderService = new OrderService(productRepo, orderRepo, uow);

Console.WriteLine("=== Clean Architecture + DDD demo ===");
Console.WriteLine("Products:");
foreach (var p in await productService.ListAsync())
    Console.WriteLine($"  {p.Id}. {p.Name} - {p.Price} {p.Currency} (stock {p.Stock})");

Console.WriteLine("\nCreating order: 2 Pens + 1 Notebook");
var order = await orderService.CreateOrderAsync(new[]
{
    new CreateOrderRequest(1, 2),
    new CreateOrderRequest(2, 1),
});
Console.WriteLine($"Order #{order.Id} total = {order.Total.Amount} {order.Total.Currency}");
Console.WriteLine("Remaining stock:");
foreach (var p in await productService.ListAsync())
    Console.WriteLine($"  {p.Name}: {p.Stock}");