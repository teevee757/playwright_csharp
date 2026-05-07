// ITestDataCleanup.cs - Interface for test data cleanup

namespace PlaywrightTestFramework.Data.Cleanup;

/// <summary>
/// Interface for test data cleanup operations.
/// </summary>
public interface ITestDataCleanup : IAsyncDisposable
{
    /// <summary>
    /// Tracks a test data item for cleanup.
    /// </summary>
    /// <param name="identifier">Unique identifier for the test data.</param>
    /// <param name="type">Type of test data (e.g., "User", "Product").</param>
    void Track(string identifier, string type);

    /// <summary>
    /// Tracks multiple test data items for cleanup.
    /// </summary>
    /// <param name="identifiers">Collection of unique identifiers.</param>
    /// <param name="type">Type of test data.</param>
    void TrackMany(IEnumerable<string> identifiers, string type);

    /// <summary>
    /// Cleans up all tracked test data.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task CleanupAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Cleans up test data of a specific type.
    /// </summary>
    /// <param name="type">Type of test data to clean up.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task CleanupByTypeAsync(string type, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cleans up test data older than the specified age.
    /// </summary>
    /// <param name="maxAge">Maximum age of test data to keep.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task CleanupOldDataAsync(TimeSpan maxAge, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the count of tracked test data items.
    /// </summary>
    /// <returns>Number of tracked items.</returns>
    int GetTrackedCount();

    /// <summary>
    /// Gets the count of tracked test data items by type.
    /// </summary>
    /// <param name="type">Type of test data.</param>
    /// <returns>Number of tracked items of the specified type.</returns>
    int GetTrackedCountByType(string type);
}
