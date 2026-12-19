using CleanCatalog.Domain;

namespace CleanCatalog.Infrastructure.Persistence;

internal sealed class Repository<TEntity>(CatalogContext context) : IRepository<TEntity>
    where TEntity : Entity
{
    public async Task<TEntity?> FindAsync(int id, CancellationToken cancellationToken) =>
        await context.Set<TEntity>().FindAsync([id], cancellationToken);

    public void Add(TEntity entity) => context.Add(entity);

    public void Remove(TEntity entity) => context.Remove(entity);

    public Task SaveAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
