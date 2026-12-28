using TajerBox.Domain.Entities;

namespace TajerBox.Domain.Interfaces;

public interface ICityRepository : IRepository<City>
{
    void Remove(City city);
}
