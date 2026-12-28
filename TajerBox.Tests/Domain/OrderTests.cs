using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Domain;

public class OrderTests
{
    [Fact]
    public void Order_carries_its_columns()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var order = new Order(
            cartId: 3,
            status: OrderStatus.Pending,
            totalPrice: 250.75m,
            paymentMethod: PaymentMethod.InstaPay);

        Assert.Equal(3, order.CartId);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(250.75m, order.TotalPrice);
        Assert.Equal(PaymentMethod.InstaPay, order.PaymentMethod);
        Assert.InRange(order.CreatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void The_order_and_payment_enums_carry_the_values_defined_so_far()
    {
        Assert.Equal(
            new[] { OrderStatus.Pending, OrderStatus.Declined, OrderStatus.Approved, OrderStatus.InShip },
            Enum.GetValues<OrderStatus>());

        Assert.Equal(
            new[] { PaymentMethod.VodafoneCash, PaymentMethod.InstaPay, PaymentMethod.CashOnDelivery },
            Enum.GetValues<PaymentMethod>());
    }
}
