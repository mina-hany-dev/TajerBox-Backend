using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajerBox.Application.DTO.Auth;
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

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<RegisteredUserDto>> Register(
        RegisterRequestDto request,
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
    public async Task<ActionResult<TokenPairDto>> Login(
        LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var tokens = await _authenticationService.LoginAsync(request.Identifier, request.Password, cancellationToken);

        if (tokens is null)
        {
            return Unauthorized();
        }

        return Ok(tokens);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenPairDto>> Refresh(
        RefreshTokenRequestDto request,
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
