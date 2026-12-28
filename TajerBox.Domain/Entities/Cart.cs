namespace TajerBox.Domain.Entities;

public class Cart : BaseEntity
{
    protected Cart()
    {
    }

    public Cart(int userId)
    {
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
    }

    public int UserId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? LastUpdate { get; private set; }

    public User? User { get; private set; }
}
