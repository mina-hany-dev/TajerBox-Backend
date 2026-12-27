using TajerBox.Domain.Entities;

namespace TajerBox.Domain.Interfaces;

/// <summary>
/// Persistence contract for one entity type. The infrastructure layer implements it; the domain and
/// the layers above it depend on this interface, never on the implementation.
/// </summary>
/// <typeparam name="TEntity">The entity this repository stores.</typeparam>
public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Update(TEntity entity);
}
