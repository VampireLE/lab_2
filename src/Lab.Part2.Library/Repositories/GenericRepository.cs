using Lab.Part2.Library.Data;
using Lab.Part2.Library.Domain;
using Microsoft.EntityFrameworkCore;

namespace Lab.Part2.Library.Repositories;

public class GenericRepository<T> : IRepository<T>, IRepositoryAsync<T>
    where T : class, IHasIntId
{
    protected LibraryDbContext Context { get; }
    protected DbSet<T> Set { get; }

    public GenericRepository(LibraryDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public virtual T GetById(int id) =>
        Set.Find(id) ?? throw new KeyNotFoundException($"Сущность {typeof(T).Name} с Id={id} не найдена.");

    public virtual IEnumerable<T> GetAll() => Set.AsNoTracking().AsEnumerable();

    public virtual void Add(T entity) => Set.Add(entity);

    public virtual void Update(T entity) => Set.Update(entity);

    public virtual void Delete(int id)
    {
        var entity = Set.Find(id);
        if (entity is not null)
            Set.Remove(entity);
    }

    public virtual async Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await Set.FindAsync(new object[] { id }, cancellationToken).ConfigureAwait(false);
        return entity ?? throw new KeyNotFoundException($"Сущность {typeof(T).Name} с Id={id} не найдена.");
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);

    public virtual Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        Set.Add(entity);
        return Task.CompletedTask;
    }

    public virtual Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        Set.Update(entity);
        return Task.CompletedTask;
    }

    public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await Set.FindAsync(new object[] { id }, cancellationToken).ConfigureAwait(false);
        if (entity is not null)
            Set.Remove(entity);
    }
}
