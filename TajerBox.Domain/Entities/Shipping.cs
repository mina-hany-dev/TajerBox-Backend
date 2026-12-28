namespace TajerBox.Domain.Entities;

public class Shipping : BaseEntity
{
    protected Shipping()
    {
    }

    public Shipping(int cityId, string cityName, decimal price, int storeId)
    {
        CityId = cityId;
        CityName = cityName;
        Price = price;
        StoreId = storeId;
    }

    public int CityId { get; private set; }

    public string CityName { get; private set; } = null!;

    public decimal Price { get; private set; }

    public int StoreId { get; private set; }

    public City? City { get; private set; }

    public Store? Store { get; private set; }
}
