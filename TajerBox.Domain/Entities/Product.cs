namespace TajerBox.Domain.Entities;

public class Product : BaseEntity
{
    protected Product()
    {
    }

    public Product(string name, decimal price, int storeId)
    {
        Name = name;
        Price = price;
        StoreId = storeId;
    }

    public string Name { get; private set; } = null!;

    public decimal Price { get; private set; }

    public int StoreId { get; private set; }

    public Store? Store { get; private set; }
}
