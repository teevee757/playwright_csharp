// SqliteTestDatabase.cs - SQLite test database (file-based)

using Microsoft.Data.Sqlite;
using PlaywrightTestFramework.Data.Configuration;

namespace PlaywrightTestFramework.Data.Database;

/// <summary>
/// SQLite test database implementation (file-based or in-memory).
/// </summary>
public class SqliteTestDatabase : BaseTestDatabase
{
    private readonly string _connectionString;
    private readonly string? _databasePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="SqliteTestDatabase"/> class.
    /// </summary>
    public SqliteTestDatabase(DatabaseOptions options, ILogger logger)
        : base(options, logger)
    {
        _databasePath = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? Path.Combine(Path.GetTempPath(), $"{options.DatabaseName}.db")
            : null;

        _connectionString = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? $"Data Source={_databasePath};Mode=ReadWriteCreate"
            : options.ConnectionString;

        IsReady = true;
    }

    /// <inheritdoc/>
    public override string ConnectionString => _connectionString;

    /// <inheritdoc/>
    public override async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Initializing SQLite database");

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        Logger.LogInformation("SQLite database initialized");

        if (Options.AutoSeed)
        {
            await SeedAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public override async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Seeding SQLite database");

        if (!string.IsNullOrWhiteSpace(Options.SeedScriptsPath))
        {
            await ExecuteSqlDirectoryAsync(Options.SeedScriptsPath, cancellationToken).ConfigureAwait(false);
        }

        Logger.LogInformation("SQLite database seeded");
    }

    /// <inheritdoc/>
    public override async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Clearing SQLite database");

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        // Get all table names
        var getTablesSql = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'";
        await using var getTablesCmd = new SqliteCommand(getTablesSql, connection);

        var tables = new List<string>();
        await using (var reader = await getTablesCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
        {
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                tables.Add(reader.GetString(0));
            }
        }

        // Disable foreign keys and delete from all tables
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        await using (var pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = OFF", connection, transaction))
        {
            await pragmaCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var table in tables)
        {
            await using var deleteCmd = new SqliteCommand($"DELETE FROM {table}", connection, transaction);
            await deleteCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        await using (var pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON", connection, transaction))
        {
            await pragmaCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

        Logger.LogInformation("SQLite database cleared");
    }

    /// <inheritdoc/>
    public override async Task<int> ExecuteSqlAsync(string sql, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        if (Options.LogSqlCommands)
        {
            Logger.LogDebug("Executing SQL: {Sql}", sql);
        }

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new SqliteCommand(sql, connection)
        {
            CommandTimeout = Options.CommandTimeoutSeconds
        };

        return await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync().ConfigureAwait(false);

        // Delete the database file if it exists
        if (!string.IsNullOrWhiteSpace(_databasePath) && File.Exists(_databasePath))
        {
            try
            {
                File.Delete(_databasePath);
                Logger.LogInformation("Deleted SQLite database file: {Path}", _databasePath);
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Failed to delete SQLite database file: {Path}", _databasePath);
            }
        }
    }
}
