using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class ShippingRepository : Repository<Shipping>, IShippingRepository
{
    public ShippingRepository(TajerBoxDbContext context)
        : base(context)
    {
    }
}
