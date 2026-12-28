namespace TajerBox.Domain.Entities;

public class City : BaseEntity
{
    protected City()
    {
    }

    public City(string name, int countryId)
    {
        Name = name;
        CountryId = countryId;
    }

    public string Name { get; private set; } = null!;

    public int CountryId { get; private set; }

    public Country? Country { get; private set; }
}
