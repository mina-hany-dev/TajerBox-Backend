using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class CartItemTests
{
    [Fact]
    public void CartItem_carries_only_its_identity_for_now()
    {
        var properties = typeof(CartItem).GetProperties();

        var property = Assert.Single(properties);
        Assert.Equal("Id", property.Name);
    }

    [Fact]
    public void CartItem_is_an_entity()
    {
        Assert.True(typeof(BaseEntity).IsAssignableFrom(typeof(CartItem)));
    }
}
