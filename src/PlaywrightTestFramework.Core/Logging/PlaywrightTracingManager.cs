// PlaywrightTracingManager.cs - Manages Playwright tracing for diagnostics

using PlaywrightTestFramework.Core.Configuration;

namespace PlaywrightTestFramework.Core.Logging;

/// <summary>
/// Manages Playwright tracing lifecycle. Starts tracing before tests and saves
/// trace files on failure for use with Playwright Trace Viewer.
/// </summary>
public class PlaywrightTracingManager(BrowserOptions browserOptions, ILogger<PlaywrightTracingManager> logger)
{
    private readonly string _traceDir = Path.Combine("TestResults", "traces");

    /// <summary>
    /// Starts tracing on a browser context if tracing is enabled.
    /// </summary>
    /// <param name="context">The browser context to trace.</param>
    /// <param name="testName">Name of the test (used for trace file naming).</param>
    public async Task StartTracingAsync(IBrowserContext context, string testName)
    {
        if (!browserOptions.EnableTracing)
            return;

        logger.LogDebug("Starting trace for: {TestName}", testName);

        await context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true,
            Title = testName
        });
    }

    /// <summary>
    /// Stops tracing and saves the trace file. Only saves on failure by default.
    /// </summary>
    /// <param name="context">The browser context being traced.</param>
    /// <param name="testName">Name of the test.</param>
    /// <param name="failed">Whether the test failed.</param>
    /// <returns>Path to the saved trace file, or null if not saved.</returns>
    public async Task<string?> StopTracingAsync(IBrowserContext context, string testName, bool failed)
    {
        if (!browserOptions.EnableTracing)
            return null;

        // Only save traces for failed tests (to save disk space)
        if (!failed)
        {
            await context.Tracing.StopAsync();
            logger.LogDebug("Trace discarded for passing test: {TestName}", testName);
            return null;
        }

        Directory.CreateDirectory(_traceDir);

        var safeName = SanitizeFileName(testName);
        var tracePath = Path.Combine(_traceDir, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.zip");

        await context.Tracing.StopAsync(new() { Path = tracePath });

        logger.LogInformation("Trace saved: {TracePath}", tracePath);
        logger.LogInformation("View with: npx playwright show-trace {TracePath}", tracePath);

        return tracePath;
    }

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return string.Concat(name.Select(c => invalid.Contains(c) ? '_' : c));
    }
}
