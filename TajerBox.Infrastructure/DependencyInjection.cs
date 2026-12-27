using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TajerBox.Domain.Interfaces;
using TajerBox.Infrastructure.Persistence;

namespace TajerBox.Infrastructure;

/// <summary>
/// Registration point for the infrastructure layer: the persistence implementations behind the
/// contracts the domain and the application layers depend on.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TajerBox");

        services.AddDbContext<TajerBoxDbContext>(options =>
        {
            // No database is configured yet. The provider is attached only once a connection string
            // exists, so the API runs without one and fails at the first database call if it is missing.
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseSqlServer(connectionString);
            }
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        return services;
    }
}
