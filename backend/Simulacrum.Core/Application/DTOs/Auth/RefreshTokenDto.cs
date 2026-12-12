using System.ComponentModel.DataAnnotations;

namespace Simulacrum.Application.DTOs.Auth;

// API input for getting a new access token
public class RefreshTokenDto
{
    [Required]
    public string AccessToken { get; set; } = string.Empty;
    
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
    
}