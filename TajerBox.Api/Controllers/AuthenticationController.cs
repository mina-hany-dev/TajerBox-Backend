using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajerBox.Application.Authentication;
using TajerBox.Application.Interfaces;
using TajerBox.Domain.Enums;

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

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<RegisteredUser>> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _authenticationService.RegisterAsync(
            request.FirstName,
            request.Email,
            request.PhoneNumber,
            request.Country,
            request.Gender,
            request.Password,
            cancellationToken);

        if (user is null)
        {
            return Conflict();
        }

        return StatusCode(StatusCodes.Status201Created, user);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenPair>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var tokens = await _authenticationService.LoginAsync(request.Email, request.Password, cancellationToken);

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

public class RegisterRequest
{
    public string FirstName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public Gender Gender { get; set; }

    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
