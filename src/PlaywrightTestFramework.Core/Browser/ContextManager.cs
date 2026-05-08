// ContextManager.cs - Manager for browser contexts and authentication state

using System.Collections.Concurrent;
using PlaywrightTestFramework.Core.Configuration;

namespace PlaywrightTestFramework.Core.Browser;

/// <summary>
/// Manages browser contexts with authentication state reuse and isolation for parallel execution.
/// Storage state is organized as: {StateStoragePath}/{username}/{session}.json
/// This allows a single user to have multiple named sessions (e.g. "checkout-flow", "admin-panel").
/// </summary>
public class ContextManager(IBrowser browser, IConfiguration configuration, ILogger<ContextManager> logger)
{
    private readonly AuthenticationOptions _authOptions = configuration
        .GetSection("Authentication")
        .Get<AuthenticationOptions>() ?? new();

    private readonly BrowserOptions _browserOptions = configuration
        .GetSection("Browser")
        .Get<BrowserOptions>() ?? new();

    private readonly ConcurrentDictionary<string, string> _authStates = new();

    /// <summary>
    /// Creates a new browser context with optional authentication state.
    /// </summary>
    /// <param name="username">Username whose auth state to load.</param>
    /// <param name="session">Session name (e.g. "default", "checkout-flow", "admin-panel"). Defaults to "default".</param>
    /// <param name="options">Optional browser context options.</param>
    /// <returns>A configured browser context.</returns>
    public async Task<IBrowserContext> CreateContextAsync(
        string? username = null,
        string session = "default",
        BrowserNewContextOptions? options = null)
    {
        options ??= CreateDefaultContextOptions();

        if (username is not null && _authOptions.EnableStateReuse)
        {
            var statePath = GetAuthStatePath(username, session);
            if (File.Exists(statePath))
            {
                logger.LogInformation(
                    "Loading auth state for user {Username}, session {Session}",
                    username, session);
                options.StorageStatePath = statePath;
                _authStates.TryAdd(BuildKey(username, session), statePath);
            }
            else
            {
                logger.LogWarning(
                    "Auth state not found for user {Username}, session {Session}",
                    username, session);
            }
        }

        var context = await browser.NewContextAsync(options);

        context.SetDefaultTimeout(_browserOptions.TimeoutMs);
        context.SetDefaultNavigationTimeout(_browserOptions.NavigationTimeoutMs);

        logger.LogInformation(
            "Created browser context: user={Username}, session={Session}",
            username ?? "(anonymous)", session);

        return context;
    }

    /// <summary>
    /// Creates an isolated browser context for parallel test execution.
    /// Each context has its own storage, cookies, and cache.
    /// </summary>
    /// <param name="testId">Unique identifier for the test to ensure isolation.</param>
    /// <param name="username">Optional username whose auth state to load.</param>
    /// <param name="session">Session name. Defaults to "default".</param>
    /// <returns>An isolated browser context.</returns>
    public async Task<IBrowserContext> CreateIsolatedContextAsync(
        string testId,
        string? username = null,
        string session = "default")
    {
        logger.LogInformation("Creating isolated context for test: {TestId}", testId);

        var options = CreateDefaultContextOptions();
        options.StorageState = null;

        if (username is not null && _authOptions.EnableStateReuse)
        {
            var statePath = GetAuthStatePath(username, session);
            if (File.Exists(statePath))
            {
                options.StorageStatePath = statePath;
            }
        }

        return await browser.NewContextAsync(options);
    }

