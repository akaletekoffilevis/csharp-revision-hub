using Application;
using Domain;
using Infrastructure;
using Presentation;

Console.WriteLine("=== Architecture demos ===");
Console.WriteLine("1) Clean Architecture + DDD");
Console.WriteLine("2) MVVM");
Console.WriteLine("3) N-tier");
Console.WriteLine("4) Microservices (in-memory bus)");
Console.WriteLine("5) Folder structures (models)");
Console.Write("Choice: ");
var choice = Console.ReadLine();

if (choice == "1") await RunCleanArch();
else if (choice == "2") MvvmDemo.Run();
else if (choice == "3") NtierDemo.Run();
else if (choice == "4") MicroservicesDemo.Run();
else if (choice == "5") FolderStructures.Run();
else Console.WriteLine("Bye!");

static async Task RunCleanArch()
{
    var productRepo = new InMemoryRepository<Product>();
    var orderRepo = new InMemoryRepository<Order>();
    var uow = new InMemoryUnitOfWork();

    await productRepo.AddAsync(new Product(1, "Pen", new Money(1.5m, "EUR"), 100));
    await productRepo.AddAsync(new Product(2, "Notebook", new Money(5.0m, "EUR"), 50));
    await uow.SaveChangesAsync();

    var productService = new ProductService(productRepo);
    var orderService = new OrderService(productRepo, orderRepo, uow);

    Console.WriteLine("\nProducts:");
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
}