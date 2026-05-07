// MySqlTestDatabase.cs - MySQL test database using Testcontainers

using MySqlConnector;
using PlaywrightTestFramework.Data.Configuration;
using Testcontainers.MySql;

namespace PlaywrightTestFramework.Data.Database;

/// <summary>
/// MySQL test database implementation using Testcontainers.
/// </summary>
public class MySqlTestDatabase : BaseTestDatabase
{
    private readonly MySqlContainer _container;

    /// <summary>
    /// Initializes a new instance of the <see cref="MySqlTestDatabase"/> class.
    /// </summary>
    public MySqlTestDatabase(
        MySqlContainer container,
        DatabaseOptions options,
        ILogger logger)
        : base(options, logger)
    {
        _container = container;
        IsReady = true;
    }

    /// <inheritdoc/>
    public override string ConnectionString => _container.GetConnectionString();

    /// <inheritdoc/>
    public override async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Initializing MySQL database");

        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        Logger.LogInformation("MySQL database initialized");

        if (Options.AutoSeed)
        {
            await SeedAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public override async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Seeding MySQL database");

        if (!string.IsNullOrWhiteSpace(Options.SeedScriptsPath))
        {
            await ExecuteSqlDirectoryAsync(Options.SeedScriptsPath, cancellationToken).ConfigureAwait(false);
        }

        Logger.LogInformation("MySQL database seeded");
    }

    /// <inheritdoc/>
    public override async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Clearing MySQL database");

        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        // Disable foreign key checks and truncate all tables
        var clearSql = @"
            SET FOREIGN_KEY_CHECKS = 0;
            
            SELECT CONCAT('TRUNCATE TABLE ', table_schema, '.', table_name, ';')
            FROM information_schema.tables
            WHERE table_schema = DATABASE();
            
            SET FOREIGN_KEY_CHECKS = 1;";

        await using var command = new MySqlCommand(clearSql, connection)
        {
            CommandTimeout = Options.CommandTimeoutSeconds
        };

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

        Logger.LogInformation("MySQL database cleared");
    }

    /// <inheritdoc/>
    public override async Task<int> ExecuteSqlAsync(string sql, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        if (Options.LogSqlCommands)
        {
            Logger.LogDebug("Executing SQL: {Sql}", sql);
        }

        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new MySqlCommand(sql, connection)
        {
            CommandTimeout = Options.CommandTimeoutSeconds
        };

        return await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync().ConfigureAwait(false);
        await _container.DisposeAsync().ConfigureAwait(false);
    }
}
