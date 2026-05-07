// BrowserOptions.cs - Browser configuration options

using System.ComponentModel.DataAnnotations;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Configuration options for browser settings.
/// </summary>
public record BrowserOptions
{
    /// <summary>
    /// Gets or initializes the browser type (Chromium, Firefox, WebKit).
    /// </summary>
    [Required]
    public string Type { get; init; } = "Chromium";

    /// <summary>
    /// Gets or initializes whether to run browser in headless mode.
    /// </summary>
    public bool Headless { get; init; } = true;

    /// <summary>
    /// Gets or initializes the slow motion delay in milliseconds.
    /// </summary>
    [Range(0, 10000)]
    public int SlowMo { get; init; } = 0;

    /// <summary>
    /// Gets or initializes additional browser launch arguments.
    /// </summary>
    public string[] Args { get; init; } = [];

    /// <summary>
    /// Gets or initializes the default timeout in milliseconds.
    /// </summary>
    [Range(1000, 300000)]
    public int TimeoutMs { get; init; } = 30000;

    /// <summary>
    /// Gets or initializes the default navigation timeout in milliseconds.
    /// </summary>
    [Range(1000, 300000)]
    public int NavigationTimeoutMs { get; init; } = 30000;

    /// <summary>
    /// Gets or initializes whether to enable tracing.
    /// </summary>
    public bool EnableTracing { get; init; } = false;

    /// <summary>
    /// Gets or initializes whether to enable video recording.
    /// </summary>
    public bool EnableVideo { get; init; } = false;

    /// <summary>
    /// Gets or initializes the viewport width.
    /// </summary>
    [Range(320, 7680)]
    public int ViewportWidth { get; init; } = 1280;

    /// <summary>
    /// Gets or initializes the viewport height.
    /// </summary>
    [Range(240, 4320)]
    public int ViewportHeight { get; init; } = 720;

    /// <summary>
    /// Converts BrowserOptions to Playwright's BrowserTypeLaunchOptions.
    /// </summary>
    public BrowserTypeLaunchOptions ToLaunchOptions() => new()
    {
        Headless = Headless,
        SlowMo = SlowMo,
        Args = Args,
        Timeout = TimeoutMs
    };
}
