using TajerBox.Application.DTO.City;

namespace TajerBox.Application.Cities;

public class CreateCityResult
{
    public CreateCityResult(CreateCityStatus status, CityDto? city)
    {
        Status = status;
        City = city;
    }

    public CreateCityStatus Status { get; }

    public CityDto? City { get; }
}
