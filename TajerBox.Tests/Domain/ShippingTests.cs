using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class ShippingTests
{
    [Fact]
    public void Shipping_carries_its_columns_and_its_city_and_store()
    {
        var shipping = new Shipping(cityId: 2, cityName: "Cairo", price: 45.50m, storeId: 7);

        Assert.Equal(2, shipping.CityId);
        Assert.Equal("Cairo", shipping.CityName);
        Assert.Equal(45.50m, shipping.Price);
        Assert.Equal(7, shipping.StoreId);
    }
}
