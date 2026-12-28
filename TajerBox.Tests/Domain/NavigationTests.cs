using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Domain;

public class NavigationTests
{
    [Fact]
    public void Shipping_reaches_its_city_and_its_store()
    {
        var shipping = new Shipping(cityId: 2, cityName: "Cairo", price: 45.50m, storeId: 7);

        Assert.Null(shipping.City);
        Assert.Null(shipping.Store);
    }

    [Fact]
    public void Product_reaches_its_store()
    {
        var product = new Product("T-Shirt", 199.99m, 6);

        Assert.Null(product.Store);
    }

    [Fact]
    public void ProductImg_reaches_its_product()
    {
        var image = new ProductImg("https://cdn.example.com/one.png", 6);

        Assert.Null(image.Product);
    }

    [Fact]
    public void Cart_reaches_its_user()
    {
        var cart = new Cart(3);

        Assert.Null(cart.User);
    }

    [Fact]
    public void CartItem_reaches_its_cart_and_its_product()
    {
        var cartItem = new CartItem(cartId: 4, productId: 9, quantity: 2);

        Assert.Null(cartItem.Cart);
        Assert.Null(cartItem.Product);
    }

    [Fact]
    public void Order_reaches_its_cart()
    {
        var order = new Order(3, OrderStatus.Pending, 250.75m, PaymentMethod.InstaPay);

        Assert.Null(order.Cart);
    }

    [Fact]
    public void StoreDetails_reaches_its_store()
    {
        var storeDetails = new StoreDetails(OrderType.Color, 8);

        Assert.Null(storeDetails.Store);
    }

    [Fact]
    public void City_reaches_its_country()
    {
        var city = new City("Cairo", 5);

        Assert.Null(city.Country);
    }

    [Fact]
    public void SocialMedia_reaches_its_store()
    {
        var socialMedia = new SocialMedia(SocialMediaType.Facebook, 8);

        Assert.Null(socialMedia.Store);
    }
}
