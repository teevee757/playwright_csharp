// PostgreSqlTestDatabase.cs - PostgreSQL test database using Testcontainers

using Npgsql;
using PlaywrightTestFramework.Data.Configuration;
using Testcontainers.PostgreSql;

namespace PlaywrightTestFramework.Data.Database;

/// <summary>
/// PostgreSQL test database implementation using Testcontainers.
/// </summary>
public class PostgreSqlTestDatabase : BaseTestDatabase
{
    private readonly PostgreSqlContainer _container;

    /// <summary>
    /// Initializes a new instance of the <see cref="PostgreSqlTestDatabase"/> class.
    /// </summary>
    public PostgreSqlTestDatabase(
        PostgreSqlContainer container,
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
        Logger.LogInformation("Initializing PostgreSQL database");

        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        Logger.LogInformation("PostgreSQL database initialized");

        if (Options.AutoSeed)
        {
            await SeedAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public override async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Seeding PostgreSQL database");

        if (!string.IsNullOrWhiteSpace(Options.SeedScriptsPath))
        {
            await ExecuteSqlDirectoryAsync(Options.SeedScriptsPath, cancellationToken).ConfigureAwait(false);
        }

        Logger.LogInformation("PostgreSQL database seeded");
    }

    /// <inheritdoc/>
    public override async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Clearing PostgreSQL database");

        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        // Disable triggers and truncate all tables
        var clearSql = @"
            DO $$ 
            DECLARE 
                r RECORD;
            BEGIN
                FOR r IN (SELECT tablename FROM pg_tables WHERE schemaname = 'public') LOOP
                    EXECUTE 'TRUNCATE TABLE ' || quote_ident(r.tablename) || ' CASCADE';
                END LOOP;
            END $$;";

        await using var command = new NpgsqlCommand(clearSql, connection)
        {
            CommandTimeout = Options.CommandTimeoutSeconds
        };

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

        Logger.LogInformation("PostgreSQL database cleared");
    }

    /// <inheritdoc/>
    public override async Task<int> ExecuteSqlAsync(string sql, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        if (Options.LogSqlCommands)
        {
            Logger.LogDebug("Executing SQL: {Sql}", sql);
        }

        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(sql, connection)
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
