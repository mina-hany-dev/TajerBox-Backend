using TajerBox.Application.Authentication;
using TajerBox.Domain.Enums;

namespace TajerBox.Application.Interfaces;

public interface IAuthenticationService
{
    Task<RegisteredUser?> RegisterAsync(
        string firstName,
        string email,
        string phoneNumber,
        string country,
        Gender gender,
        string password,
        CancellationToken cancellationToken = default);

    Task<TokenPair?> LoginAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<TokenPair?> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);
}
