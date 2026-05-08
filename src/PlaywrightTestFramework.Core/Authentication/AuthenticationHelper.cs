// AuthenticationHelper.cs - Helper for common authentication patterns

using PlaywrightTestFramework.Core.Configuration;
using PlaywrightTestFramework.Core.Exceptions;

namespace PlaywrightTestFramework.Core.Authentication;

/// <summary>
/// Provides helper methods for common authentication patterns:
/// form login, OAuth, API tokens, SSO. Detects auth mechanism type
/// and handles login flows accordingly.
/// </summary>
public class AuthenticationHelper(
    IConfiguration configuration,
    ILogger<AuthenticationHelper> logger)
{
    private readonly AuthenticationOptions _authOptions = configuration
        .GetSection("Authentication")
        .Get<AuthenticationOptions>() ?? new();

    /// <summary>
    /// Authentication mechanism types the helper can detect and handle.
    /// </summary>
    public enum AuthMechanism
    {
        /// <summary>Session-based auth using cookies.</summary>
        SessionBased,
        /// <summary>Token-based auth using JWT or bearer tokens.</summary>
        TokenBased,
        /// <summary>Stateless auth (API key, basic auth).</summary>
        Stateless,
        /// <summary>Hybrid: UI login + API token extraction.</summary>
        Hybrid,
        /// <summary>Unknown mechanism.</summary>
        Unknown
    }

    /// <summary>
    /// Performs form-based login on a page.
    /// </summary>
    /// <param name="page">The Playwright page.</param>
    /// <param name="loginUrl">URL of the login page.</param>
    /// <param name="username">Username/email to enter.</param>
    /// <param name="password">Password to enter.</param>
    /// <param name="selectors">Optional custom selectors for the login form.</param>
    /// <returns>True if login succeeded.</returns>
    public async Task<bool> LoginWithFormAsync(
        IPage page,
        string loginUrl,
        string username,
        string password,
        LoginFormSelectors? selectors = null)
    {
        selectors ??= LoginFormSelectors.Default;

        logger.LogInformation("Performing form login for user: {Username}", username);

        try
        {
            await page.GotoAsync(loginUrl);

            await page.Locator(selectors.UsernameSelector).FillAsync(username);
            await page.Locator(selectors.PasswordSelector).FillAsync(password);
            await page.Locator(selectors.SubmitSelector).ClickAsync();

            // Wait for navigation away from login page
            await page.WaitForURLAsync(
                url => !url.Contains("login", StringComparison.OrdinalIgnoreCase),
                new() { Timeout = _authOptions.TimeoutSeconds * 1000 });

            logger.LogInformation("Form login successful for: {Username}", username);
            return true;
        }
        catch (TimeoutException ex)
        {
            logger.LogError("Form login timed out for: {Username}", username);
            throw new AuthenticationException("Login timed out", username, ex);
        }
        catch (PlaywrightException ex)
        {
            logger.LogError(ex, "Form login failed for: {Username}", username);
            throw new AuthenticationException("Login form interaction failed", username, ex);
        }
    }

    /// <summary>
    /// Performs API-based login and returns the auth token.
    /// Useful for setting up auth state without UI interaction.
    /// </summary>
    /// <param name="request">Playwright API request context.</param>
    /// <param name="loginEndpoint">API login endpoint URL.</param>
    /// <param name="credentials">Login credentials payload.</param>
    /// <param name="tokenPath">JSON path to extract token from response (e.g. "token" or "data.accessToken").</param>
    /// <returns>The extracted auth token.</returns>
    public async Task<string> LoginWithApiAsync(
        IAPIRequestContext request,
        string loginEndpoint,
        object credentials,
        string tokenPath = "token")
    {
        logger.LogInformation("Performing API login to: {Endpoint}", loginEndpoint);

        var response = await request.PostAsync(loginEndpoint, new()
        {
            DataObject = credentials
        });

        if (!response.Ok)
        {
            var body = await response.TextAsync();
            throw new AuthenticationException(
                $"API login failed with status {response.Status}: {body}");
        }

        var json = await response.JsonAsync();
        var token = ExtractJsonValue(json, tokenPath);

        if (string.IsNullOrEmpty(token))
        {
            throw new AuthenticationException(
                $"Token not found at path '{tokenPath}' in login response");
        }

        logger.LogInformation("API login successful, token extracted");
        return token;
    }

    /// <summary>
    /// Sets a bearer token on a browser context by injecting it into localStorage or cookies.
    /// </summary>
    /// <param name="page">The page to inject the token into.</param>
    /// <param name="token">The bearer/JWT token.</param>
    /// <param name="storageKey">localStorage key to store the token under.</param>
    public async Task SetTokenInStorageAsync(IPage page, string token, string storageKey = "authToken")
    {
        logger.LogInformation("Setting auth token in localStorage key: {Key}", storageKey);

        await page.EvaluateAsync($"localStorage.setItem('{storageKey}', '{token}')");
    }

    /// <summary>
    /// Sets an auth cookie on the browser context.
    /// </summary>
    /// <param name="context">The browser context.</param>
    /// <param name="name">Cookie name.</param>
    /// <param name="value">Cookie value (token/session ID).</param>
    /// <param name="domain">Cookie domain.</param>
    /// <param name="path">Cookie path.</param>
    public async Task SetAuthCookieAsync(
        IBrowserContext context,
        string name,
        string value,
        string domain,
        string path = "/")
    {
        logger.LogInformation("Setting auth cookie: {Name} for domain: {Domain}", name, domain);

        await context.AddCookiesAsync([
            new Cookie
            {
                Name = name,
                Value = value,
                Domain = domain,
                Path = path,
                HttpOnly = true,
                Secure = true
            }
        ]);
    }

    /// <summary>
    /// Detects the authentication mechanism used by the application
    /// by inspecting cookies, localStorage, and response headers after login.
    /// </summary>
    /// <param name="context">The browser context after login.</param>
    /// <param name="page">The page after login.</param>
    /// <returns>The detected authentication mechanism.</returns>
    public async Task<AuthMechanism> DetectAuthMechanismAsync(IBrowserContext context, IPage page)
    {
        logger.LogInformation("Detecting authentication mechanism");

        var cookies = await context.CookiesAsync();
        var hasSessionCookie = cookies.Any(c =>
            c.Name.Contains("session", StringComparison.OrdinalIgnoreCase) ||
            c.Name.Contains("sid", StringComparison.OrdinalIgnoreCase) ||
            c.Name.Contains("connect.sid", StringComparison.OrdinalIgnoreCase));

        var hasTokenInStorage = await page.EvaluateAsync<bool>("""
            (() => {
                for (let i = 0; i < localStorage.length; i++) {
                    const key = localStorage.key(i);
                    const value = localStorage.getItem(key);
                    if (key.toLowerCase().includes('token') || 
                        key.toLowerCase().includes('auth') ||
                        (value && value.startsWith('eyJ'))) {
                        return true;
                    }
                }
                return false;
            })()
        """);

        if (hasSessionCookie && hasTokenInStorage)
        {
            logger.LogInformation("Detected: Hybrid authentication (session + token)");
            return AuthMechanism.Hybrid;
        }

        if (hasTokenInStorage)
        {
            logger.LogInformation("Detected: Token-based authentication");
            return AuthMechanism.TokenBased;
        }

        if (hasSessionCookie)
        {
            logger.LogInformation("Detected: Session-based authentication");
            return AuthMechanism.SessionBased;
        }

        logger.LogWarning("Could not detect authentication mechanism");
        return AuthMechanism.Unknown;
    }

    /// <summary>
    /// Checks if the current session is still valid by navigating to a protected page.
    /// </summary>
    /// <param name="page">The page to check.</param>
    /// <param name="protectedUrl">A URL that requires authentication.</param>
    /// <param name="loginUrlPattern">Pattern that indicates redirect to login (session expired).</param>
    /// <returns>True if the session is still valid.</returns>
    public async Task<bool> IsSessionValidAsync(
        IPage page,
        string protectedUrl,
        string loginUrlPattern = "login")
    {
        var response = await page.GotoAsync(protectedUrl);

        var isValid = response?.Ok == true &&
                      !page.Url.Contains(loginUrlPattern, StringComparison.OrdinalIgnoreCase);

        logger.LogInformation(
            "Session validation: {Status} (URL: {Url})",
            isValid ? "valid" : "expired", page.Url);

        return isValid;
    }

    /// <summary>
    /// Extracts a value from a JsonElement using a dot-separated path.
    /// </summary>
    private static string? ExtractJsonValue(System.Text.Json.JsonElement? json, string path)
    {
        if (json is null)
            return null;

        var current = json.Value;
        var segments = path.Split('.');

        foreach (var segment in segments)
        {
            if (current.ValueKind != System.Text.Json.JsonValueKind.Object)
                return null;

            if (!current.TryGetProperty(segment, out var next))
                return null;

            current = next;
        }

        return current.GetString();
    }
}

/// <summary>
/// CSS selectors for a login form. Override for non-standard forms.
/// </summary>
public record LoginFormSelectors
{
    /// <summary>Selector for the username/email input.</summary>
    public string UsernameSelector { get; init; } = "[name='email'], [name='username'], #email, #username";

    /// <summary>Selector for the password input.</summary>
    public string PasswordSelector { get; init; } = "[name='password'], [type='password'], #password";

    /// <summary>Selector for the submit button.</summary>
    public string SubmitSelector { get; init; } = "button[type='submit'], input[type='submit']";

    /// <summary>Default selectors that work with most login forms.</summary>
    public static LoginFormSelectors Default => new();
}
