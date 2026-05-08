// BrowserOptions.cs - Browser configuration options

using System.ComponentModel.DataAnnotations;
using PlaywrightTestFramework.Core.Constants;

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
    public string Type { get; init; } = BrowserConstants.Defaults.Type;

    /// <summary>
    /// Gets or initializes whether to run browser in headless mode.
    /// </summary>
    public bool Headless { get; init; } = BrowserConstants.Defaults.Headless;

    /// <summary>
    /// Gets or initializes the slow motion delay in milliseconds.
    /// </summary>
    [Range(BrowserConstants.Defaults.MinSlowMo, BrowserConstants.Defaults.MaxSlowMo)]
    public int SlowMo { get; init; } = BrowserConstants.Defaults.SlowMo;

    /// <summary>
    /// Gets or initializes additional browser launch arguments.
    /// </summary>
    public string[] Args { get; init; } = [];

    /// <summary>
    /// Gets or initializes the default timeout in milliseconds.
    /// </summary>
    [Range(GlobalConstants.Timeouts.ShortMs, GlobalConstants.Timeouts.LongMs)]
    public int TimeoutMs { get; init; } = GlobalConstants.Timeouts.DefaultMs;

    /// <summary>
    /// Gets or initializes the default navigation timeout in milliseconds.
    /// </summary>
    [Range(GlobalConstants.Timeouts.ShortMs, GlobalConstants.Timeouts.LongMs)]
    public int NavigationTimeoutMs { get; init; } = GlobalConstants.Timeouts.NavigationMs;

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
    [Range(GlobalConstants.Viewport.MinWidth, GlobalConstants.Viewport.MaxWidth)]
    public int ViewportWidth { get; init; } = GlobalConstants.Viewport.DefaultWidth;

    /// <summary>
    /// Gets or initializes the viewport height.
    /// </summary>
    [Range(GlobalConstants.Viewport.MinHeight, GlobalConstants.Viewport.MaxHeight)]
    public int ViewportHeight { get; init; } = GlobalConstants.Viewport.DefaultHeight;

    /// <summary>
    /// Gets or initializes the base URL for the application under test.
    /// When set, page.GotoAsync("/path") resolves relative to this URL.
    /// </summary>
    public string? BaseUrl { get; init; }

    /// <summary>
    /// Gets or initializes the default locale for browser contexts.
    /// </summary>
    public string DefaultLocale { get; init; } = GlobalConstants.Localization.DefaultLocale;

    /// <summary>
    /// Gets or initializes the default timezone for browser contexts.
    /// </summary>
    public string DefaultTimezone { get; init; } = GlobalConstants.Localization.DefaultTimezone;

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
