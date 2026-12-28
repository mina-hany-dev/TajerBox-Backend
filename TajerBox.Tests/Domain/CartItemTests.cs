using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class CartItemTests
{
    [Fact]
    public void CartItem_carries_its_columns()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var cartItem = new CartItem(cartId: 4, productId: 9, quantity: 2);

        Assert.Equal(4, cartItem.CartId);
        Assert.Equal(9, cartItem.ProductId);
        Assert.Equal(2, cartItem.Quantity);
        Assert.InRange(cartItem.AddedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void CartItem_is_an_entity()
    {
        Assert.True(typeof(BaseEntity).IsAssignableFrom(typeof(CartItem)));
    }
}
