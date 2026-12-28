using TajerBox.Application.Authentication;
using TajerBox.Application.DTO.Auth;
using TajerBox.Application.Interfaces;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;
using TajerBox.Domain.Interfaces;
using TajerBox.Infrastructure.Authentication;

namespace TajerBox.Tests.Application;

public class AuthenticationServiceTests
{
    private readonly BCryptPasswordHasher _hasher = new BCryptPasswordHasher();

    private AuthenticationService CreateService(FakeUserRepository users, FakeTokenService tokens)
    {
        return new AuthenticationService(users, _hasher, tokens, new FakeUnitOfWork());
    }

    private User CreateStoredUser(string email, string phoneNumber, string password)
    {
        return new User(
            firstName: "Mina",
            email: email,
            phoneNumber: phoneNumber,
            country: "Egypt",
            gender: Gender.Male,
            hashPassword: _hasher.Hash(password),
            userType: UserType.User);
    }

    private Task<RegisteredUserDto?> RegisterAsync(AuthenticationService service, string email, string password)
    {
        return service.RegisterAsync("Mina", email, "+201024704847", "Egypt", Gender.Male, password);
    }

    [Fact]
    public async Task Register_stores_the_password_hashed_and_returns_the_user_without_it()
    {
        var users = new FakeUserRepository();

        var registered = await RegisterAsync(CreateService(users, new FakeTokenService()), "mina@example.com", "Str0ngPassword!");

        Assert.NotNull(registered);
        Assert.Equal("mina@example.com", registered!.Email);
        Assert.Equal("Mina", registered.FirstName);
        Assert.NotEqual(Guid.Empty, registered.PublicId);

        var stored = Assert.Single(users.Users);
        Assert.NotEqual("Str0ngPassword!", stored.HashPassword);
        Assert.Equal(UserType.User, stored.UserType);
        Assert.True(_hasher.Verify("Str0ngPassword!", stored.HashPassword));
    }

    [Fact]
    public async Task Register_rejects_a_duplicate_email()
    {
        var users = new FakeUserRepository();
        var service = CreateService(users, new FakeTokenService());

        await RegisterAsync(service, "mina@example.com", "Str0ngPassword!");
        var second = await RegisterAsync(service, "mina@example.com", "An0therPassword!");

        Assert.Null(second);
        Assert.Single(users.Users);
    }

    [Fact]
    public async Task Login_by_email_returns_tokens_and_records_the_sign_in()
    {
        var user = CreateStoredUser("mina@example.com", "+201024704847", "Str0ngPassword!");
        var users = new FakeUserRepository(user);

        var tokens = await CreateService(users, new FakeTokenService())
            .LoginAsync("mina@example.com", "Str0ngPassword!");

        Assert.NotNull(tokens);
        Assert.Equal(user.RefreshToken, tokens!.RefreshToken);
        Assert.NotNull(user.LastLogin);
    }

    [Fact]
    public async Task Login_by_phone_accepts_the_formats_people_type()
    {
        var user = CreateStoredUser("mina@example.com", "+201024704847", "Str0ngPassword!");
        var users = new FakeUserRepository(user);
        var service = CreateService(users, new FakeTokenService());

        Assert.NotNull(await service.LoginAsync("01024704847", "Str0ngPassword!"));
        Assert.NotNull(await service.LoginAsync("+20 102 470 4847", "Str0ngPassword!"));
        Assert.NotNull(await service.LoginAsync("1024704847", "Str0ngPassword!"));
    }

    [Fact]
    public async Task Login_with_a_wrong_password_returns_nothing_for_an_email_or_a_phone()
    {
        var user = CreateStoredUser("mina@example.com", "+201024704847", "Str0ngPassword!");
        var users = new FakeUserRepository(user);
        var service = CreateService(users, new FakeTokenService());

        Assert.Null(await service.LoginAsync("mina@example.com", "wrong-password"));
        Assert.Null(await service.LoginAsync("01024704847", "wrong-password"));
        Assert.Null(user.RefreshToken);
        Assert.Null(user.LastLogin);
    }

    [Fact]
    public async Task Login_with_an_unknown_identifier_returns_nothing()
    {
        var users = new FakeUserRepository();

        var service = CreateService(users, new FakeTokenService());

        Assert.Null(await service.LoginAsync("nobody@example.com", "Str0ngPassword!"));
        Assert.Null(await service.LoginAsync("01000000000", "Str0ngPassword!"));
    }

    [Fact]
    public async Task Refreshing_rotates_the_refresh_token()
    {
        var user = CreateStoredUser("mina@example.com", "+201024704847", "Str0ngPassword!");
        var users = new FakeUserRepository(user);
        var service = CreateService(users, new FakeTokenService());

        var first = await service.LoginAsync("mina@example.com", "Str0ngPassword!");
        var second = await service.RefreshAsync(first!.RefreshToken);

        Assert.NotNull(second);
        Assert.NotEqual(first.RefreshToken, second!.RefreshToken);
        Assert.Equal(second.RefreshToken, user.RefreshToken);
    }

    [Fact]
    public async Task Refreshing_with_an_expired_or_unknown_token_returns_nothing()
    {
        var user = CreateStoredUser("mina@example.com", "+201024704847", "Str0ngPassword!");
        user.SetRefreshToken("expired-token", DateTime.UtcNow.AddMinutes(-1));
        var users = new FakeUserRepository(user);
        var service = CreateService(users, new FakeTokenService());

        Assert.Null(await service.RefreshAsync("expired-token"));
        Assert.Null(await service.RefreshAsync("not-a-token"));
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

        public FakeUserRepository(params User[] users)
        {
            _users = new List<User>(users);
        }

        public IReadOnlyList<User> Users => _users;

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_users.FirstOrDefault(user => user.Email == email));
        }

        public Task<User?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_users.FirstOrDefault(
                user => PhoneNumberNormalizer.Normalize(user.PhoneNumber) == phoneNumber));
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
