using TajerBox.Domain.Entities;

namespace TajerBox.Domain.Interfaces;

public interface ICountryRepository : IRepository<Country>
{
    void Remove(Country country);
}
