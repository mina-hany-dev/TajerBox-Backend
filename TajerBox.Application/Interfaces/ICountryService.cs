using TajerBox.Application.Countries;

namespace TajerBox.Application.Interfaces;

public interface ICountryService
{
    Task<CreateCountryResult> CreateAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
