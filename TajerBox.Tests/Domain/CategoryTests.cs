using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class CategoryTests
{
    [Fact]
    public void Category_carries_its_name()
    {
        var category = new Category("Fashion");

        Assert.Equal("Fashion", category.Name);
    }
}