    /// <summary>
    /// Saves the current authentication state from a browser context.
    /// </summary>
    /// <param name="context">The browser context containing the authentication state.</param>
    /// <param name="username">The username to save the state under.</param>
    /// <param name="session">The session name. Defaults to "default".</param>
    public async Task SaveAuthenticationStateAsync(
        IBrowserContext context,
        string username,
        string session = "default")
    {
        var statePath = GetAuthStatePath(username, session);

        var directory = Path.GetDirectoryName(statePath);
        if (directory is not null && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await context.StorageStateAsync(new() { Path = statePath });
        _authStates.TryAdd(BuildKey(username, session), statePath);

        logger.LogInformation(
            "Saved auth state for user {Username}, session {Session}",
            username, session);
    }

    /// <summary>
    /// Validates if an authentication state exists and is not expired.
    /// </summary>
    /// <param name="username">The username to validate.</param>
    /// <param name="session">The session name. Defaults to "default".</param>
    /// <returns>True if the state exists and is valid, false otherwise.</returns>
    public bool ValidateAuthenticationState(string username, string session = "default")
    {
        var statePath = GetAuthStatePath(username, session);

        if (!File.Exists(statePath))
        {
            logger.LogWarning(
                "Auth state not found for user {Username}, session {Session}",
                username, session);
            return false;
        }

        var fileInfo = new FileInfo(statePath);
        var expiryTime = fileInfo.LastWriteTime.AddHours(_authOptions.StateExpiryHours);

        if (DateTime.Now > expiryTime)
        {
            logger.LogWarning(
                "Auth state expired for user {Username}, session {Session}",
                username, session);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Deletes the authentication state for a specific user/session.
    /// </summary>
    /// <param name="username">The username.</param>
    /// <param name="session">The session name. If null, deletes all sessions for the user.</param>
    public void DeleteAuthenticationState(string username, string? session = null)
    {
        if (session is null)
        {
            // Delete all sessions for this user
            var userDir = Path.Combine(_authOptions.StateStoragePath, SanitizePathSegment(username));
            if (Directory.Exists(userDir))
            {
                Directory.Delete(userDir, recursive: true);

                // Remove all cached entries for this user
                var keysToRemove = _authStates.Keys
                    .Where(k => k.StartsWith($"{username}/", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                foreach (var key in keysToRemove)
                {
                    _authStates.TryRemove(key, out _);
                }

                logger.LogInformation("Deleted all auth states for user {Username}", username);
            }
        }
        else
        {
            var statePath = GetAuthStatePath(username, session);
            if (File.Exists(statePath))
            {
                File.Delete(statePath);
                _authStates.TryRemove(BuildKey(username, session), out _);
                logger.LogInformation(
                    "Deleted auth state for user {Username}, session {Session}",
                    username, session);
            }
        }
    }

    /// <summary>
    /// Clears all saved authentication states for all users.
    /// </summary>
    public void ClearAllAuthenticationStates()
    {
        var directory = _authOptions.StateStoragePath;

        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
            Directory.CreateDirectory(directory);
            _authStates.Clear();
            logger.LogInformation("Cleared all authentication states");
        }
    }

    /// <summary>
    /// Gets all available sessions for a specific user.
    /// </summary>
    /// <param name="username">The username to list sessions for.</param>
    /// <returns>Session names available for this user.</returns>
    public IEnumerable<string> GetSessionsForUser(string username)
    {
        var userDir = Path.Combine(_authOptions.StateStoragePath, SanitizePathSegment(username));

        if (!Directory.Exists(userDir))
        {
            return [];
        }

        return Directory.GetFiles(userDir, "*.json")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => name is not null)
            .Cast<string>();
    }

    /// <summary>
    /// Gets all usernames that have saved auth states.
    /// </summary>
    /// <returns>Usernames with stored auth state.</returns>
    public IEnumerable<string> GetAvailableUsers()
    {
        var directory = _authOptions.StateStoragePath;

        if (!Directory.Exists(directory))
        {
            return [];
        }

        return Directory.GetDirectories(directory)
            .Select(Path.GetFileName)
            .Where(name => name is not null)
            .Cast<string>();
    }

    /// <summary>
    /// Creates default browser context options based on configuration.
    /// </summary>
    private BrowserNewContextOptions CreateDefaultContextOptions()
    {
        return new BrowserNewContextOptions
        {
            BaseURL = _browserOptions.BaseUrl,
            ViewportSize = new ViewportSize
            {
                Width = _browserOptions.ViewportWidth,
                Height = _browserOptions.ViewportHeight
            },
            Locale = _browserOptions.DefaultLocale,
            TimezoneId = _browserOptions.DefaultTimezone,
            RecordVideoDir = _browserOptions.EnableVideo ? "videos" : null,
            RecordVideoSize = _browserOptions.EnableVideo
                ? new RecordVideoSize
                {
                    Width = _browserOptions.ViewportWidth,
                    Height = _browserOptions.ViewportHeight
                }
                : null
        };
    }

    /// <summary>
    /// Gets the file path for an authentication state: {root}/{username}/{session}.json
    /// </summary>
    private string GetAuthStatePath(string username, string session)
    {
        return Path.Combine(
            _authOptions.StateStoragePath,
            SanitizePathSegment(username),
            $"{SanitizePathSegment(session)}.json");
    }

    /// <summary>
    /// Builds a cache key for the auth states dictionary.
    /// </summary>
    private static string BuildKey(string username, string session) => $"{username}/{session}";

    /// <summary>
    /// Sanitizes a string for use as a file/directory name.
    /// Replaces invalid path characters with underscores.
    /// </summary>
    private static string SanitizePathSegment(string segment)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return string.Concat(segment.Select(c => invalid.Contains(c) ? '_' : c));
    }
}
