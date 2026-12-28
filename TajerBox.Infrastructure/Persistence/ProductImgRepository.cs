using Microsoft.EntityFrameworkCore;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class ProductImgRepository : Repository<ProductImg>, IProductImgRepository
{
    private readonly TajerBoxDbContext _context;

    public ProductImgRepository(TajerBoxDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ProductImg>> ListByProductIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        return await _context.ProductImgs
            .Where(image => image.ProductId == productId)
            .ToListAsync(cancellationToken);
    }
}
