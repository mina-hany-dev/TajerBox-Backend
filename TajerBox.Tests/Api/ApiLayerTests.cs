using System.Reflection;

namespace TajerBox.Tests.Api;

public class ApiLayerTests
{
    [Fact]
    public void Api_depends_on_the_application_and_infrastructure_layers()
    {
        var references = Assembly.Load("TajerBox.Api")
            .GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .ToArray();

        Assert.Contains("TajerBox.Application", references);
        Assert.Contains("TajerBox.Infrastructure", references);
    }
}
