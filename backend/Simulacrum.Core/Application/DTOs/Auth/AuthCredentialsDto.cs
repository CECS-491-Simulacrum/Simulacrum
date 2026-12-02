using System.ComponentModel.DataAnnotations;

namespace Simulacrum.Application.DTOs.Auth;

// This class defines the body of a sign-up / login request
// The added attributes will automatically reject entries that violate these rules.
public class AuthCredentialsDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required, MinLength(6)] // Following Supabase Auth's minimum password length
    public string Password { get; set; } = string.Empty;
}