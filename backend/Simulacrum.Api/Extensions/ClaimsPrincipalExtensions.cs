using System.Security.Claims;

namespace Simulacrum.Api.Extensions;

// Helpers for reading the logged-in user's info from a validated Supabase access token
public static class ClaimsPrincipalExtensions
{
    // "sub" (subject) is the Supabase user's ID
    public static Guid GetUserId(this ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub") ??
                                                               throw new InvalidOperationException(
                                                                   "Acces token has no 'sub' claim."));

    public static string? GetEmail(this ClaimsPrincipal user) => user.FindFirstValue("email");
}