// LoggingOptions.cs - Logging configuration options

using System.ComponentModel.DataAnnotations;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Configuration options for logging and diagnostics.
/// </summary>
public record LoggingOptions
{
    /// <summary>
    /// Gets or initializes the minimum log level (Debug, Information, Warning, Error, Critical).
    /// </summary>
    [Required]
    public string MinimumLevel { get; init; } = "Information";

    /// <summary>
    /// Gets or initializes whether to enable console logging.
    /// </summary>
    public bool EnableConsole { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to enable file logging.
    /// </summary>
    public bool EnableFile { get; init; } = true;

    /// <summary>
    /// Gets or initializes the log file path.
    /// </summary>
    public string LogFilePath { get; init; } = "logs/test-execution.log";

    /// <summary>
    /// Gets or initializes whether to enable structured logging.
    /// </summary>
    public bool EnableStructuredLogging { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to sanitize sensitive data in logs.
    /// </summary>
    public bool SanitizeSensitiveData { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to include timestamps in logs.
    /// </summary>
    public bool IncludeTimestamps { get; init; } = true;

    /// <summary>
    /// Gets or initializes whether to include source context in logs.
    /// </summary>
    public bool IncludeSourceContext { get; init; } = true;
}
