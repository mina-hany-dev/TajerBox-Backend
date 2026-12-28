using TajerBox.Domain.Enums;

namespace TajerBox.Domain.Entities;

public class StoreDetails : BaseEntity
{
    protected StoreDetails()
    {
    }

    public StoreDetails(OrderType orderType, int storeId)
    {
        OrderType = orderType;
        StoreId = storeId;
    }

    public OrderType OrderType { get; private set; }

    public int StoreId { get; private set; }

    public Store? Store { get; private set; }
}
