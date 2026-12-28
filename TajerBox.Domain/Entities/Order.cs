using TajerBox.Domain.Enums;

namespace TajerBox.Domain.Entities;

public class Order : BaseEntity
{
    protected Order()
    {
    }

    public Order(int cartId, OrderStatus status, decimal totalPrice, PaymentMethod paymentMethod)
    {
        CartId = cartId;
        Status = status;
        TotalPrice = totalPrice;
        PaymentMethod = paymentMethod;
        CreatedAt = DateTime.UtcNow;
    }

    public int CartId { get; private set; }

    public OrderStatus Status { get; private set; }

    public decimal TotalPrice { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public PaymentMethod PaymentMethod { get; private set; }

    public Cart? Cart { get; private set; }
}
