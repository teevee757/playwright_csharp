// BrowserFactory.cs - Factory for creating and configuring Playwright browser instances

using PlaywrightTestFramework.Core.Configuration;
using PlaywrightTestFramework.Core.Constants;

namespace PlaywrightTestFramework.Core.Browser;

/// <summary>
/// Factory for creating and configuring Playwright browser instances.
/// Supports Chromium, Firefox, and WebKit browsers with headless/headed modes and mobile emulation.
/// </summary>
public class BrowserFactory(IConfiguration configuration, ILogger<BrowserFactory> logger)
{
    private readonly BrowserOptions _options = configuration
        .GetSection("Browser")
        .Get<BrowserOptions>() ?? new();

    private IPlaywright? _playwright;

    /// <summary>
    /// Creates a browser instance based on the specified browser type.
    /// </summary>
    /// <param name="browserType">The type of browser to create (Chromium, Firefox, or WebKit).</param>
    /// <returns>A configured browser instance.</returns>
    /// <exception cref="ArgumentException">Thrown when an unsupported browser type is specified.</exception>
    public async Task<IBrowser> CreateBrowserAsync(BrowserType browserType = BrowserType.Chromium)
    {
        logger.LogInformation("Creating {BrowserType} browser in {Mode} mode",
            browserType,
            _options.Headless ? "headless" : "headed");

        _playwright ??= await Playwright.CreateAsync();

        var launchOptions = _options.ToLaunchOptions();

        return browserType switch
        {
            BrowserType.Chromium => await _playwright.Chromium.LaunchAsync(launchOptions),
            BrowserType.Firefox => await _playwright.Firefox.LaunchAsync(launchOptions),
            BrowserType.Webkit => await _playwright.Webkit.LaunchAsync(launchOptions),
            _ => throw new ArgumentException($"Unsupported browser type: {browserType}", nameof(browserType))
        };
    }

    /// <summary>
    /// Creates a browser instance based on the browser type specified in configuration.
    /// </summary>
    /// <returns>A configured browser instance.</returns>
    public async Task<IBrowser> CreateBrowserAsync()
    {
        var browserType = Enum.Parse<BrowserType>(_options.Type, ignoreCase: true);
        return await CreateBrowserAsync(browserType);
    }

    /// <summary>
    /// Creates a browser context with mobile device emulation.
    /// </summary>
    /// <param name="browser">The browser instance to create the context from.</param>
    /// <param name="deviceName">The name of the device to emulate (e.g., "iPhone 13", "Pixel 5").</param>
    /// <returns>A browser context configured for mobile device emulation.</returns>
    public async Task<IBrowserContext> CreateMobileContextAsync(IBrowser browser, string deviceName)
    {
        logger.LogInformation("Creating mobile context for device: {DeviceName}", deviceName);

        _playwright ??= await Playwright.CreateAsync();

        var device = _playwright.Devices[deviceName];

        var contextOptions = new BrowserNewContextOptions(device)
        {
            Locale = GlobalConstants.Localization.DefaultLocale,
            TimezoneId = GlobalConstants.Localization.DefaultTimezone
        };

        return await browser.NewContextAsync(contextOptions);
    }

    /// <summary>
    /// Disposes the Playwright instance.
    /// </summary>
    public void Dispose()
    {
        _playwright?.Dispose();
    }
}

/// <summary>
/// Enumeration of supported browser types.
/// </summary>
public enum BrowserType
{
    /// <summary>
    /// Chromium browser (Chrome, Edge).
    /// </summary>
    Chromium,

    /// <summary>
    /// Firefox browser.
    /// </summary>
    Firefox,

    /// <summary>
    /// WebKit browser (Safari).
    /// </summary>
    Webkit
}
