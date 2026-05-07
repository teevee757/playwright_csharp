// ContextManager.cs - Manager for browser contexts and authentication state

using System.Collections.Concurrent;
using PlaywrightTestFramework.Core.Configuration;

namespace PlaywrightTestFramework.Core.Browser;

/// <summary>
/// Manages browser contexts with authentication state reuse and isolation for parallel execution.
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
    /// <param name="authProfile">Optional authentication profile name to load saved state.</param>
    /// <param name="options">Optional browser context options.</param>
    /// <returns>A configured browser context.</returns>
    public async Task<IBrowserContext> CreateContextAsync(
        string? authProfile = null,
        BrowserNewContextOptions? options = null)
    {
        options ??= CreateDefaultContextOptions();

        // Load authentication state if profile specified and state reuse is enabled
        if (authProfile is not null && _authOptions.EnableStateReuse)
        {
            var statePath = GetAuthStatePath(authProfile);
            if (File.Exists(statePath))
            {
                logger.LogInformation("Loading authentication state from profile: {Profile}", authProfile);
                options.StorageStatePath = statePath;
                _authStates.TryAdd(authProfile, statePath);
            }
            else
            {
                logger.LogWarning("Authentication state file not found for profile: {Profile}", authProfile);
            }
        }

        var context = await browser.NewContextAsync(options);

        // Set default timeouts from configuration
        context.SetDefaultTimeout(_browserOptions.TimeoutMs);
        context.SetDefaultNavigationTimeout(_browserOptions.NavigationTimeoutMs);

        logger.LogInformation("Created browser context with profile: {Profile}", authProfile ?? "none");

        return context;
    }

    /// <summary>
    /// Creates an isolated browser context for parallel test execution.
    /// Each context has its own storage, cookies, and cache.
    /// </summary>
    /// <param name="testId">Unique identifier for the test to ensure isolation.</param>
    /// <param name="authProfile">Optional authentication profile name.</param>
    /// <returns>An isolated browser context.</returns>
    public async Task<IBrowserContext> CreateIsolatedContextAsync(
        string testId,
        string? authProfile = null)
    {
        logger.LogInformation("Creating isolated context for test: {TestId}", testId);

        var options = CreateDefaultContextOptions();

        // Ensure complete isolation by using unique storage state
        options.StorageState = null;

        // Load authentication state if specified
        if (authProfile is not null && _authOptions.EnableStateReuse)
        {
            var statePath = GetAuthStatePath(authProfile);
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
    /// <param name="profileName">The profile name to save the state under.</param>
    public async Task SaveAuthenticationStateAsync(
        IBrowserContext context,
        string profileName)
    {
        var statePath = GetAuthStatePath(profileName);

        // Ensure directory exists
        var directory = Path.GetDirectoryName(statePath);
        if (directory is not null && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await context.StorageStateAsync(new() { Path = statePath });
        _authStates.TryAdd(profileName, statePath);

        logger.LogInformation("Saved authentication state to profile: {Profile}", profileName);
    }

    /// <summary>
    /// Validates if an authentication state exists and is not expired.
    /// </summary>
    /// <param name="profileName">The profile name to validate.</param>
    /// <returns>True if the state exists and is valid, false otherwise.</returns>
    public bool ValidateAuthenticationState(string profileName)
    {
        var statePath = GetAuthStatePath(profileName);

        if (!File.Exists(statePath))
        {
            logger.LogWarning("Authentication state not found for profile: {Profile}", profileName);
            return false;
        }

        // Check if state has expired
        var fileInfo = new FileInfo(statePath);
        var expiryTime = fileInfo.LastWriteTime.AddHours(_authOptions.StateExpiryHours);

        if (DateTime.Now > expiryTime)
        {
            logger.LogWarning("Authentication state expired for profile: {Profile}", profileName);
            return false;
        }

        logger.LogInformation("Authentication state is valid for profile: {Profile}", profileName);
        return true;
    }

    /// <summary>
    /// Deletes the authentication state for a specific profile.
    /// </summary>
    /// <param name="profileName">The profile name to delete.</param>
    public void DeleteAuthenticationState(string profileName)
    {
        var statePath = GetAuthStatePath(profileName);

        if (File.Exists(statePath))
        {
            File.Delete(statePath);
            _authStates.TryRemove(profileName, out _);
            logger.LogInformation("Deleted authentication state for profile: {Profile}", profileName);
        }
    }

    /// <summary>
    /// Clears all saved authentication states.
    /// </summary>
    public void ClearAllAuthenticationStates()
    {
        var directory = _authOptions.StateStoragePath;

        if (Directory.Exists(directory))
        {
            foreach (var file in Directory.GetFiles(directory, "*.json"))
            {
                File.Delete(file);
            }

            _authStates.Clear();
            logger.LogInformation("Cleared all authentication states");
        }
    }

    /// <summary>
    /// Gets the list of available authentication profiles.
    /// </summary>
    /// <returns>A list of profile names.</returns>
    public IEnumerable<string> GetAvailableProfiles()
    {
        var directory = _authOptions.StateStoragePath;

        if (!Directory.Exists(directory))
        {
            return [];
        }

        return Directory.GetFiles(directory, "*.json")
            .Select(Path.GetFileNameWithoutExtension)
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
            ViewportSize = new ViewportSize
            {
                Width = _browserOptions.ViewportWidth,
                Height = _browserOptions.ViewportHeight
            },
            Locale = "en-US",
            TimezoneId = "America/New_York",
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
    /// Gets the file path for an authentication state profile.
    /// </summary>
    private string GetAuthStatePath(string profileName)
    {
        return Path.Combine(_authOptions.StateStoragePath, $"{profileName}.json");
    }
}
