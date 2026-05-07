// ApiOptions.cs - API configuration options

using System.ComponentModel.DataAnnotations;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Configuration options for API testing.
/// </summary>
public record ApiOptions
{
    /// <summary>
    /// Gets or initializes the base URL for API requests.
    /// </summary>
    [Required]
    [Url]
    public required string BaseUrl { get; init; }

    /// <summary>
    /// Gets or initializes the timeout for API requests in seconds.
    /// </summary>
    [Range(1, 300)]
    public int TimeoutSeconds { get; init; } = 30;

    /// <summary>
    /// Gets or initializes default headers for API requests.
    /// </summary>
    public Dictionary<string, string> Headers { get; init; } = [];

    /// <summary>
    /// Gets or initializes whether to ignore SSL certificate errors.
    /// </summary>
    public bool IgnoreSslErrors { get; init; } = false;

    /// <summary>
    /// Gets or initializes the maximum number of retry attempts.
    /// </summary>
    [Range(0, 10)]
    public int MaxRetries { get; init; } = 3;

    /// <summary>
    /// Gets or initializes the retry delay in milliseconds.
    /// </summary>
    [Range(100, 10000)]
    public int RetryDelayMs { get; init; } = 1000;
}
