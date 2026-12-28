using Microsoft.Extensions.DependencyInjection;
using TajerBox.Application.Authentication;
using TajerBox.Application.Interfaces;

namespace TajerBox.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        return services;
    }
}
