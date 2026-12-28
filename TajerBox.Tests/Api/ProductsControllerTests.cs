using Microsoft.AspNetCore.Authorization;
using TajerBox.Api.Controllers;

namespace TajerBox.Tests.Api;

public class ProductsControllerTests
{
    [Fact]
    public void Creating_a_product_requires_a_seller()
    {
        var method = typeof(ProductsController).GetMethod("Create");

        var attribute = Assert.Single(method!.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>());

        Assert.Equal("SellerOnly", attribute.Policy);
    }

    [Fact]
    public void Listing_and_reading_products_need_an_authenticated_user_only()
    {
        var method = typeof(ProductsController).GetMethod("GetAll");

        Assert.Empty(method!.GetCustomAttributes(typeof(AuthorizeAttribute), true));
    }
}
