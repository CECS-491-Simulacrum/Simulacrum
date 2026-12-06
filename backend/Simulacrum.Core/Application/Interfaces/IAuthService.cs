using Simulacrum.Application.DTOs.Auth;

namespace Simulacrum.Application.Interfaces;

// Implemented in Infrastructure (SupabaseAuthService). Failures are thrown as AuthExceptions.
public interface IAuthService
{
    Task<AuthResponseDto> SignUpAsync(String email, String password);
    Task<AuthResponseDto> SignInAsync(String email, String password);
    Task<AuthResponseDto> RefreshAsync(String accessToken, String refreshToken);
    Task SignOutAsync(String accessToken, String refreshToken);
}