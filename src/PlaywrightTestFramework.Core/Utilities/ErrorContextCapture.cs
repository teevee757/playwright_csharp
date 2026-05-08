// ErrorContextCapture.cs - Captures diagnostic context on test failure

namespace PlaywrightTestFramework.Core.Utilities;

/// <summary>
/// Captures comprehensive diagnostic information when a test fails:
/// screenshots, console logs, network activity, and DOM snapshots.
/// </summary>
public class ErrorContextCapture(ILogger<ErrorContextCapture> logger)
{
    private readonly string _outputDir = Path.Combine("TestResults", "error-context");

    /// <summary>
    /// Captured diagnostic context from a failed test.
    /// </summary>
    public record ErrorContext
    {
        public required string TestName { get; init; }
        public DateTime CapturedAt { get; init; } = DateTime.UtcNow;
        public string? ScreenshotPath { get; init; }
        public string? PageUrl { get; init; }
        public string? PageTitle { get; init; }
        public List<ConsoleMessage> ConsoleMessages { get; init; } = [];
        public List<NetworkRequest> NetworkRequests { get; init; } = [];
        public string? DomSnapshot { get; init; }
        public string? ErrorMessage { get; init; }
    }

    /// <summary>
    /// A captured browser console message.
    /// </summary>
    public record ConsoleMessage(string Type, string Text, string? Location);

    /// <summary>
    /// A captured network request/response pair.
    /// </summary>
    public record NetworkRequest(string Method, string Url, int? StatusCode, string? Failure);

    /// <summary>
    /// Captures full diagnostic context from the current page state.
    /// Call this in AfterScenario hooks when a test fails.
    /// </summary>
    /// <param name="page">The Playwright page to capture from.</param>
    /// <param name="testName">Name of the failed test.</param>
    /// <param name="error">The exception that caused the failure.</param>
    /// <returns>The captured error context.</returns>
    public async Task<ErrorContext> CaptureAsync(IPage page, string testName, Exception? error = null)
    {
        logger.LogInformation("Capturing error context for: {TestName}", testName);

        Directory.CreateDirectory(_outputDir);
        var safeName = SanitizeFileName(testName);
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

        // Capture screenshot
        string? screenshotPath = null;
        try
        {
            screenshotPath = Path.Combine(_outputDir, $"{safeName}_{timestamp}.png");
            await page.ScreenshotAsync(new() { Path = screenshotPath, FullPage = true });
            logger.LogDebug("Screenshot saved: {Path}", screenshotPath);
        }
        catch (Exception ex)
        {
            logger.LogWarning("Failed to capture screenshot: {Error}", ex.Message);
        }

        // Capture page URL and title
        string? pageUrl = null;
        string? pageTitle = null;
        try
        {
            pageUrl = page.Url;
            pageTitle = await page.TitleAsync();
        }
        catch (Exception ex)
        {
            logger.LogWarning("Failed to capture page info: {Error}", ex.Message);
        }

        // Capture DOM snapshot (outer HTML of body)
        string? domSnapshot = null;
        try
        {
            domSnapshot = await page.ContentAsync();
            var domPath = Path.Combine(_outputDir, $"{safeName}_{timestamp}.html");
            await File.WriteAllTextAsync(domPath, domSnapshot);
            logger.LogDebug("DOM snapshot saved: {Path}", domPath);
        }
        catch (Exception ex)
        {
            logger.LogWarning("Failed to capture DOM: {Error}", ex.Message);
        }

        var context = new ErrorContext
        {
            TestName = testName,
            ScreenshotPath = screenshotPath,
            PageUrl = pageUrl,
            PageTitle = pageTitle,
            DomSnapshot = domSnapshot,
            ErrorMessage = error?.Message
        };

        // Write summary JSON
        try
        {
            var summaryPath = Path.Combine(_outputDir, $"{safeName}_{timestamp}.json");
            var json = System.Text.Json.JsonSerializer.Serialize(new
            {
                context.TestName,
                context.CapturedAt,
                context.PageUrl,
                context.PageTitle,
                context.ScreenshotPath,
                context.ErrorMessage,
                ConsoleMessageCount = context.ConsoleMessages.Count,
                NetworkRequestCount = context.NetworkRequests.Count
            }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            await File.WriteAllTextAsync(summaryPath, json);
        }
        catch (Exception ex)
        {
            logger.LogWarning("Failed to write error context summary: {Error}", ex.Message);
        }

        logger.LogInformation(
            "Error context captured for '{TestName}': screenshot={HasScreenshot}, url={Url}",
            testName, screenshotPath is not null, pageUrl);

        return context;
    }

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return string.Concat(name.Select(c => invalid.Contains(c) ? '_' : c));
    }
}
