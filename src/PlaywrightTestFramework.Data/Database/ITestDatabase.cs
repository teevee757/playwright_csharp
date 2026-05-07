// ITestDatabase.cs - Interface for test database operations

namespace PlaywrightTestFramework.Data.Database;

/// <summary>
/// Interface for test database operations including seeding and cleanup.
/// </summary>
public interface ITestDatabase : IAsyncDisposable
{
    /// <summary>
    /// Gets the connection string for the test database.
    /// </summary>
    string ConnectionString { get; }

    /// <summary>
    /// Gets whether the database is ready for use.
    /// </summary>
    bool IsReady { get; }

    /// <summary>
    /// Initializes the database schema.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Seeds the database with test data.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SeedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all data from the database.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ClearAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Resets the database to initial state (clear + seed).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ResetAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a SQL command against the database.
    /// </summary>
    /// <param name="sql">SQL command to execute.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<int> ExecuteSqlAsync(string sql, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a snapshot of the current database state.
    /// </summary>
    /// <param name="snapshotName">Name of the snapshot.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task CreateSnapshotAsync(string snapshotName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Restores the database from a snapshot.
    /// </summary>
    /// <param name="snapshotName">Name of the snapshot to restore.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task RestoreSnapshotAsync(string snapshotName, CancellationToken cancellationToken = default);
}
