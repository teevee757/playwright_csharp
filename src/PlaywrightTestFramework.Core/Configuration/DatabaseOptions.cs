// DatabaseOptions.cs - Database configuration options

using System.ComponentModel.DataAnnotations;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Configuration options for database testing.
/// </summary>
public record DatabaseOptions
{
    /// <summary>
    /// Gets or initializes the database connection string.
    /// </summary>
    [Required]
    public required string ConnectionString { get; init; }

    /// <summary>
    /// Gets or initializes the database provider (SqlServer, PostgreSQL, MySQL, SQLite).
    /// </summary>
    [Required]
    public string Provider { get; init; } = "SqlServer";

    /// <summary>
    /// Gets or initializes whether to use in-memory database.
    /// </summary>
    public bool UseInMemory { get; init; } = false;

    /// <summary>
    /// Gets or initializes the command timeout in seconds.
    /// </summary>
    [Range(1, 300)]
    public int CommandTimeoutSeconds { get; init; } = 30;

    /// <summary>
    /// Gets or initializes whether to enable query logging.
    /// </summary>
    public bool EnableQueryLogging { get; init; } = false;

    /// <summary>
    /// Gets or initializes whether to enable sensitive data logging.
    /// </summary>
    public bool EnableSensitiveDataLogging { get; init; } = false;

    /// <summary>
    /// Gets or initializes whether to automatically rollback transactions.
    /// </summary>
    public bool AutoRollback { get; init; } = true;
}
