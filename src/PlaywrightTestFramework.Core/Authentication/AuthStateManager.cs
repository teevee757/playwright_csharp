// AuthStateManager.cs - Manages auth state lifecycle including automatic re-authentication

using PlaywrightTestFramework.Core.Browser;
using PlaywrightTestFramework.Core.Configuration;
using PlaywrightTestFramework.Core.Exceptions;

namespace PlaywrightTestFramework.Core.Authentication;

/// <summary>
/// Manages the full auth state lifecycle: validate before tests, re-authenticate on expiry,
/// and provide fresh contexts with valid auth state.
/// </summary>
public class AuthStateManager(
    ContextManager contextManager,
    AuthenticationHelper authHelper,
    IConfiguration configuration,
    ILogger<AuthStateManager> logger)
{
    private readonly AuthenticationOptions _authOptions = configuration
        .GetSection("Authentication")
        .Get<AuthenticationOptions>() ?? new();

    /// <summary>
    /// Credentials for a user profile, used for re-authentication.
    /// </summary>
    public record UserCredentials
    {
        public required string Username { get; init; }
        public required string Password { get; init; }
        public string LoginUrl { get; init; } = "/login";
        public LoginFormSelectors? Selectors { get; init; }
    }

    /// <summary>
    /// Ensures auth state is valid for a user/session. If expired, re-authenticates
    /// and saves the new state. Returns a context with valid auth.
    /// </summary>
    /// <param name="credentials">User credentials for re-authentication if needed.</param>
    /// <param name="session">Session name.</param>
    /// <returns>A browser context with valid authentication state.</returns>
    public async Task<IBrowserContext> GetAuthenticatedContextAsync(
        UserCredentials credentials,
        string session = "default")
    {
        var isValid = contextManager.ValidateAuthenticationState(credentials.Username, session);

        if (isValid)
        {
            logger.LogInformation(
                "Auth state valid for {Username}/{Session}, reusing",
                credentials.Username, session);

            return await contextManager.CreateContextAsync(credentials.Username, session);
        }

        // State is expired or missing — re-authenticate
        if (_authOptions.ReAuthenticateOnExpiry)
        {
            logger.LogInformation(
                "Auth state expired for {Username}/{Session}, re-authenticating",
                credentials.Username, session);

            return await ReAuthenticateAsync(credentials, session);
        }

        throw new AuthenticationException(
            "Auth state expired and re-authentication is disabled",
            credentials.Username);
    }

    /// <summary>
    /// Performs fresh authentication and saves the state for future reuse.
    /// </summary>
    /// <param name="credentials">User credentials.</param>
    /// <param name="session">Session name to save under.</param>
    /// <returns>A browser context with fresh authentication state.</returns>
    public async Task<IBrowserContext> ReAuthenticateAsync(
        UserCredentials credentials,
        string session = "default")
    {
        logger.LogInformation(
            "Re-authenticating {Username} for session {Session}",
            credentials.Username, session);

        // Create a fresh context (no auth state)
        var context = await contextManager.CreateContextAsync();
        var page = await context.NewPageAsync();

        try
        {
            var success = await authHelper.LoginWithFormAsync(
                page,
                credentials.LoginUrl,
                credentials.Username,
                credentials.Password,
                credentials.Selectors);

            if (!success)
            {
                throw new AuthenticationException(
                    "Re-authentication login failed", credentials.Username);
            }

            // Save the new auth state
            await contextManager.SaveAuthenticationStateAsync(
                context, credentials.Username, session);

            logger.LogInformation(
                "Re-authentication successful for {Username}/{Session}",
                credentials.Username, session);

            await page.CloseAsync();

            // Return a new context loaded with the fresh state
            return await contextManager.CreateContextAsync(credentials.Username, session);
        }
        catch (Exception ex) when (ex is not AuthenticationException)
        {
            await page.CloseAsync();
            await context.CloseAsync();
            throw new AuthenticationException(
                "Re-authentication failed", credentials.Username, ex);
        }
    }

    /// <summary>
    /// Validates auth state for all configured profiles before test execution.
    /// Returns profiles that need re-authentication.
    /// </summary>
    /// <param name="profiles">User profiles to validate.</param>
    /// <returns>List of profiles with expired or missing auth state.</returns>
    public IEnumerable<(string Username, string Session)> ValidateAllProfiles(
        IEnumerable<(string Username, string Session)> profiles)
    {
        if (!_authOptions.ValidateBeforeTests)
        {
            logger.LogInformation("Auth state validation disabled, skipping");
            return [];
        }

        var expired = new List<(string, string)>();

        foreach (var (username, session) in profiles)
        {
            if (!contextManager.ValidateAuthenticationState(username, session))
            {
                expired.Add((username, session));
            }
        }

        if (expired.Count > 0)
        {
            logger.LogWarning(
                "{Count} auth profiles need re-authentication: {Profiles}",
                expired.Count,
                string.Join(", ", expired.Select(p => $"{p.Item1}/{p.Item2}")));
        }
        else
        {
            logger.LogInformation("All auth profiles are valid");
        }

        return expired;
    }
}
