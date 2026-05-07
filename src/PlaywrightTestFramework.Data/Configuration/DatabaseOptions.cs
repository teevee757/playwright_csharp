// DatabaseOptions.cs - Database configuration options

using PlaywrightTestFramework.Data.Constants;

namespace PlaywrightTestFramework.Data.Configuration;

/// <summary>
/// Configuration options for test database management.
/// </summary>
public record DatabaseOptions
{
    /// <summary>
    /// Gets or initializes the database provider (SqlServer, PostgreSQL, MySQL, SQLite, InMemory).
    /// </summary>
    [Required]
    public string Provider { get; init; } = DataConstants.Database.DefaultProvider;

    /// <summary>
    /// Gets or initializes the database name.
    /// </summary>
    [Required]
    public string DatabaseName { get; init; } = DataConstants.Database.DefaultDatabaseName;

    /// <summary>
    /// Gets or initializes the database username.
    /// </summary>
    public string Username { get; init; } = DataConstants.Database.DefaultUsername;

    /// <summary>
    /// Gets or initializes the database password.
    /// </summary>
    public string Password { get; init; } = DataConstants.Database.DefaultPassword;

    /// <summary>
    /// Gets or initializes the connection string (overrides other settings if provided).
    /// </summary>
    public string? ConnectionString { get; init; }

    /// <summary>
    /// Gets or initializes whether to use Testcontainers for database provisioning.
    /// </summary>
    public bool UseTestcontainers { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to automatically seed the database on initialization.
    /// </summary>
    public bool AutoSeed { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to automatically clear the database after tests.
    /// </summary>
    public bool AutoClear { get; init; } = true;

    /// <summary>
    /// Gets or initializes the command timeout in seconds.
    /// </summary>
    [Range(DataConstants.Database.MinCommandTimeoutSeconds, DataConstants.Database.MaxCommandTimeoutSeconds)]
    public int CommandTimeoutSeconds { get; init; } = DataConstants.Database.DefaultCommandTimeoutSeconds;

    /// <summary>
    /// Gets or initializes whether to enable database snapshots for fast reset.
    /// </summary>
    public bool EnableSnapshots { get; init; } = false;

    /// <summary>
    /// Gets or initializes the path to SQL seed scripts.
    /// </summary>
    public string? SeedScriptsPath { get; init; }

    /// <summary>
    /// Gets or initializes whether to log SQL commands.
    /// </summary>
    public bool LogSqlCommands { get; init; } = false;

    /// <summary>
    /// Gets or initializes the seeding strategy to use.
    /// Options: "EfCore" (LINQ-based) or "Sql" (raw SQL-based).
    /// </summary>
    public string SeedingStrategy { get; init; } = DataConstants.Database.DefaultSeedingStrategy;
}
