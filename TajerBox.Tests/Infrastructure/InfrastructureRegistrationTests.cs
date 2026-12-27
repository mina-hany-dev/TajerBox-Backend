using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TajerBox.Domain.Interfaces;
using TajerBox.Infrastructure;
using TajerBox.Infrastructure.Persistence;

namespace TajerBox.Tests.Infrastructure;

public class InfrastructureRegistrationTests
{
    private static IConfiguration EmptyConfiguration()
    {
        return new ConfigurationBuilder().AddInMemoryCollection().Build();
    }

    [Fact]
    public void AddInfrastructure_registers_persistence_behind_the_domain_contracts()
    {
        var services = new ServiceCollection();

        services.AddInfrastructure(EmptyConfiguration());

        Assert.Contains(services, d => d.ServiceType == typeof(TajerBoxDbContext));
        Assert.Contains(services, d => d.ServiceType == typeof(IUnitOfWork));
        Assert.Contains(services, d => d.ServiceType == typeof(IRepository<>));
    }

    [Fact]
    public async Task AddInfrastructure_resolves_a_unit_of_work_without_a_database()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(EmptyConfiguration());

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        Assert.IsType<UnitOfWork>(unitOfWork);
    }
}
