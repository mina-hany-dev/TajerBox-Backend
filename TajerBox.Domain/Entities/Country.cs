namespace TajerBox.Domain.Entities;

public class Country : BaseEntity
{
    protected Country()
    {
    }

    public Country(string name)
    {
        Name = name;
    }

    public string Name { get; private set; } = null!;
}
