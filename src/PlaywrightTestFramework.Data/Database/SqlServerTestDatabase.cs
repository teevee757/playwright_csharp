// SqlServerTestDatabase.cs - SQL Server test database using Testcontainers

using Microsoft.Data.SqlClient;
using PlaywrightTestFramework.Data.Configuration;
using Testcontainers.MsSql;

namespace PlaywrightTestFramework.Data.Database;

/// <summary>
/// SQL Server test database implementation using Testcontainers.
/// </summary>
public class SqlServerTestDatabase : BaseTestDatabase
{
    private readonly MsSqlContainer _container;

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlServerTestDatabase"/> class.
    /// </summary>
    public SqlServerTestDatabase(
        MsSqlContainer container,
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
        Logger.LogInformation("Initializing SQL Server database");

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        // Create database if it doesn't exist
        var createDbSql = $@"
            IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{Options.DatabaseName}')
            BEGIN
                CREATE DATABASE [{Options.DatabaseName}];
            END";

        await using var command = new SqlCommand(createDbSql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

        Logger.LogInformation("SQL Server database initialized");

        if (Options.AutoSeed)
        {
            await SeedAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public override async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Seeding SQL Server database");

        if (!string.IsNullOrWhiteSpace(Options.SeedScriptsPath))
        {
            await ExecuteSqlDirectoryAsync(Options.SeedScriptsPath, cancellationToken).ConfigureAwait(false);
        }

        // Default seed logic can be added here
        Logger.LogInformation("SQL Server database seeded");
    }

    /// <inheritdoc/>
    public override async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Clearing SQL Server database");

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        // Disable constraints
        var disableConstraintsSql = @"
            EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';
            EXEC sp_MSforeachtable 'DELETE FROM ?';
            EXEC sp_MSforeachtable 'ALTER TABLE ? CHECK CONSTRAINT ALL';";

        await using var command = new SqlCommand(disableConstraintsSql, connection)
        {
            CommandTimeout = Options.CommandTimeoutSeconds
        };

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

        Logger.LogInformation("SQL Server database cleared");
    }

    /// <inheritdoc/>
    public override async Task<int> ExecuteSqlAsync(string sql, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        if (Options.LogSqlCommands)
        {
            Logger.LogDebug("Executing SQL: {Sql}", sql);
        }

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new SqlCommand(sql, connection)
        {
            CommandTimeout = Options.CommandTimeoutSeconds
        };

        return await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async Task CreateSnapshotAsync(string snapshotName, CancellationToken cancellationToken = default)
    {
        await base.CreateSnapshotAsync(snapshotName, cancellationToken).ConfigureAwait(false);

        if (!Options.EnableSnapshots)
        {
            return;
        }

        var snapshotDbName = $"{Options.DatabaseName}_{snapshotName}";
        var sql = $@"
            CREATE DATABASE [{snapshotDbName}] ON
            (NAME = [{Options.DatabaseName}], FILENAME = '/var/opt/mssql/data/{snapshotDbName}.ss')
            AS SNAPSHOT OF [{Options.DatabaseName}];";

        await ExecuteSqlAsync(sql, cancellationToken).ConfigureAwait(false);
        Logger.LogInformation("Created snapshot: {SnapshotName}", snapshotName);
    }

    /// <inheritdoc/>
    public override async Task RestoreSnapshotAsync(string snapshotName, CancellationToken cancellationToken = default)
    {
        await base.RestoreSnapshotAsync(snapshotName, cancellationToken).ConfigureAwait(false);

        if (!Options.EnableSnapshots)
        {
            return;
        }

        var snapshotDbName = $"{Options.DatabaseName}_{snapshotName}";
        var sql = $@"
            USE master;
            RESTORE DATABASE [{Options.DatabaseName}] FROM DATABASE_SNAPSHOT = '{snapshotDbName}';";

        await ExecuteSqlAsync(sql, cancellationToken).ConfigureAwait(false);
        Logger.LogInformation("Restored snapshot: {SnapshotName}", snapshotName);
    }

    /// <inheritdoc/>
    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync().ConfigureAwait(false);
        await _container.DisposeAsync().ConfigureAwait(false);
    }
}
