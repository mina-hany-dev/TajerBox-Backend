using TajerBox.Application.DTO.Auth;
using TajerBox.Application.DTO.Category;
using TajerBox.Application.DTO.City;
using TajerBox.Application.DTO.Country;
using TajerBox.Application.DTO.Product;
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

    public static ProductDto ToProductDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };
    }

    public static IReadOnlyList<ProductDto> ToProductDtos(IReadOnlyList<Product> products)
    {
        return products.Select(ToProductDto).ToList();
    }

    public static ProductDetailsDto ToProductDetailsDto(Product product, IReadOnlyList<ProductImg> images)
    {
        return new ProductDetailsDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Images = ToProductImgDtos(images)
        };
    }

    public static ProductImgDto ToProductImgDto(ProductImg image)
    {
        return new ProductImgDto
        {
            Id = image.Id,
            ImgLink = image.ImgLink,
            UploadAt = image.UploadAt
        };
    }

    public static IReadOnlyList<ProductImgDto> ToProductImgDtos(IReadOnlyList<ProductImg> images)
    {
        return images.Select(ToProductImgDto).ToList();
    }

    public static CountryDto ToCountryDto(Country country)
    {
        return new CountryDto
        {
            Id = country.Id,
            Name = country.Name
        };
    }

    public static CityDto ToCityDto(City city)
    {
        return new CityDto
        {
            Id = city.Id,
            Name = city.Name,
            CountryId = city.CountryId
        };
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
