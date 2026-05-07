// TestDataCleanup.cs - Implementation of test data cleanup

using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Constants;
using System.Collections.Concurrent;

namespace PlaywrightTestFramework.Data.Cleanup;

/// <summary>
/// Manages cleanup of test data with tracking and automatic disposal.
/// </summary>
public class TestDataCleanup : ITestDataCleanup
{
    private readonly DataOptions _options;
    private readonly ILogger<TestDataCleanup> _logger;
    private readonly ConcurrentDictionary<string, TrackedItem> _trackedItems = new();
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestDataCleanup"/> class.
    /// </summary>
    /// <param name="options">Data management options.</param>
    /// <param name="logger">Logger instance.</param>
    public TestDataCleanup(DataOptions options, ILogger<TestDataCleanup> logger)
    {
        _options = options;
        _logger = logger;
    }

    /// <summary>
    /// Tracks a test data item for cleanup.
    /// </summary>
    public void Track(string identifier, string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);

        if (!_options.TrackGeneratedData)
        {
            return;
        }

        var item = new TrackedItem(identifier, type, DateTime.UtcNow);
        
        if (_trackedItems.TryAdd(identifier, item))
        {
            _logger.LogDebug("Tracking test data: {Type} - {Identifier}", type, identifier);
        }
    }

    /// <summary>
    /// Tracks multiple test data items for cleanup.
    /// </summary>
    public void TrackMany(IEnumerable<string> identifiers, string type)
    {
        ArgumentNullException.ThrowIfNull(identifiers);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);

        foreach (var identifier in identifiers)
        {
            Track(identifier, type);
        }
    }

    /// <summary>
    /// Cleans up all tracked test data.
    /// </summary>
    public async Task CleanupAllAsync(CancellationToken cancellationToken = default)
    {
        if (!_options.EnableAutoCleanup)
        {
            _logger.LogInformation("Auto-cleanup is disabled. Skipping cleanup.");
            return;
        }

        _logger.LogInformation("Starting cleanup of {Count} tracked items", _trackedItems.Count);

        var groupedItems = _trackedItems.Values.GroupBy(i => i.Type);

        foreach (var group in groupedItems)
        {
            await CleanupByTypeAsync(group.Key, cancellationToken).ConfigureAwait(false);
        }

        _trackedItems.Clear();
        _logger.LogInformation("Cleanup completed");
    }

    /// <summary>
    /// Cleans up test data of a specific type.
    /// </summary>
    public async Task CleanupByTypeAsync(string type, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);

        var itemsToCleanup = _trackedItems.Values
            .Where(i => i.Type == type)
            .ToList();

        if (itemsToCleanup.Count == 0)
        {
            _logger.LogDebug("No items of type {Type} to clean up", type);
            return;
        }

        _logger.LogInformation("Cleaning up {Count} items of type {Type}", itemsToCleanup.Count, type);

        // Process in batches
        var batches = itemsToCleanup.Chunk(_options.BatchSize);

        foreach (var batch in batches)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await CleanupBatchAsync(batch, cancellationToken).ConfigureAwait(false);

            // Remove cleaned items from tracking
            foreach (var item in batch)
            {
                _trackedItems.TryRemove(item.Identifier, out _);
            }
        }

        _logger.LogInformation("Completed cleanup of type {Type}", type);
    }

    /// <summary>
    /// Cleans up test data older than the specified age.
    /// </summary>
    public async Task CleanupOldDataAsync(TimeSpan maxAge, CancellationToken cancellationToken = default)
    {
        var cutoffTime = DateTime.UtcNow - maxAge;

        var oldItems = _trackedItems.Values
            .Where(i => i.CreatedAt < cutoffTime)
            .ToList();

        if (oldItems.Count == 0)
        {
            _logger.LogDebug("No old items to clean up (older than {MaxAge})", maxAge);
            return;
        }

        _logger.LogInformation("Cleaning up {Count} items older than {MaxAge}", oldItems.Count, maxAge);

        var groupedItems = oldItems.GroupBy(i => i.Type);

        foreach (var group in groupedItems)
        {
            var batches = group.Chunk(_options.BatchSize);

            foreach (var batch in batches)
            {
                cancellationToken.ThrowIfCancellationRequested();

                await CleanupBatchAsync(batch, cancellationToken).ConfigureAwait(false);

                foreach (var item in batch)
                {
                    _trackedItems.TryRemove(item.Identifier, out _);
                }
            }
        }

        _logger.LogInformation("Completed cleanup of old data");
    }

    /// <summary>
    /// Gets the count of tracked test data items.
    /// </summary>
    public int GetTrackedCount() => _trackedItems.Count;

    /// <summary>
    /// Gets the count of tracked test data items by type.
    /// </summary>
    public int GetTrackedCountByType(string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        return _trackedItems.Values.Count(i => i.Type == type);
    }

    /// <summary>
    /// Cleans up a batch of items.
    /// </summary>
    private async Task CleanupBatchAsync(
        IEnumerable<TrackedItem> batch,
        CancellationToken cancellationToken)
    {
        // This is a placeholder for actual cleanup logic
        // In a real implementation, this would:
        // 1. Connect to database/API
        // 2. Delete the test data
        // 3. Handle errors gracefully

        foreach (var item in batch)
        {
            try
            {
                _logger.LogDebug("Cleaning up {Type}: {Identifier}", item.Type, item.Identifier);

                // Simulate cleanup operation
                await Task.Delay(10, cancellationToken).ConfigureAwait(false);

                // TODO: Implement actual cleanup logic based on type
                // Example:
                // if (item.Type == "User") await _userRepository.DeleteAsync(item.Identifier);
                // if (item.Type == "Product") await _productRepository.DeleteAsync(item.Identifier);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to clean up {Type}: {Identifier}", item.Type, item.Identifier);
                // Continue with other items even if one fails
            }
        }
    }

    /// <summary>
    /// Disposes the cleanup manager and performs final cleanup.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _logger.LogInformation("Disposing TestDataCleanup");

        if (_options.EnableAutoCleanup && _trackedItems.Count > 0)
        {
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(_options.CleanupTimeoutMs));
                await CleanupAllAsync(cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Cleanup timed out after {Timeout}ms", _options.CleanupTimeoutMs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during cleanup disposal");
            }
        }

        _disposed = true;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Represents a tracked test data item.
    /// </summary>
    private sealed record TrackedItem(string Identifier, string Type, DateTime CreatedAt);
}
