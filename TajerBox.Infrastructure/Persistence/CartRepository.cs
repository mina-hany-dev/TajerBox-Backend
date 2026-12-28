using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class CartRepository : Repository<Cart>, ICartRepository
{
    public CartRepository(TajerBoxDbContext context)
        : base(context)
    {
    }
}
