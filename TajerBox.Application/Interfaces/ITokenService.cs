using TajerBox.Domain.Entities;

namespace TajerBox.Application.Interfaces;

public interface ITokenService
{
    string CreateAccessToken(User user);

    string CreateRefreshToken();

    DateTime GetRefreshTokenExpiryTime();
}
