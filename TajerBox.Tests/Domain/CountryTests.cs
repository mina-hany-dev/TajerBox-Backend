using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class CountryTests
{
    [Fact]
    public void Country_carries_its_name()
    {
        var country = new Country("Egypt");

        Assert.Equal("Egypt", country.Name);
    }
}
