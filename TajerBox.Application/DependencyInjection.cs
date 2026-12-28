using Microsoft.Extensions.DependencyInjection;
using TajerBox.Application.Authentication;
using TajerBox.Application.Categories;
using TajerBox.Application.Cities;
using TajerBox.Application.Countries;
using TajerBox.Application.Interfaces;
using TajerBox.Application.Products;

namespace TajerBox.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<ICityService, CityService>();

        return services;
    }
}
