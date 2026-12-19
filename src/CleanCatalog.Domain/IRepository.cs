namespace CleanCatalog.Domain;

/// <summary>The writing side. Changes are stored together by <see cref="SaveAsync"/>.</summary>
public interface IRepository<TEntity>
    where TEntity : Entity
{
    Task<TEntity?> FindAsync(int id, CancellationToken cancellationToken);

    void Add(TEntity entity);

    void Remove(TEntity entity);

    Task SaveAsync(CancellationToken cancellationToken);
}
