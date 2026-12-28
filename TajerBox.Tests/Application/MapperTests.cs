using TajerBox.Application.Mapping;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Application;

public class MapperTests
{
    [Fact]
    public void Category_maps_to_its_dto()
    {
        var category = new Category("Fashion");

        var dto = Mapper.ToCategoryDto(category);

        Assert.Equal(category.Name, dto.Name);
        Assert.Equal(category.CreatedAt, dto.CreatedAt);
        Assert.Equal(category.Id, dto.Id);
    }

    [Fact]
    public void Category_list_maps_every_item()
    {
        var categories = new List<Category> { new Category("Fashion"), new Category("Food") };

        var dtos = Mapper.ToCategoryDtos(categories);

        Assert.Equal(2, dtos.Count);
        Assert.Equal("Fashion", dtos[0].Name);
        Assert.Equal("Food", dtos[1].Name);
    }

    [Fact]
    public void User_maps_to_the_registered_dto_without_the_password_hash()
    {
        var user = new User("Mina", "mina@example.com", "+201024704847", "Egypt", Gender.Male, "hashed", UserType.User);

        var dto = Mapper.ToRegisteredUserDto(user);

        Assert.Equal(user.PublicId, dto.PublicId);
        Assert.Equal("mina@example.com", dto.Email);
        Assert.Equal(Gender.Male, dto.Gender);
    }

    [Fact]
    public void Token_pair_maps_its_values()
    {
        var expiry = new DateTime(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);

        var dto = Mapper.ToTokenPairDto("access", "refresh", expiry);

        Assert.Equal("access", dto.AccessToken);
        Assert.Equal("refresh", dto.RefreshToken);
        Assert.Equal(expiry, dto.RefreshTokenExpiryTime);
    }

    [Fact]
    public void Product_maps_to_its_dto()
    {
        var product = new Product("T-Shirt", 199.99m, 6);

        var dto = Mapper.ToProductDto(product);

        Assert.Equal(product.Id, dto.Id);
        Assert.Equal("T-Shirt", dto.Name);
        Assert.Equal(199.99m, dto.Price);
    }

    [Fact]
    public void Product_list_maps_every_item()
    {
        var products = new List<Product> { new Product("T-Shirt", 199.99m, 6), new Product("Hoodie", 349.00m, 6) };

        var dtos = Mapper.ToProductDtos(products);

        Assert.Equal(2, dtos.Count);
        Assert.Equal("T-Shirt", dtos[0].Name);
        Assert.Equal("Hoodie", dtos[1].Name);
    }

    [Fact]
    public void Product_details_map_their_images()
    {
        var product = new Product("T-Shirt", 199.99m, 6);
        var images = new List<ProductImg>
        {
            new ProductImg("https://cdn.example.com/one.png", product.Id),
            new ProductImg("https://cdn.example.com/two.png", product.Id)
        };

        var dto = Mapper.ToProductDetailsDto(product, images);

        Assert.Equal(product.Id, dto.Id);
        Assert.Equal("T-Shirt", dto.Name);
        Assert.Equal(2, dto.Images.Count);
        Assert.Equal("https://cdn.example.com/one.png", dto.Images[0].ImgLink);
        Assert.Equal(images[0].UploadAt, dto.Images[0].UploadAt);
    }

    [Fact]
    public void Country_maps_to_its_dto()
    {
        var country = new Country("Egypt");

        var dto = Mapper.ToCountryDto(country);

        Assert.Equal(country.Id, dto.Id);
        Assert.Equal("Egypt", dto.Name);
    }

    [Fact]
    public void City_maps_to_its_dto()
    {
        var city = new City("Cairo", 3);

        var dto = Mapper.ToCityDto(city);

        Assert.Equal(city.Id, dto.Id);
        Assert.Equal("Cairo", dto.Name);
        Assert.Equal(3, dto.CountryId);
    }
}
