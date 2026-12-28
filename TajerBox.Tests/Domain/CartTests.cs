using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class CartTests
{
    [Fact]
    public void Cart_carries_its_user_and_creation_time()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var cart = new Cart(userId: 5);

        Assert.Equal(5, cart.UserId);
        Assert.InRange(cart.CreatedAt, before, DateTime.UtcNow);
        Assert.Null(cart.LastUpdate);
    }
}
