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
}
