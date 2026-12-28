using Microsoft.Extensions.DependencyInjection;
using TajerBox.Application;
using TajerBox.Application.Interfaces;

namespace TajerBox.Tests.Application;

public class ApplicationRegistrationTests
{
    [Fact]
    public void AddApplication_registers_the_authentication_use_case()
    {
        var services = new ServiceCollection();

        var returned = services.AddApplication();

        Assert.Same(services, returned);
        Assert.Contains(services, service => service.ServiceType == typeof(IAuthenticationService));
    }

    [Fact]
    public void AddApplication_registers_the_product_use_case()
    {
        var services = new ServiceCollection();

        services.AddApplication();

        Assert.Contains(services, service => service.ServiceType == typeof(IProductService));
    }
}
