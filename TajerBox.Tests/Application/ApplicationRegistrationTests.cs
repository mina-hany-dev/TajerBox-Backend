using Microsoft.Extensions.DependencyInjection;
using TajerBox.Application;

namespace TajerBox.Tests.Application;

public class ApplicationRegistrationTests
{
    [Fact]
    public void AddApplication_returns_the_same_container()
    {
        var services = new ServiceCollection();

        var returned = services.AddApplication();

        Assert.Same(services, returned);
        Assert.Empty(services);
    }
}
