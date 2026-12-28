using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class CityRepository : Repository<City>, ICityRepository
{
    public CityRepository(TajerBoxDbContext context)
        : base(context)
    {
    }
}
