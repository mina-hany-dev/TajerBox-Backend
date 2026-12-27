namespace TajerBox.Domain.Interfaces;

/// <summary>
/// One transaction boundary over the repositories. <see cref="SaveChangesAsync"/> commits the work
/// tracked since the last save; the transaction methods wrap several saves in one unit.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
