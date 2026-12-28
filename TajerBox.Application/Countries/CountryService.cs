using TajerBox.Application.Countries;
using TajerBox.Application.Interfaces;
using TajerBox.Application.Mapping;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Application.Countries;

public class CountryService : ICountryService
{
    private readonly ICountryRepository _countries;
    private readonly IUnitOfWork _unitOfWork;

    public CountryService(ICountryRepository countries, IUnitOfWork unitOfWork)
    {
        _countries = countries;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateCountryResult> CreateAsync(string name, CancellationToken cancellationToken = default)
    {
        var trimmedName = name?.Trim() ?? string.Empty;

        if (trimmedName.Length == 0)
        {
            return new CreateCountryResult(CreateCountryStatus.InvalidName, null);
        }

        var country = new Country(trimmedName);

        await _countries.AddAsync(country, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateCountryResult(CreateCountryStatus.Created, Mapper.ToCountryDto(country));
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var country = await _countries.GetByIdAsync(id, cancellationToken);

        if (country is null)
        {
            return false;
        }

        _countries.Remove(country);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
