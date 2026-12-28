using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;
using TajerBox.Infrastructure.Authentication;

namespace TajerBox.Tests.Infrastructure;

public class JwtTokenServiceTests
{
    private static JwtTokenService CreateService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "a-secret-long-enough-for-hmac-sha256-signing",
                ["Jwt:Issuer"] = "TajerBox",
                ["Jwt:Audience"] = "TajerBox",
                ["Jwt:AccessTokenMinutes"] = "15",
                ["Jwt:RefreshTokenDays"] = "7"
            })
            .Build();

        return new JwtTokenService(configuration);
    }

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
    public void Access_token_carries_the_user_identity_and_the_lifetime()
    {
        var user = CreateUser();
        var before = DateTime.UtcNow;

        var token = CreateService().CreateAccessToken(user);

        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("TajerBox", parsed.Issuer);
        Assert.Equal("TajerBox", parsed.Audiences.Single());
        Assert.Contains(parsed.Claims, claim => claim.Type == "sub" && claim.Value == user.PublicId.ToString());
        Assert.Contains(parsed.Claims, claim => claim.Type == "userType" && claim.Value == "User");
        Assert.Contains(parsed.Claims, claim => claim.Type == "email" && claim.Value == user.Email);
        Assert.InRange(parsed.ValidTo, before.AddMinutes(14), DateTime.UtcNow.AddMinutes(16));
    }

    [Fact]
    public void Refresh_tokens_are_random_and_the_expiry_follows_the_configuration()
    {
        var service = CreateService();
        var before = DateTime.UtcNow;

        var first = service.CreateRefreshToken();
        var second = service.CreateRefreshToken();
        var expiry = service.GetRefreshTokenExpiryTime();

        Assert.NotEqual(first, second);
        Assert.NotEmpty(first);
        Assert.InRange(expiry, before.AddDays(7).AddMinutes(-1), DateTime.UtcNow.AddDays(7).AddMinutes(1));
    }
}
