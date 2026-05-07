// AuthenticationOptions.cs - Authentication configuration options

using System.ComponentModel.DataAnnotations;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Configuration options for authentication and session management.
/// </summary>
public record AuthenticationOptions
{
    /// <summary>
    /// Gets or initializes whether to enable authentication state reuse.
    /// </summary>
    public bool EnableStateReuse { get; init; } = true;

    /// <summary>
    /// Gets or initializes the directory path for storing authentication states.
    /// </summary>
    [Required]
    public string StateStoragePath { get; init; } = "auth-states";

    /// <summary>
    /// Gets or initializes the default authentication profile name.
    /// </summary>
    public string DefaultProfile { get; init; } = "default";

    /// <summary>
    /// Gets or initializes the authentication timeout in seconds.
    /// </summary>
    [Range(1, 300)]
    public int TimeoutSeconds { get; init; } = 30;

    /// <summary>
    /// Gets or initializes whether to validate authentication state before tests.
    /// </summary>
    public bool ValidateBeforeTests { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to re-authenticate on expiry.
    /// </summary>
    public bool ReAuthenticateOnExpiry { get; init; } = true;

    /// <summary>
    /// Gets or initializes the authentication state expiry time in hours.
    /// </summary>
    [Range(1, 168)]
    public int StateExpiryHours { get; init; } = 24;
}
