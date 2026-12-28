using TajerBox.Application.Authentication;

namespace TajerBox.Application.Interfaces;

public interface IAuthenticationService
{
    Task<TokenPair?> IssueTokensAsync(string email, CancellationToken cancellationToken = default);

    Task<TokenPair?> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);
}
