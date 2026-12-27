using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using TajerBox.Domain.Entities;
using TajerBox.Infrastructure.Persistence;

namespace TajerBox.Tests.Infrastructure;

public class PersistenceModelTests
{
    private static TajerBoxDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TajerBoxDbContext>()
            .UseSqlServer("Server=(local);Database=TajerBox;Trusted_Connection=True;")
            .Options;

        return new TajerBoxDbContext(options);
    }

    [Fact]
    public void User_and_seller_share_one_table_with_a_discriminator()
    {
        using var context = CreateContext();

        var userType = context.Model.FindEntityType(typeof(User));
        var sellerType = context.Model.FindEntityType(typeof(Seller));

        Assert.NotNull(userType);
        Assert.NotNull(sellerType);
        Assert.Equal(userType!.GetTableName(), sellerType!.GetTableName());
        Assert.NotNull(userType.FindProperty("Discriminator"));
        Assert.NotNull(sellerType.FindProperty("Discriminator"));
    }
}
