// DataOptions.cs - Test data management configuration options

using PlaywrightTestFramework.Data.Constants;

namespace PlaywrightTestFramework.Data.Configuration;

/// <summary>
/// Configuration options for test data management.
/// </summary>
public record DataOptions
{
    /// <summary>
    /// Gets or initializes the locale for data generation.
    /// </summary>
    [Required]
    public string Locale { get; init; } = DataConstants.Defaults.Locale;

    /// <summary>
    /// Gets or initializes the seed for reproducible data generation.
    /// Set to null for random data each time.
    /// </summary>
    public int? Seed { get; init; } = DataConstants.Defaults.Seed;

    /// <summary>
    /// Gets or initializes whether to enable automatic cleanup of test data.
    /// </summary>
    public bool EnableAutoCleanup { get; init; } = true;

    /// <summary>
    /// Gets or initializes the cleanup timeout in milliseconds.
    /// </summary>
    [Range(DataConstants.Cleanup.DefaultTimeoutMs, DataConstants.Cleanup.MaxTimeoutMs)]
    public int CleanupTimeoutMs { get; init; } = DataConstants.Cleanup.DefaultTimeoutMs;

    /// <summary>
    /// Gets or initializes the maximum age in hours for test data before cleanup.
    /// </summary>
    [Range(1, 168)]  // 1 hour to 1 week
    public int MaxDataAgeHours { get; init; } = DataConstants.Cleanup.MaxAgeHours;

    /// <summary>
    /// Gets or initializes whether to use unique identifiers for test data.
    /// </summary>
    public bool UseUniqueIdentifiers { get; init; } = true;

    /// <summary>
    /// Gets or initializes the default password for test users.
    /// </summary>
    [Required]
    [MinLength(DataConstants.TestUsers.MinPasswordLength)]
    [MaxLength(DataConstants.TestUsers.MaxPasswordLength)]
    public string DefaultPassword { get; init; } = DataConstants.TestUsers.DefaultPassword;

    /// <summary>
    /// Gets or initializes whether to track generated test data for cleanup.
    /// </summary>
    public bool TrackGeneratedData { get; init; } = true;

    /// <summary>
    /// Gets or initializes the batch size for bulk operations.
    /// </summary>
    [Range(1, 1000)]
    public int BatchSize { get; init; } = DataConstants.Cleanup.BatchSize;
}
