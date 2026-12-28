using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajerBox.Application.Authentication;
using TajerBox.Application.Interfaces;

namespace TajerBox.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("token")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenPair>> IssueTokens(
        IssueTokensRequest request,
        CancellationToken cancellationToken)
    {
        var tokens = await _authenticationService.IssueTokensAsync(request.Email, cancellationToken);

        if (tokens is null)
        {
            return Unauthorized();
        }

        return Ok(tokens);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenPair>> Refresh(
        RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var tokens = await _authenticationService.RefreshAsync(request.RefreshToken, cancellationToken);

        if (tokens is null)
        {
            return Unauthorized();
        }

        return Ok(tokens);
    }
}

public class IssueTokensRequest
{
    public string Email { get; set; } = string.Empty;
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
