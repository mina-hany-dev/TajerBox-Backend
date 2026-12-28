using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class CountryRepository : Repository<Country>, ICountryRepository
{
    public CountryRepository(TajerBoxDbContext context)
        : base(context)
    {
    }
}
