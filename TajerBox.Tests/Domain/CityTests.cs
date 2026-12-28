using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class CityTests
{
    [Fact]
    public void City_carries_its_name_and_its_country()
    {
        var city = new City(name: "Cairo", countryId: 5);

        Assert.Equal("Cairo", city.Name);
        Assert.Equal(5, city.CountryId);
    }
}
