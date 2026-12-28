namespace TajerBox.Domain.Entities;

public class CartItem : BaseEntity
{
    protected CartItem()
    {
    }

    public CartItem(int cartId, int productId, int quantity)
    {
        CartId = cartId;
        ProductId = productId;
        Quantity = quantity;
        AddedAt = DateTime.UtcNow;
    }

    public int CartId { get; private set; }

    public int ProductId { get; private set; }

    public int Quantity { get; private set; }

    public DateTime AddedAt { get; private set; }

    public Cart? Cart { get; private set; }

    public Product? Product { get; private set; }
}
