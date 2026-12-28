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
            hashPassword: "hashed",
            userType: UserType.User);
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
        Assert.Equal(UserType.User, user.UserType);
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

    [Fact]
    public void New_user_gets_its_own_public_identifier()
    {
        var first = CreateUser();
        var second = CreateUser();

        Assert.NotEqual(Guid.Empty, first.PublicId);
        Assert.NotEqual(first.PublicId, second.PublicId);
        Assert.Equal(0, first.Id);
    }

    [Fact]
    public void RecordSignIn_stores_the_login_time()
    {
        var user = CreateUser();
        var at = new DateTime(2026, 12, 27, 18, 0, 0, DateTimeKind.Utc);

        user.RecordSignIn(at);

        Assert.Equal(at, user.LastLogin);
    }

    [Fact]
    public void MarkUpdated_stores_the_update_time()
    {
        var user = CreateUser();
        var at = new DateTime(2026, 12, 27, 18, 30, 0, DateTimeKind.Utc);

        user.MarkUpdated(at);

        Assert.Equal(at, user.LastUpdatedAt);
    }

    [Fact]
    public void SetRefreshToken_stores_the_token_and_its_expiry()
    {
        var user = CreateUser();
        var at = new DateTime(2026, 12, 28, 2, 0, 0, DateTimeKind.Utc);

        user.SetRefreshToken("refresh-token", at);

        Assert.Equal("refresh-token", user.RefreshToken);
        Assert.Equal(at, user.RefreshTokenExpiryTime);
    }

    [Fact]
    public void ClearRefreshToken_removes_both_values()
    {
        var user = CreateUser();
        user.SetRefreshToken("refresh-token", DateTime.UtcNow.AddDays(7));

        user.ClearRefreshToken();

        Assert.Null(user.RefreshToken);
        Assert.Null(user.RefreshTokenExpiryTime);
    }

    [Fact]
    public void Delete_retires_the_user_without_removing_the_row()
    {
        var user = CreateUser();
        var at = new DateTime(2026, 12, 27, 19, 0, 0, DateTimeKind.Utc);

        user.Delete(at);

        Assert.True(user.IsDeleted);
        Assert.Equal(at, user.LastUpdatedAt);
        Assert.Equal("Mina", user.FirstName);
    }
}
