using TajerBox.Application.Authentication;
using TajerBox.Application.Interfaces;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Tests.Application;

public class AuthenticationServiceTests
{
    private static User CreateUser(string email)
    {
        return new User(
            firstName: "Mina",
            email: email,
            phoneNumber: "+201000000000",
            country: "Egypt",
            gender: Gender.Male,
            hashPassword: "hashed");
    }

    private static AuthenticationService CreateService(FakeUserRepository users, FakeTokenService tokens)
    {
        return new AuthenticationService(users, tokens, new FakeUnitOfWork());
    }

    [Fact]
    public async Task Issuing_tokens_stores_the_refresh_token_on_the_user()
    {
        var user = CreateUser("mina@example.com");
        var users = new FakeUserRepository(user);

        var pair = await CreateService(users, new FakeTokenService()).IssueTokensAsync("mina@example.com");

        Assert.NotNull(pair);
        Assert.Equal("access-token-1", pair!.AccessToken);
        Assert.Equal(user.RefreshToken, pair.RefreshToken);
        Assert.Equal(user.RefreshTokenExpiryTime, pair.RefreshTokenExpiryTime);
    }

    [Fact]
    public async Task Issuing_tokens_for_an_unknown_email_returns_nothing()
    {
        var users = new FakeUserRepository(CreateUser("mina@example.com"));

        var pair = await CreateService(users, new FakeTokenService()).IssueTokensAsync("nobody@example.com");

        Assert.Null(pair);
    }

    [Fact]
    public async Task Refreshing_rotates_the_refresh_token()
    {
        var user = CreateUser("mina@example.com");
        var users = new FakeUserRepository(user);
        var service = CreateService(users, new FakeTokenService());

        var first = await service.IssueTokensAsync("mina@example.com");
        var second = await service.RefreshAsync(first!.RefreshToken);

        Assert.NotNull(second);
        Assert.NotEqual(first.RefreshToken, second!.RefreshToken);
        Assert.Equal(second.RefreshToken, user.RefreshToken);
    }

    [Fact]
    public async Task Refreshing_with_an_expired_token_returns_nothing()
    {
        var user = CreateUser("mina@example.com");
        user.SetRefreshToken("expired-token", DateTime.UtcNow.AddMinutes(-1));
        var users = new FakeUserRepository(user);

        var pair = await CreateService(users, new FakeTokenService()).RefreshAsync("expired-token");

        Assert.Null(pair);
    }

    [Fact]
    public async Task Refreshing_with_an_unknown_token_returns_nothing()
    {
        var users = new FakeUserRepository(CreateUser("mina@example.com"));

        var pair = await CreateService(users, new FakeTokenService()).RefreshAsync("not-a-token");

        Assert.Null(pair);
    }

    private class FakeTokenService : ITokenService
    {
        private int _issued;

        public string CreateAccessToken(User user)
        {
            _issued++;
            return $"access-token-{_issued}";
        }

        public string CreateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }

        public DateTime GetRefreshTokenExpiryTime()
        {
            return DateTime.UtcNow.AddDays(7);
        }
    }

    private class FakeUserRepository : IUserRepository
    {
        private readonly List<User> _users;

        public FakeUserRepository(User user)
        {
            _users = new List<User> { user };
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_users.FirstOrDefault(user => user.Email == email));
        }

        public Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_users.FirstOrDefault(user => user.RefreshToken == refreshToken));
        }

        public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_users.FirstOrDefault());
        }

        public Task<IReadOnlyList<User>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<User>>(_users);
        }

        public Task AddAsync(User entity, CancellationToken cancellationToken = default)
        {
            _users.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(User entity)
        {
        }
    }

    private class FakeUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(1);
        }

        public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }
    }
}
