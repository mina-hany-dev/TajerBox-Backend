namespace TajerBox.Application.DTO.Auth;

public class TokenPairDto
{
    public string AccessToken { get; init; } = string.Empty;

    public string RefreshToken { get; init; } = string.Empty;

    public DateTime RefreshTokenExpiryTime { get; init; }
}
