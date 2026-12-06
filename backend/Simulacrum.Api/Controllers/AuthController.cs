using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization;
using Simulacrum.Api.Extensions;
using Simulacrum.Application.DTOs.Auth;
using Simulacrum.Application.Exceptions;
using Simulacrum.Application.Interfaces;

namespace Simulacrum.Api.Controllers;

[ApiController]
[Route("[controller]")] // Auth (should match with the Gotrue expected endpoint
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("signup")]
    public async Task<ActionResult<AuthResponseDto>> SignUp(AuthCredentialsDto request)
    {
        try
        {
            return Ok(await _auth.SignUpAsync(request.Email, request.Password));
        }
        catch (AuthException ex)
        {
            return ToErrorResult(ex);
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(AuthCredentialsDto request)
    {
        try
        {
            return Ok(await _auth.SignInAsync(request.Email, request.Password));
        }
        catch (AuthException ex)
        {
            return ToErrorResult(ex);
        }
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> Refresh(RefreshTokenDto request)
    {
        try
        {
            return Ok(await _auth.RefreshAsync(request.AccessToken, request.RefreshToken));
        }
        catch (AuthException ex)
        {
            return ToErrorResult(ex);
        }
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutDto request)
    {
        // [Authorize] has already validated this token; SaveToken = true in Program.cs makes it available here
        var accessToken = await HttpContext.GetTokenAsync("access_token");
        if (accessToken is null) return Unauthorized();

        try
        {
            await _auth.SignOutAsync(accessToken, request.RefreshToken);
            return NoContent();
        }
        catch (AuthException ex)
        {
            return ToErrorResult(ex);
        }
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<CurrentUserDto> Me()
    {
        // No Supabase call needed: everything comes from the already-validated token
        return Ok(new CurrentUserDto { UserId = User.GetUserId(), Email = User.GetEmail() }); 
    }

    // Converter for our errors into HTTP status codes
    private ObjectResult ToErrorResult(AuthException ex)
    {
        var status = ex.Kind switch
        {
            AuthErrorKind.InvalidCredentials => StatusCodes.Status401Unauthorized,
            AuthErrorKind.InvalidRefreshToken => StatusCodes.Status401Unauthorized,
            AuthErrorKind.EmailNotConfirmed => StatusCodes.Status403Forbidden,
            AuthErrorKind.UserAlreadyExists => StatusCodes.Status409Conflict,
            AuthErrorKind.InvalidInput => StatusCodes.Status400BadRequest,
            AuthErrorKind.RateLimited => StatusCodes.Status429TooManyRequests,
            _ => StatusCodes.Status502BadGateway, // something went wrong on Supabase's side 
        };

        return Problem(title: ex.Kind.ToString(), detail: ex.Message, statusCode: status);
    }
}