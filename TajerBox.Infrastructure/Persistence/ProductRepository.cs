using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(TajerBoxDbContext context)
        : base(context)
    {
    }
}
