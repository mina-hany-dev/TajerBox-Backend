using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class CategoryTests
{
    [Fact]
    public void Category_carries_its_name_and_creation_time()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var category = new Category("Fashion");

        Assert.Equal("Fashion", category.Name);
        Assert.InRange(category.CreatedAt, before, DateTime.UtcNow);
    }
}
