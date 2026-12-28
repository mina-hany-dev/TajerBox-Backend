namespace TajerBox.Application.Authentication;

public class TokenPair
{
    public TokenPair(string accessToken, string refreshToken, DateTime refreshTokenExpiryTime)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        RefreshTokenExpiryTime = refreshTokenExpiryTime;
    }

    public string AccessToken { get; }

    public string RefreshToken { get; }

    public DateTime RefreshTokenExpiryTime { get; }
}
