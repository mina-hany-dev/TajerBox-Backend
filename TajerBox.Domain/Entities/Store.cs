namespace TajerBox.Domain.Entities;

public class Store : BaseEntity
{
    protected Store()
    {
    }

    public Store(
        string name,
        string category,
        int sellerId,
        string description)
    {
        Name = name;
        Category = category;
        SellerId = sellerId;
        Description = description;
    }

    public string Name { get; private set; } = null!;

    public string Category { get; private set; } = null!;

    public int SellerId { get; private set; }

    public string Description { get; private set; } = null!;
}
