using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Domain;

public class UserTests
{
    private static User CreateUser()
    {
        return new User(
            firstName: "Mina",
            email: "mina@example.com",
            phoneNumber: "+201000000000",
            country: "Egypt",
            gender: Gender.Male,
            hashPassword: "hashed");
    }

    [Fact]
    public void New_user_carries_every_column()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var user = CreateUser();

        Assert.Equal("Mina", user.FirstName);
        Assert.Equal("mina@example.com", user.Email);
        Assert.Equal("+201000000000", user.PhoneNumber);
        Assert.Equal("Egypt", user.Country);
        Assert.Equal(Gender.Male, user.Gender);
        Assert.Equal("hashed", user.HashPassword);
        Assert.InRange(user.CreatedAt, before, DateTime.UtcNow);
        Assert.IsAssignableFrom<BaseEntity>(user);
    }

    [Fact]
    public void New_user_is_active_and_has_never_logged_in()
    {
        var user = CreateUser();

        Assert.False(user.IsDeleted);
        Assert.Null(user.LastUpdatedAt);
        Assert.Null(user.LastLogin);
    }
}
