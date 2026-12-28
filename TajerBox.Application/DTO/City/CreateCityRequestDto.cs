namespace TajerBox.Application.DTO.City;

public class CreateCityRequestDto
{
    public string Name { get; set; } = string.Empty;

    public int CountryId { get; set; }
}
