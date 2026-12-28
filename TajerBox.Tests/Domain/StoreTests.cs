using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class StoreTests
{
    [Fact]
    public void Store_carries_its_columns_and_its_seller()
    {
        var store = new Store(
            name: "Mina Store",
            category: "Fashion",
            sellerId: 7,
            description: "Clothes and shoes");

        Assert.Equal("Mina Store", store.Name);
        Assert.Equal("Fashion", store.Category);
        Assert.Equal(7, store.SellerId);
        Assert.Equal("Clothes and shoes", store.Description);
    }
}
