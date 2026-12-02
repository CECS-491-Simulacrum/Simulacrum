namespace Simulacrum.Application.Exceptions;

// The purpose of this class is to obfuscate direct Supabase auth exceptions, and recontextualize them for our project
public enum AuthErrorKind
{
    InvalidCredentials,     // Wrong username/password
    EmailNotConfirmed,      // The user hasn't validated their email
    UserAlreadyExists,      // The user is trying to register with a taken email
    InvalidRefreshToken,    // Refresh token is wrong
    InvalidInput,           // Malformed input
    RateLimited,            // too many requests
    Unknown
}

// Matches the external (supabase) exception with one in the enum above.
public class AuthException : Exception
{
    public AuthErrorKind Kind { get; }

    public AuthException(AuthErrorKind kind, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        Kind = kind;
    }
}