using System.ComponentModel.DataAnnotations;

namespace Simulacrum.Application.DTOs.Auth;

// API input for /Auth/logout (the access token comes from the Authorization header)
public class LogoutDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}