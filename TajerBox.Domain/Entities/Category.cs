namespace TajerBox.Domain.Entities;

public class Category : BaseEntity
{
    protected Category()
    {
    }

    public Category(string name)
    {
        Name = name;
        CreatedAt = DateTime.UtcNow;
    }

    public string Name { get; private set; } = null!;

    public DateTime CreatedAt { get; private set; }
}
