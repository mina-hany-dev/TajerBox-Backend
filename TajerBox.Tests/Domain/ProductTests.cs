using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Product_carries_its_name_and_price()
    {
        var product = new Product(name: "T-Shirt", price: 199.99m);

        Assert.Equal("T-Shirt", product.Name);
        Assert.Equal(199.99m, product.Price);
    }
}
