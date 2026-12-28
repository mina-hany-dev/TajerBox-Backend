using TajerBox.Application.Cities;

namespace TajerBox.Application.Interfaces;

public interface ICityService
{
    Task<CreateCityResult> CreateAsync(
        string name,
        int countryId,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
