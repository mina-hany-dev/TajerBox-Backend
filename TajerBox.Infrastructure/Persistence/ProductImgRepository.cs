using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class ProductImgRepository : Repository<ProductImg>, IProductImgRepository
{
    public ProductImgRepository(TajerBoxDbContext context)
        : base(context)
    {
    }
}
