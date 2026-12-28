using TajerBox.Application.DTO.Country;

namespace TajerBox.Application.Countries;

public class CreateCountryResult
{
    public CreateCountryResult(CreateCountryStatus status, CountryDto? country)
    {
        Status = status;
        Country = country;
    }

    public CreateCountryStatus Status { get; }

    public CountryDto? Country { get; }
}
