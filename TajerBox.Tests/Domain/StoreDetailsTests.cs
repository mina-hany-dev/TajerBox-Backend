using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Domain;

public class StoreDetailsTests
{
    [Fact]
    public void StoreDetails_carries_its_order_type_and_its_store()
    {
        var storeDetails = new StoreDetails(orderType: OrderType.Color, storeId: 8);

        Assert.Equal(OrderType.Color, storeDetails.OrderType);
        Assert.Equal(8, storeDetails.StoreId);
    }
}
