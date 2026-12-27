using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class UserTests
{
    [Fact]
    public void New_user_is_active_and_carries_every_column()
    {
        var createdAt = new DateTime(2026, 12, 27, 12, 0, 0, DateTimeKind.Utc);

        var user = new User
        {
            FirstName = "Mina",
            Email = "mina@example.com",
            PhoneNumber = "+201000000000",
            HashPassword = "hashed",
            CreatedAt = createdAt
        };

        Assert.False(user.IsDeleted);
        Assert.Null(user.LastUpdatedAt);
        Assert.Null(user.LastLogin);
        Assert.Equal("Mina", user.FirstName);
        Assert.Equal("mina@example.com", user.Email);
        Assert.Equal("+201000000000", user.PhoneNumber);
        Assert.Equal("hashed", user.HashPassword);
        Assert.Equal(createdAt, user.CreatedAt);
        Assert.IsAssignableFrom<BaseEntity>(user);
    }
}
