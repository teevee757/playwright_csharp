// ParallelOptions.cs - Parallel execution configuration options

using System.ComponentModel.DataAnnotations;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Configuration options for parallel test execution.
/// </summary>
public record ParallelOptions
{
    /// <summary>
    /// Gets or initializes whether to enable parallel execution.
    /// </summary>
    public bool EnableParallelExecution { get; init; } = true;

    /// <summary>
    /// Gets or initializes the maximum degree of parallelism (number of workers).
    /// </summary>
    [Range(1, 32)]
    public int MaxDegreeOfParallelism { get; init; } = 4;

    /// <summary>
    /// Gets or initializes the parallel execution scope (Scenario, Feature, Suite).
    /// </summary>
    [Required]
    public string Scope { get; init; } = "Scenario";

    /// <summary>
    /// Gets or initializes whether to enable test sharding.
    /// </summary>
    public bool EnableSharding { get; init; } = false;

    /// <summary>
    /// Gets or initializes the shard index (0-based).
    /// </summary>
    [Range(0, 99)]
    public int ShardIndex { get; init; } = 0;

    /// <summary>
    /// Gets or initializes the total number of shards.
    /// </summary>
    [Range(1, 100)]
    public int TotalShards { get; init; } = 1;
}
