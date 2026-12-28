using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Product_carries_its_name_price_and_store()
    {
        var product = new Product(name: "T-Shirt", price: 199.99m, storeId: 6);

        Assert.Equal("T-Shirt", product.Name);
        Assert.Equal(199.99m, product.Price);
        Assert.Equal(6, product.StoreId);
    }
}
