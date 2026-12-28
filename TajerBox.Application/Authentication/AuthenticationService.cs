using TajerBox.Application.Interfaces;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Application.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public AuthenticationService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisteredUser?> RegisterAsync(
        string firstName,
        string email,
        string phoneNumber,
        string country,
        Gender gender,
        string password,
        CancellationToken cancellationToken = default)
    {
        var existing = await _users.GetByEmailAsync(email, cancellationToken);

        if (existing is not null)
        {
            return null;
        }

        var user = new User(
            firstName,
            email,
            phoneNumber,
            country,
            gender,
            _passwordHasher.Hash(password));

        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegisteredUser(user);
    }

    public async Task<TokenPair?> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByEmailAsync(email, cancellationToken);

        if (user is null || user.IsDeleted)
        {
            return null;
        }

        if (!_passwordHasher.Verify(password, user.HashPassword))
        {
            return null;
        }

        user.RecordSignIn(DateTime.UtcNow);

        return await IssueAndStoreAsync(user, cancellationToken);
    }

    public async Task<TokenPair?> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByRefreshTokenAsync(refreshToken, cancellationToken);

        if (user is null || user.IsDeleted)
        {
            return null;
        }

        if (user.RefreshTokenExpiryTime is null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return null;
        }

        return await IssueAndStoreAsync(user, cancellationToken);
    }

    private async Task<TokenPair> IssueAndStoreAsync(User user, CancellationToken cancellationToken)
    {
        var accessToken = _tokenService.CreateAccessToken(user);
        var refreshToken = _tokenService.CreateRefreshToken();
        var expiryTime = _tokenService.GetRefreshTokenExpiryTime();

        user.SetRefreshToken(refreshToken, expiryTime);
        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TokenPair(accessToken, refreshToken, expiryTime);
    }
}
