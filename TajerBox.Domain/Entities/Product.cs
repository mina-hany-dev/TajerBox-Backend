namespace TajerBox.Domain.Entities;

public class Product : BaseEntity
{
    protected Product()
    {
    }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public string Name { get; private set; } = null!;

    public decimal Price { get; private set; }
}
