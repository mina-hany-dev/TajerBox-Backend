using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class StoreDetailsRepository : Repository<StoreDetails>, IStoreDetailsRepository
{
    public StoreDetailsRepository(TajerBoxDbContext context)
        : base(context)
    {
    }
}
