using Simulacrum.Application.DTOs.Auth;
using Simulacrum.Application.Exceptions;
using Simulacrum.Application.Interfaces;

// Including the auth component of supabse
// https://supabase.com/docs/guides/auth/architecture
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using Supabase.Gotrue.Interfaces;
using static Supabase.Gotrue.Constants;
using static Supabase.Gotrue.Exceptions.FailureHint;

namespace Simulacrum.Infrastructure.Auth;

public class SupabaseAuthService : IAuthService
{
    // Private field for Auth object
    private readonly IGotrueClient<User, Session> _auth;
    
    // Constructor for the service, recieves the client from Dependency Injection
    public SupabaseAuthService(IGotrueClient<User, Session> auth) => _auth = auth;

    public async Task<AuthResponseDto> SignUpAsync(string email, string password)
    {
        try
        {
            var result = await _auth.SignUpAsync(SignUpType.Email, email, password);
            
            // Session is null if the project requires email conf
            return ToDto(result.User, result.Session);
        }
        catch (GotrueException ex)
        {
            throw Translate(ex);
        }
    }

    public async Task<AuthResponseDto> SignInAsync(string email, string password)
    {
        try
        {
            var session = await _auth.SignIn(email, password);
            return ToDto(session?.User, session);
        }
        catch (GotrueException ex)
        {
            throw Translate(ex);
        }
    }

    public async Task<AuthResponseDto> RefreshAsync(string accessToken, string refreshToken)
    {
        try
        {
            // Sends both tokens to Supabase
            // On success the client's CurrentSession holds the new access + refresh tokens.
            await _auth.RefreshToken(accessToken, refreshToken);
            // Exchanges a refresh token for a new session token (Meaning, a new access AND refresh token)
            var session = _auth.CurrentSession;
            
            // Check in case the refresh response didn't include the user
            var user = session?.User ??
                       (session?.AccessToken is null ? null : await _auth.GetUser(session.AccessToken));
            
            return ToDto(user, session);
        }
        catch(GotrueException ex) when (ex.StatusCode is 400 or 401)
        {
            // Supabase rejected the token (malformed, expired, or already used)
            throw new AuthException(AuthErrorKind.InvalidRefreshToken, "Your session has expired. Please log in again",
                ex);
        }
        catch (GotrueException ex)
        {
            throw Translate(ex);
        }
    }

    public async Task SignOutAsync(string accessToken, string refreshToken)
    {
        try
        {
            // The SDK can only sign out the client's current session, so load the user's session first
            await _auth.SetSession(accessToken, refreshToken);

            // Once we've retrieved the session, execute SignOut
            await _auth.SignOut(SignOutScope.Local);
        }
        catch (GotrueException ex) when (ex.StatusCode is 400 or 401 or 404)
        {
            // Session must've already ended or the token is no longer valid: the user has been logged out either way
        }
        catch (GotrueException ex)
        {
            throw Translate(ex);
        }
    }

    // Supabase User/Session converter for our DTO, Encapsulates all supabase operations in our Infrastructure
    public static AuthResponseDto ToDto(User? user, Session? session)
    {
        // Check to see if the user exists.
        if (user?.Id is null) throw new AuthException(AuthErrorKind.Unknown, "Supabase returned no user.");

        // Construct a new AuthResponseDto object
        return new AuthResponseDto
        {
            UserId = Guid.Parse(user.Id),
            Email = user.Email,
            AccessToken = session?.AccessToken,
            RefreshToken = session?.RefreshToken,
            ExpiresAt = session?.AccessToken is null ? null : DateTimeOffset.UtcNow.AddSeconds(session.ExpiresIn),
        };
    }
    
    // Converting Supabase's error reason to our own error kind
    private static AuthException Translate(GotrueException ex)
    {
        var kind = ex.Reason switch
        {
            Reason.UserBadMultiple or Reason.UserBadLogin or Reason.UserBadPassword => AuthErrorKind.InvalidCredentials,
            Reason.UserEmailNotConfirmed => AuthErrorKind.EmailNotConfirmed,
            Reason.UserAlreadyRegistered => AuthErrorKind.UserAlreadyExists,
            Reason.InvalidRefreshToken or Reason.ExpiredRefreshToken or Reason.NoSessionFound => AuthErrorKind.InvalidRefreshToken,
            Reason.UserBadEmailAddress or Reason.UserMissingInformation => AuthErrorKind.InvalidInput,
            Reason.UserTooManyRequests => AuthErrorKind.RateLimited,
            _ => AuthErrorKind.Unknown,
        };
        
        // Translating these AuthErrorKind's into user-friendly messages for the frontend.
        var message = kind switch
        {
            AuthErrorKind.InvalidCredentials => "Invalid email or password.",
            AuthErrorKind.EmailNotConfirmed => "Please confirm your email before logging in.",
            AuthErrorKind.UserAlreadyExists => "An accound with this email already exists.",
            AuthErrorKind.InvalidRefreshToken => "Your session has expired. Please log in again.",
            AuthErrorKind.InvalidInput => "The submitted email or password is not valid",
            AuthErrorKind.RateLimited => "Too many attempts. Please wait and try again.",
            _ => "Authentication failed due to an unexpected error."
        };

        return new AuthException(kind, message, ex);
    }
}