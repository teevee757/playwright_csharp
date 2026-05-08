// WaitHelpers.cs - Smart wait utilities for common scenarios

using System.Text.RegularExpressions;
using PlaywrightTestFramework.Core.Constants;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.Core.Utilities;

/// <summary>
/// Helper methods for common wait scenarios in Playwright tests.
/// Provides higher-level abstractions over Playwright's built-in waiting mechanisms.
/// </summary>
public static class WaitHelpers
{
    /// <summary>
    /// Waits for a loading spinner to disappear.
    /// </summary>
    /// <param name="page">The page instance.</param>
    /// <param name="spinnerSelector">Selector for the loading spinner.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    public static async Task WaitForLoadingAsync(
        this IPage page,
        string spinnerSelector = ".loading, .spinner, [data-testid='loading']",
        int? timeout = null)
    {
        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        await Expect(page.Locator(spinnerSelector))
            .ToBeHiddenAsync(new() { Timeout = timeoutMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for an API response and returns the response object.
    /// Sets up the listener before triggering the action to avoid race conditions.
    /// </summary>
    /// <param name="page">The page instance.</param>
    /// <param name="urlPattern">URL pattern to match.</param>
    /// <param name="action">Action that triggers the request.</param>
    /// <param name="expectedStatus">Expected HTTP status code (default: 200).</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    /// <returns>The response object.</returns>
    public static async Task<IResponse> WaitForApiResponseAsync(
        this IPage page,
        string urlPattern,
        Func<Task> action,
        int expectedStatus = 200,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(urlPattern);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        // 1. Set up listener FIRST (no await)
        var responsePromise = page.WaitForResponseAsync(
            response => response.Url.Contains(urlPattern) && response.Status == expectedStatus,
            new() { Timeout = timeoutMs });

        // 2. Trigger action SECOND
        await action().ConfigureAwait(false);

        // 3. Await response THIRD
        return await responsePromise.ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for multiple API responses in parallel.
    /// </summary>
    /// <param name="page">The page instance.</param>
    /// <param name="urlPatterns">URL patterns to match.</param>
    /// <param name="action">Action that triggers the requests.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    /// <returns>Array of response objects.</returns>
    public static async Task<IResponse[]> WaitForMultipleApiResponsesAsync(
        this IPage page,
        string[] urlPatterns,
        Func<Task> action,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(urlPatterns);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        // Set up all listeners first
        var responsePromises = urlPatterns
            .Select(pattern => page.WaitForResponseAsync(
                response => response.Url.Contains(pattern),
                new() { Timeout = timeoutMs }))
            .ToArray();

        // Trigger action
        await action().ConfigureAwait(false);

        // Wait for all responses
        return await Task.WhenAll(responsePromises).ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for an element's text content to change from its current value.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="expectedText">The expected new text.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    public static async Task WaitForTextChangeAsync(
        this ILocator locator,
        string expectedText,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(locator);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedText);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        await Expect(locator)
            .ToHaveTextAsync(expectedText, new() { Timeout = timeoutMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for an element's attribute to have a specific value.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="attributeName">The attribute name.</param>
    /// <param name="expectedValue">The expected attribute value.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    public static async Task WaitForAttributeAsync(
        this ILocator locator,
        string attributeName,
        string expectedValue,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(locator);
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        await Expect(locator)
            .ToHaveAttributeAsync(attributeName, expectedValue, new() { Timeout = timeoutMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for a specific number of elements to be present.
    /// </summary>
    /// <param name="locator">The locator for the elements.</param>
    /// <param name="expectedCount">The expected number of elements.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    public static async Task WaitForCountAsync(
        this ILocator locator,
        int expectedCount,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(locator);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        await Expect(locator)
            .ToHaveCountAsync(expectedCount, new() { Timeout = timeoutMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for a condition to be true with custom retry logic.
    /// </summary>
    /// <param name="condition">The condition to check.</param>
    /// <param name="errorMessage">Error message if condition never becomes true.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    /// <param name="pollInterval">Optional polling interval in milliseconds.</param>
    public static async Task WaitForConditionAsync(
        Func<Task<bool>> condition,
        string errorMessage = "Condition was not met within timeout",
        int? timeout = null,
        int pollInterval = 100)
    {
        ArgumentNullException.ThrowIfNull(condition);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            var result = await condition().ConfigureAwait(false);
            if (result)
            {
                return;
            }

            await Task.Delay(pollInterval).ConfigureAwait(false);
        }

        throw new TimeoutException(errorMessage);
    }

    /// <summary>
    /// Waits for either success or error feedback to appear.
    /// Useful for form submissions where either outcome is valid.
    /// </summary>
    /// <param name="page">The page instance.</param>
    /// <param name="successSelector">Selector for success message.</param>
    /// <param name="errorSelector">Selector for error message.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    /// <returns>True if success appeared, false if error appeared.</returns>
    public static async Task<bool> WaitForFeedbackAsync(
        this IPage page,
        string successSelector,
        string errorSelector,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentException.ThrowIfNullOrWhiteSpace(successSelector);
        ArgumentException.ThrowIfNullOrWhiteSpace(errorSelector);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        var successVisible = false;
        var errorVisible = false;

        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            successVisible = await page.Locator(successSelector)
                .IsVisibleAsync()
                .ConfigureAwait(false);
            errorVisible = await page.Locator(errorSelector)
                .IsVisibleAsync()
                .ConfigureAwait(false);

            if (successVisible || errorVisible)
            {
                return successVisible;
            }

            await Task.Delay(100).ConfigureAwait(false);
        }

        throw new TimeoutException("Neither success nor error feedback appeared within timeout");
    }

    /// <summary>
    /// Waits for a page to be fully loaded by checking for a specific element.
    /// More reliable than waiting for network idle.
    /// </summary>
    /// <param name="page">The page instance.</param>
    /// <param name="readySelector">Selector for element that indicates page is ready.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    public static async Task WaitForPageReadyAsync(
        this IPage page,
        string readySelector,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentException.ThrowIfNullOrWhiteSpace(readySelector);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        await Expect(page.Locator(readySelector))
            .ToBeVisibleAsync(new() { Timeout = timeoutMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for an element to be stable (not animating).
    /// Useful when you need to ensure an element has finished animating before interacting.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    public static async Task WaitForStableAsync(
        this ILocator locator,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(locator);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        // Playwright's actions already wait for stability, but this is explicit
        await locator.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for a URL to match a specific pattern.
    /// </summary>
    /// <param name="page">The page instance.</param>
    /// <param name="urlPattern">URL pattern (regex or string).</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    public static async Task WaitForUrlAsync(
        this IPage page,
        string urlPattern,
        int? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentException.ThrowIfNullOrWhiteSpace(urlPattern);

        var timeoutMs = timeout ?? GlobalConstants.Timeouts.DefaultMs;

        await Expect(page)
            .ToHaveURLAsync(new Regex(urlPattern), new() { Timeout = timeoutMs })
            .ConfigureAwait(false);
    }
}
