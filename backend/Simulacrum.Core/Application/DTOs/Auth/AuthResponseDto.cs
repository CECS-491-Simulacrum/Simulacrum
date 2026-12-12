namespace Simulacrum.Application.DTOs.Auth;

// API output for sign-up, login, and refresh
public class AuthResponseDto
{   
    public Guid UserId { get; set; }
    public string? Email { get; set; }
    
    // Null when sign-up suceeded but the user still has to confirm their email
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }

    public bool EmailConfirmationRequired => AccessToken is null;
}