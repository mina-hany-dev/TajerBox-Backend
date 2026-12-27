using Microsoft.Extensions.DependencyInjection;

namespace TajerBox.Application;

/// <summary>
/// Registration point for the application layer. Use cases, and the interfaces they depend on, are
/// registered here as they are added. Nothing is registered yet.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
