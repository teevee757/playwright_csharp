// BaseTestDatabase.cs - Base class for test database implementations

using PlaywrightTestFramework.Data.Configuration;
using System.Collections.Concurrent;

namespace PlaywrightTestFramework.Data.Database;

/// <summary>
/// Base class for test database implementations providing common functionality.
/// </summary>
public abstract class BaseTestDatabase : ITestDatabase
{
    protected readonly DatabaseOptions Options;
    protected readonly ILogger Logger;
    private readonly ConcurrentDictionary<string, byte[]> _snapshots = new();
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseTestDatabase"/> class.
    /// </summary>
    protected BaseTestDatabase(DatabaseOptions options, ILogger logger)
    {
        Options = options;
        Logger = logger;
    }

    /// <inheritdoc/>
    public abstract string ConnectionString { get; }

    /// <inheritdoc/>
    public bool IsReady { get; protected set; }

    /// <inheritdoc/>
    public abstract Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <inheritdoc/>
    public abstract Task SeedAsync(CancellationToken cancellationToken = default);

    /// <inheritdoc/>
    public abstract Task ClearAsync(CancellationToken cancellationToken = default);

    /// <inheritdoc/>
    public virtual async Task ResetAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Resetting database");
        await ClearAsync(cancellationToken).ConfigureAwait(false);
        
        if (Options.AutoSeed)
        {
            await SeedAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public abstract Task<int> ExecuteSqlAsync(string sql, CancellationToken cancellationToken = default);

    /// <inheritdoc/>
    public virtual Task CreateSnapshotAsync(string snapshotName, CancellationToken cancellationToken = default)
    {
        if (!Options.EnableSnapshots)
        {
            Logger.LogWarning("Snapshots are disabled in configuration");
            return Task.CompletedTask;
        }

        Logger.LogInformation("Creating snapshot: {SnapshotName}", snapshotName);
        // Default implementation - override in derived classes for database-specific snapshots
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public virtual Task RestoreSnapshotAsync(string snapshotName, CancellationToken cancellationToken = default)
    {
        if (!Options.EnableSnapshots)
        {
            Logger.LogWarning("Snapshots are disabled in configuration");
            return Task.CompletedTask;
        }

        Logger.LogInformation("Restoring snapshot: {SnapshotName}", snapshotName);
        // Default implementation - override in derived classes for database-specific snapshots
        return Task.CompletedTask;
    }

    /// <summary>
    /// Executes SQL scripts from a file.
    /// </summary>
    protected async Task ExecuteSqlFileAsync(string filePath, CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            Logger.LogWarning("SQL file not found: {FilePath}", filePath);
            return;
        }

        Logger.LogInformation("Executing SQL file: {FilePath}", filePath);
        var sql = await File.ReadAllTextAsync(filePath, cancellationToken).ConfigureAwait(false);
        
        // Split by GO statements (SQL Server) or semicolons
        var batches = sql.Split(new[] { "\nGO\n", "\nGO\r\n", ";\n" }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var batch in batches)
        {
            var trimmedBatch = batch.Trim();
            if (!string.IsNullOrWhiteSpace(trimmedBatch))
            {
                await ExecuteSqlAsync(trimmedBatch, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Executes all SQL scripts in a directory.
    /// </summary>
    protected async Task ExecuteSqlDirectoryAsync(string directoryPath, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(directoryPath))
        {
            Logger.LogWarning("SQL directory not found: {DirectoryPath}", directoryPath);
            return;
        }

        Logger.LogInformation("Executing SQL scripts from: {DirectoryPath}", directoryPath);
        var sqlFiles = Directory.GetFiles(directoryPath, "*.sql", SearchOption.TopDirectoryOnly)
            .OrderBy(f => f);

        foreach (var sqlFile in sqlFiles)
        {
            await ExecuteSqlFileAsync(sqlFile, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public virtual async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        Logger.LogInformation("Disposing test database");

        if (Options.AutoClear)
        {
            try
            {
                await ClearAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error during database cleanup");
            }
        }

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
