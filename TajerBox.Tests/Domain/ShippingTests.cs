using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class ShippingTests
{
    [Fact]
    public void Shipping_carries_its_columns_and_its_store()
    {
        var shipping = new Shipping(cityName: "Cairo", price: 45.50m, storeId: 7);

        Assert.Equal("Cairo", shipping.CityName);
        Assert.Equal(45.50m, shipping.Price);
        Assert.Equal(7, shipping.StoreId);
    }
}
