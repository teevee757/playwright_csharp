// BrowserHooks.cs - Reqnroll hooks for browser lifecycle and auth state management

using PlaywrightTestFramework.Core.Browser;
using PlaywrightTestFramework.Core.Configuration;
using PlaywrightTestFramework.Core.Orchestration.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace PlaywrightTestFramework.Tests.BDD.Hooks;

/// <summary>
/// Manages browser, context, and page lifecycle per scenario.
/// Integrates with the orchestration manifest for auth context.
/// </summary>
[Binding]
public class BrowserHooks
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;
    private static ContextManager? _contextManager;

    private IBrowserContext? _context;
    private IPage? _page;

    [BeforeTestRun]
    public static async Task SetupBrowser()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(FindProjectRoot() ?? Directory.GetCurrentDirectory())
            .AddJsonFile("config/appsettings.json", optional: true)
            .AddJsonFile($"config/appsettings.{Environment.GetEnvironmentVariable("TEST_ENVIRONMENT") ?? "Development"}.json", optional: true)
            .AddEnvironmentVariables("TEST_")
            .Build();

        var browserOptions = configuration.GetSection("Browser").Get<BrowserOptions>() ?? new();

        _playwright = await Playwright.CreateAsync();

        var browserType = browserOptions.Type.ToLowerInvariant() switch
        {
            "firefox" => _playwright.Firefox,
            "webkit" => _playwright.Webkit,
            _ => _playwright.Chromium
        };

        _browser = await browserType.LaunchAsync(browserOptions.ToLaunchOptions());

        var logger = NullLogger<ContextManager>.Instance;
        _contextManager = new ContextManager(_browser, configuration, logger);
    }

    [BeforeScenario]
    public async Task CreateContext(ScenarioContext scenarioContext)
    {
        if (_contextManager is null)
            return;

        // Check if orchestration provides auth context
        string? username = null;
        var session = "default";

        if (scenarioContext.TryGetValue<TestStoryDefinition>("OrchestrationStory", out var story) &&
            story.Auth is not null)
        {
            username = story.Auth.Username;
            session = story.Auth.Session;
        }

        // Check for step-level auth override
        if (scenarioContext.TryGetValue<TestStepDefinition>("OrchestrationStep", out var step) &&
            step.Auth is not null)
        {
            username = step.Auth.Username;
            session = step.Auth.Session;
        }

        _context = await _contextManager.CreateContextAsync(username, session);
        _page = await _context.NewPageAsync();

        // Make page available to step definitions via ScenarioContext
        scenarioContext.Set(_page, "Page");
        scenarioContext.Set(_context, "BrowserContext");
    }

    [AfterScenario]
    public async Task CleanupContext(ScenarioContext scenarioContext)
    {
        // Capture screenshot on failure
        if (scenarioContext.TestError is not null && _page is not null)
        {
            var screenshotDir = Path.Combine("TestResults", "screenshots");
            Directory.CreateDirectory(screenshotDir);

            var safeName = string.Concat(scenarioContext.ScenarioInfo.Title
                .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

            var path = Path.Combine(screenshotDir, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            await _page.ScreenshotAsync(new() { Path = path, FullPage = true });
        }

        if (_page is not null)
        {
            await _page.CloseAsync();
            _page = null;
        }

        if (_context is not null)
        {
            await _context.CloseAsync();
            _context = null;
        }
    }

    [AfterTestRun]
    public static async Task TeardownBrowser()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;
    }

    private static string? FindProjectRoot()
    {
        var dir = Directory.GetCurrentDirectory();
        for (var i = 0; i < 6; i++)
        {
            if (File.Exists(Path.Combine(dir, "PlaywrightTestFramework.sln")))
                return dir;
            var parent = Directory.GetParent(dir);
            if (parent is null)
                break;
            dir = parent.FullName;
        }
        return null;
    }
}
