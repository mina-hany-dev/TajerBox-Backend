using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class CartItemRepository : Repository<CartItem>, ICartItemRepository
{
    public CartItemRepository(TajerBoxDbContext context)
        : base(context)
    {
    }
}
