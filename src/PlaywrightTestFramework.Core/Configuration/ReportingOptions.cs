// ReportingOptions.cs - Test reporting configuration options

using System.ComponentModel.DataAnnotations;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Configuration options for test reporting.
/// </summary>
public record ReportingOptions
{
    /// <summary>
    /// Gets or initializes whether to enable test reporting.
    /// </summary>
    public bool Enabled { get; init; } = true;

    /// <summary>
    /// Gets or initializes the output directory for test reports.
    /// </summary>
    [Required]
    public string OutputDirectory { get; init; } = "TestResults";

    /// <summary>
    /// Gets or initializes the report formats (HTML, JSON, JUnit).
    /// </summary>
    public string[] Formats { get; init; } = ["HTML", "JSON"];

    /// <summary>
    /// Gets or initializes whether to capture screenshots on failure.
    /// </summary>
    public bool CaptureScreenshotsOnFailure { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to capture traces on failure.
    /// </summary>
    public bool CaptureTracesOnFailure { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to capture console logs.
    /// </summary>
    public bool CaptureConsoleLogs { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to capture network activity.
    /// </summary>
    public bool CaptureNetworkActivity { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to include execution summary.
    /// </summary>
    public bool IncludeExecutionSummary { get; init; } = true;
}
