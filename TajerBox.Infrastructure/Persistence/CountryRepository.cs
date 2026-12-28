using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class CountryRepository : Repository<Country>, ICountryRepository
{
    private readonly TajerBoxDbContext _context;

    public CountryRepository(TajerBoxDbContext context)
        : base(context)
    {
        _context = context;
    }

    public void Remove(Country country)
    {
        _context.Countries.Remove(country);
    }
}
