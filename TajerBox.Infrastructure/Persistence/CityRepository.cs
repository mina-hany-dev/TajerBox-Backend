using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class CityRepository : Repository<City>, ICityRepository
{
    private readonly TajerBoxDbContext _context;

    public CityRepository(TajerBoxDbContext context)
        : base(context)
    {
        _context = context;
    }

    public void Remove(City city)
    {
        _context.Cities.Remove(city);
    }
}
