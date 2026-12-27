using Microsoft.EntityFrameworkCore;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

/// <summary>
/// EF Core implementation of <see cref="IRepository{TEntity}"/>, over one entity set.
/// </summary>
/// <typeparam name="TEntity">The entity this repository stores.</typeparam>
public class Repository<TEntity> : IRepository<TEntity>
    where TEntity : BaseEntity
{
    private readonly TajerBoxDbContext _context;

    public Repository(TajerBoxDbContext context)
    {
        _context = context;
    }

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<TEntity>().FindAsync([id], cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<TEntity>().ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<TEntity>().AddAsync(entity, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        _context.Set<TEntity>().Update(entity);
    }
}
