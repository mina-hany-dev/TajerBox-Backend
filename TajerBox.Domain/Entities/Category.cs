namespace TajerBox.Domain.Entities;

public class Category : BaseEntity
{
    protected Category()
    {
    }

    public Category(string name)
    {
        Name = name;
    }

    public string Name { get; private set; } = null!;
}
