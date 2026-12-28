using TajerBox.Application.Cities;
using TajerBox.Application.Interfaces;
using TajerBox.Application.Mapping;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Application.Cities;

public class CityService : ICityService
{
    private readonly ICityRepository _cities;
    private readonly ICountryRepository _countries;
    private readonly IUnitOfWork _unitOfWork;

    public CityService(
        ICityRepository cities,
        ICountryRepository countries,
        IUnitOfWork unitOfWork)
    {
        _cities = cities;
        _countries = countries;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateCityResult> CreateAsync(
        string name,
        int countryId,
        CancellationToken cancellationToken = default)
    {
        var trimmedName = name?.Trim() ?? string.Empty;

        if (trimmedName.Length == 0)
        {
            return new CreateCityResult(CreateCityStatus.InvalidName, null);
        }

        var country = await _countries.GetByIdAsync(countryId, cancellationToken);

        if (country is null)
        {
            return new CreateCityResult(CreateCityStatus.CountryNotFound, null);
        }

        var city = new City(trimmedName, countryId);

        await _cities.AddAsync(city, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateCityResult(CreateCityStatus.Created, Mapper.ToCityDto(city));
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var city = await _cities.GetByIdAsync(id, cancellationToken);

        if (city is null)
        {
            return false;
        }

        _cities.Remove(city);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
