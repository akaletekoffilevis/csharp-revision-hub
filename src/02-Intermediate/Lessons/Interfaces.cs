namespace Intermediate.Lessons;

public interface IRepository<T>
{
    T? Get(int id);
    void Add(T item);
    IEnumerable<T> All();
}

public class InMemoryRepo<T> : IRepository<T> where T : class, new()
{
    private readonly Dictionary<int, T> _store = new();
    private int _next = 1;
    public T? Get(int id) => _store.TryGetValue(id, out var v) ? v : null;
    public void Add(T item) => _store[_next++] = item;
    public IEnumerable<T> All() => _store.Values;
}

public class Product { public string Name { get; set; } = ""; }

public static class Interfaces
{
    public static void Run()
    {
        Console.WriteLine("\n--- Interfaces ---");
        IRepository<Product> repo = new InMemoryRepo<Product>();
        repo.Add(new Product { Name = "Pen" });
        repo.Add(new Product { Name = "Book" });
        foreach (var p in repo.All()) Console.WriteLine(p.Name);
        Console.WriteLine("Get(1): " + repo.Get(1)?.Name);
    }
}