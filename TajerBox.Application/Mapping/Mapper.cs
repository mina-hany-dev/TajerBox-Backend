using TajerBox.Application.DTO.Auth;
using TajerBox.Application.DTO.Category;
using TajerBox.Domain.Entities;

namespace TajerBox.Application.Mapping;

public static class Mapper
{
    public static CategoryDto ToCategoryDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            CreatedAt = category.CreatedAt
        };
    }

    public static IReadOnlyList<CategoryDto> ToCategoryDtos(IReadOnlyList<Category> categories)
    {
        return categories.Select(ToCategoryDto).ToList();
    }

    public static RegisteredUserDto ToRegisteredUserDto(User user)
    {
        return new RegisteredUserDto
        {
            PublicId = user.PublicId,
            FirstName = user.FirstName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Country = user.Country,
            Gender = user.Gender,
            CreatedAt = user.CreatedAt
        };
    }

    public static TokenPairDto ToTokenPairDto(string accessToken, string refreshToken, DateTime refreshTokenExpiryTime)
    {
        return new TokenPairDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            RefreshTokenExpiryTime = refreshTokenExpiryTime
        };
    }
}
