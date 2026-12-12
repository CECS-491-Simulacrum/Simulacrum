namespace Simulacrum.Application.DTOs.Auth;

// API output for /Auth/me
public class CurrentUserDto
{
    public Guid UserId { get; set; }
    public string? Email { get; set; }
}