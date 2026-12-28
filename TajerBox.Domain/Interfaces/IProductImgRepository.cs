using TajerBox.Domain.Entities;

namespace TajerBox.Domain.Interfaces;

public interface IProductImgRepository : IRepository<ProductImg>
{
    Task<IReadOnlyList<ProductImg>> ListByProductIdAsync(int productId, CancellationToken cancellationToken = default);
}
