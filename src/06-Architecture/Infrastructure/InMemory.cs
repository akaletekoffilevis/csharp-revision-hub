using Domain;

namespace Infrastructure;

public class InMemoryRepository<T> : IRepository<T> where T : Entity<int>
{
    private readonly List<T> _store = new();
    public Task<T?> GetByIdAsync(int id) => Task.FromResult(_store.FirstOrDefault(e => EqualityComparer<int>.Default.Equals(e.Id, id)));
    public Task<IReadOnlyList<T>> ListAsync() => Task.FromResult((IReadOnlyList<T>)_store.ToList());
    public Task AddAsync(T entity) { _store.Add(entity); return Task.CompletedTask; }
}

public class InMemoryUnitOfWork : IUnitOfWork
{
    public Task<int> SaveChangesAsync() => Task.FromResult(1);
}