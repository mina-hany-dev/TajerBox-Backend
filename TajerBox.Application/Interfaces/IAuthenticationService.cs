using TajerBox.Application.DTO.Auth;
using TajerBox.Domain.Enums;

namespace TajerBox.Application.Interfaces;

public interface IAuthenticationService
{
    Task<RegisteredUserDto?> RegisterAsync(
        string firstName,
        string email,
        string phoneNumber,
        string country,
        Gender gender,
        string password,
        CancellationToken cancellationToken = default);

    Task<TokenPairDto?> LoginAsync(string identifier, string password, CancellationToken cancellationToken = default);

    Task<TokenPairDto?> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);
}
