namespace TajerBox.Domain.Entities;

public class Shipping : BaseEntity
{
    protected Shipping()
    {
    }

    public Shipping(string cityName, decimal price, int storeId)
    {
        CityName = cityName;
        Price = price;
        StoreId = storeId;
    }

    public string CityName { get; private set; } = null!;

    public decimal Price { get; private set; }

    public int StoreId { get; private set; }
}
