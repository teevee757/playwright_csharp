// TestActionLogger.cs - Logs major test actions with timestamps and context

namespace PlaywrightTestFramework.Core.Logging;

/// <summary>
/// Logs major test actions (navigation, clicks, assertions) with structured context.
/// Wraps ILogger to provide test-specific logging patterns.
/// </summary>
public class TestActionLogger(ILogger<TestActionLogger> logger)
{
    /// <summary>
    /// Logs a navigation action.
    /// </summary>
    public void LogNavigation(string url, string? pageName = null)
    {
        logger.LogInformation(
            "Navigation: {PageName} → {Url}",
            pageName ?? "Page", url);
    }

    /// <summary>
    /// Logs a user interaction (click, fill, select, etc.).
    /// </summary>
    public void LogInteraction(string action, string element, string? value = null)
    {
        if (value is not null)
        {
            logger.LogInformation(
                "Action: {Action} on {Element} with value '{Value}'",
                action, element, value);
        }
        else
        {
            logger.LogInformation(
                "Action: {Action} on {Element}",
                action, element);
        }
    }

    /// <summary>
    /// Logs an assertion being performed.
    /// </summary>
    public void LogAssertion(string assertionType, string target, string? expected = null)
    {
        if (expected is not null)
        {
            logger.LogInformation(
                "Assert: {AssertionType} on {Target}, expected: {Expected}",
                assertionType, target, expected);
        }
        else
        {
            logger.LogInformation(
                "Assert: {AssertionType} on {Target}",
                assertionType, target);
        }
    }

    /// <summary>
    /// Logs a test step starting.
    /// </summary>
    public void LogStepStart(string stepName)
    {
        logger.LogInformation("Step Start: {StepName}", stepName);
    }

    /// <summary>
    /// Logs a test step completing.
    /// </summary>
    public void LogStepEnd(string stepName, bool success, TimeSpan? duration = null)
    {
        if (success)
        {
            logger.LogInformation(
                "Step End: {StepName} ✓ ({Duration}ms)",
                stepName, duration?.TotalMilliseconds ?? 0);
        }
        else
        {
            logger.LogError(
                "Step End: {StepName} ✗ ({Duration}ms)",
                stepName, duration?.TotalMilliseconds ?? 0);
        }
    }

    /// <summary>
    /// Logs an API request.
    /// </summary>
    public void LogApiRequest(string method, string url, int? statusCode = null)
    {
        if (statusCode.HasValue)
        {
            logger.LogInformation(
                "API: {Method} {Url} → {StatusCode}",
                method, url, statusCode.Value);
        }
        else
        {
            logger.LogInformation("API: {Method} {Url}", method, url);
        }
    }

    /// <summary>
    /// Logs a warning condition.
    /// </summary>
    public void LogWarning(string message, params object[] args)
    {
        logger.LogWarning(message, args);
    }

    /// <summary>
    /// Logs an error with optional exception.
    /// </summary>
    public void LogError(string message, Exception? exception = null)
    {
        if (exception is not null)
        {
            logger.LogError(exception, message);
        }
        else
        {
            logger.LogError(message);
        }
    }
}
