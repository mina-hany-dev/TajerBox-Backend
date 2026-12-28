using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class StoreTests
{
    [Fact]
    public void Store_carries_its_columns_and_its_seller()
    {
        var store = new Store(
            name: "Mina Store",
            categoryId: 4,
            sellerId: 7,
            description: "Clothes and shoes",
            logo: null);

        Assert.Equal("Mina Store", store.Name);
        Assert.Equal(4, store.CategoryId);
        Assert.Equal(7, store.SellerId);
        Assert.Equal("Clothes and shoes", store.Description);
        Assert.Null(store.Logo);
    }
}
