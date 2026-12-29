namespace TajerBox.Domain.Entities;

public class Store : BaseEntity
{
    protected Store()
    {
    }

    public Store(
        string name,
        int categoryId,
        int sellerId,
        string description,
        string? logo)
    {
        Name = name;
        CategoryId = categoryId;
        SellerId = sellerId;
        Description = description;
        Logo = logo;
    }

    public string Name { get; private set; } = null!;

    public int CategoryId { get; private set; }

    public Category? Category { get; private set; }

    public int SellerId { get; private set; }

    public Seller? Seller { get; private set; }

    public string Description { get; private set; } = null!;

    public string? Logo { get; private set; }
}
