// BasePage.cs - Base class for all page objects

using PlaywrightTestFramework.Core.Constants;
using PlaywrightTestFramework.PageObjects.Constants;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.PageObjects.Base;

/// <summary>
/// Base class for all page objects. Provides fluent navigation, web-first assertions,
/// and resilient locator helper methods following Playwright best practices.
/// </summary>
public abstract class BasePage
{
    /// <summary>
    /// Gets the Playwright page instance.
    /// </summary>
    protected IPage Page { get; }

    /// <summary>
    /// Gets the logger instance.
    /// </summary>
    protected ILogger Logger { get; }

    /// <summary>
    /// Gets the expected URL path for this page (used for navigation and verification).
    /// </summary>
    protected abstract string PagePath { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BasePage"/> class.
    /// </summary>
    protected BasePage(IPage page, ILogger logger)
    {
        Page = page;
        Logger = logger;
    }

    #region Navigation

    /// <summary>
    /// Navigates to this page using the configured PagePath.
    /// The path is resolved against the BaseURL set on the browser context.
    /// </summary>
    /// <returns>This page instance for fluent chaining.</returns>
    public virtual async Task<BasePage> NavigateAsync()
    {
        Logger.LogInformation("Navigating to {Path}", PagePath);

        await Page.GotoAsync(PagePath, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        }).ConfigureAwait(false);

        return this;
    }

    /// <summary>
    /// Navigates to a specific relative path.
    /// The path is resolved against the BaseURL set on the browser context.
    /// </summary>
    /// <param name="path">Relative path to navigate to.</param>
    /// <returns>This page instance for fluent chaining.</returns>
    public async Task<BasePage> NavigateToAsync(string path)
    {
        Logger.LogInformation("Navigating to {Path}", path);

        await Page.GotoAsync(path, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        }).ConfigureAwait(false);

        return this;
    }

    /// <summary>
    /// Waits for the page to be fully loaded by checking a page-specific element.
    /// Override in derived classes to define page-specific ready conditions.
    /// </summary>
    public virtual async Task WaitForPageLoadAsync()
    {
        await Expect(Page.Locator(PageObjectConstants.Selectors.PageHeading))
            .ToBeVisibleAsync()
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Navigates to this page and waits for it to be fully loaded.
    /// </summary>
    /// <returns>This page instance for fluent chaining.</returns>
    public async Task<BasePage> NavigateAndWaitAsync()
    {
        await NavigateAsync().ConfigureAwait(false);
        await WaitForPageLoadAsync().ConfigureAwait(false);
        return this;
    }

    /// <summary>
    /// Reloads the current page.
    /// </summary>
    public async Task ReloadAsync()
    {
        Logger.LogInformation("Reloading page");
        await Page.ReloadAsync(new PageReloadOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Navigates back in browser history.
    /// </summary>
    public async Task GoBackAsync()
    {
        Logger.LogInformation("Navigating back");
        await Page.GoBackAsync().ConfigureAwait(false);
    }

    #endregion

    #region Web-First Assertions

    /// <summary>
    /// Asserts that an element is visible on the page.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertVisibleAsync(ILocator locator, int? timeout = null)
    {
        await Expect(locator)
            .ToBeVisibleAsync(new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element is hidden on the page.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertHiddenAsync(ILocator locator, int? timeout = null)
    {
        await Expect(locator)
            .ToBeHiddenAsync(new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element contains the expected text.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="expectedText">The expected text content.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertTextAsync(ILocator locator, string expectedText, int? timeout = null)
    {
        await Expect(locator)
            .ToHaveTextAsync(expectedText, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element contains the expected text (partial match).
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="expectedText">The expected partial text.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertContainsTextAsync(ILocator locator, string expectedText, int? timeout = null)
    {
        await Expect(locator)
            .ToContainTextAsync(expectedText, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an input has the expected value.
    /// </summary>
    /// <param name="locator">The locator for the input element.</param>
    /// <param name="expectedValue">The expected input value.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertValueAsync(ILocator locator, string expectedValue, int? timeout = null)
    {
        await Expect(locator)
            .ToHaveValueAsync(expectedValue, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element is enabled.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertEnabledAsync(ILocator locator, int? timeout = null)
    {
        await Expect(locator)
            .ToBeEnabledAsync(new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element is disabled.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertDisabledAsync(ILocator locator, int? timeout = null)
    {
        await Expect(locator)
            .ToBeDisabledAsync(new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that the page URL matches the expected pattern.
    /// </summary>
    /// <param name="urlPattern">Expected URL or regex pattern.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertUrlAsync(string urlPattern, int? timeout = null)
    {
        await Expect(Page)
            .ToHaveURLAsync(urlPattern, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that the page title matches the expected value.
    /// </summary>
    /// <param name="expectedTitle">Expected page title.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertTitleAsync(string expectedTitle, int? timeout = null)
    {
        await Expect(Page)
            .ToHaveTitleAsync(expectedTitle, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that a collection of elements has the expected count.
    /// </summary>
    /// <param name="locator">The locator for the elements.</param>
    /// <param name="expectedCount">Expected number of elements.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertCountAsync(ILocator locator, int expectedCount, int? timeout = null)
    {
        await Expect(locator)
            .ToHaveCountAsync(expectedCount, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element has a specific attribute value.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <param name="attribute">The attribute name.</param>
    /// <param name="value">The expected attribute value.</param>
    /// <param name="timeout">Optional timeout in milliseconds.</param>
    protected async Task AssertAttributeAsync(ILocator locator, string attribute, string value, int? timeout = null)
    {
        await Expect(locator)
            .ToHaveAttributeAsync(attribute, value, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    #endregion

    #region Resilient Locator Helpers

    /// <summary>
    /// Gets a locator by ARIA role (preferred strategy).
    /// </summary>
    /// <param name="role">The ARIA role.</param>
    /// <param name="name">Optional accessible name to filter by.</param>
    /// <returns>A locator for the element.</returns>
    protected ILocator ByRole(AriaRole role, string? name = null)
    {
        return name is not null
            ? Page.GetByRole(role, new() { Name = name })
            : Page.GetByRole(role);
    }

    /// <summary>
    /// Gets a locator by associated label text (for form inputs).
    /// </summary>
    /// <param name="text">The label text.</param>
    /// <param name="exact">Whether to match exactly.</param>
    /// <returns>A locator for the element.</returns>
    protected ILocator ByLabel(string text, bool exact = false)
    {
        return Page.GetByLabel(text, new() { Exact = exact });
    }

    /// <summary>
    /// Gets a locator by visible text content.
    /// </summary>
    /// <param name="text">The text to search for.</param>
    /// <param name="exact">Whether to match exactly.</param>
    /// <returns>A locator for the element.</returns>
    protected ILocator ByText(string text, bool exact = false)
    {
        return Page.GetByText(text, new() { Exact = exact });
    }

    /// <summary>
    /// Gets a locator by placeholder text (for inputs).
    /// </summary>
    /// <param name="text">The placeholder text.</param>
    /// <param name="exact">Whether to match exactly.</param>
    /// <returns>A locator for the element.</returns>
    protected ILocator ByPlaceholder(string text, bool exact = false)
    {
        return Page.GetByPlaceholder(text, new() { Exact = exact });
    }

    /// <summary>
    /// Gets a locator by test ID attribute (data-testid).
    /// </summary>
    /// <param name="testId">The test ID value.</param>
    /// <returns>A locator for the element.</returns>
    protected ILocator ByTestId(string testId)
    {
        return Page.GetByTestId(testId);
    }

    /// <summary>
    /// Gets a locator by alt text (for images).
    /// </summary>
    /// <param name="text">The alt text.</param>
    /// <param name="exact">Whether to match exactly.</param>
    /// <returns>A locator for the element.</returns>
    protected ILocator ByAltText(string text, bool exact = false)
    {
        return Page.GetByAltText(text, new() { Exact = exact });
    }

    /// <summary>
    /// Gets a locator by CSS selector (use as last resort).
    /// </summary>
    /// <param name="selector">The CSS selector.</param>
    /// <returns>A locator for the element.</returns>
    protected ILocator ByCss(string selector)
    {
        return Page.Locator(selector);
    }

    /// <summary>
    /// Gets a locator scoped within a parent element.
    /// </summary>
    /// <param name="parent">The parent locator.</param>
    /// <param name="child">The child selector.</param>
    /// <returns>A scoped locator for the child element.</returns>
    protected ILocator Within(ILocator parent, string child)
    {
        return parent.Locator(child);
    }

    /// <summary>
    /// Filters a locator to match elements containing specific text.
    /// </summary>
    /// <param name="locator">The locator to filter.</param>
    /// <param name="text">The text to filter by.</param>
    /// <returns>A filtered locator.</returns>
    protected ILocator FilterByText(ILocator locator, string text)
    {
        return locator.Filter(new() { HasText = text });
    }

    /// <summary>
    /// Gets the Nth element from a locator (0-based index).
    /// </summary>
    /// <param name="locator">The locator.</param>
    /// <param name="index">Zero-based index.</param>
    /// <returns>A locator for the Nth element.</returns>
    protected ILocator Nth(ILocator locator, int index)
    {
        return locator.Nth(index);
    }

    #endregion

    #region Common Actions

    /// <summary>
    /// Fills an input field with the specified value.
    /// </summary>
    /// <param name="locator">The locator for the input.</param>
    /// <param name="value">The value to fill.</param>
    protected async Task FillAsync(ILocator locator, string value)
    {
        Logger.LogDebug("Filling input with value");
        await locator.FillAsync(value).ConfigureAwait(false);
    }

    /// <summary>
    /// Clicks an element.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    protected async Task ClickAsync(ILocator locator)
    {
        Logger.LogDebug("Clicking element");
        await locator.ClickAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Selects an option from a dropdown by value.
    /// </summary>
    /// <param name="locator">The locator for the select element.</param>
    /// <param name="value">The value to select.</param>
    protected async Task SelectAsync(ILocator locator, string value)
    {
        Logger.LogDebug("Selecting option: {Value}", value);
        await locator.SelectOptionAsync(value).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks a checkbox or radio button.
    /// </summary>
    /// <param name="locator">The locator for the checkbox/radio.</param>
    protected async Task CheckAsync(ILocator locator)
    {
        await locator.CheckAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Unchecks a checkbox.
    /// </summary>
    /// <param name="locator">The locator for the checkbox.</param>
    protected async Task UncheckAsync(ILocator locator)
    {
        await locator.UncheckAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the text content of an element (for non-UI assertions only).
    /// For UI state checks, use web-first assertions instead.
    /// </summary>
    /// <param name="locator">The locator for the element.</param>
    /// <returns>The text content.</returns>
    protected async Task<string?> GetTextAsync(ILocator locator)
    {
        return await locator.TextContentAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Takes a screenshot of the current page.
    /// </summary>
    /// <param name="name">Name for the screenshot file.</param>
    /// <param name="fullPage">Whether to capture the full page.</param>
    /// <returns>The screenshot bytes.</returns>
    protected async Task<byte[]> ScreenshotAsync(string name, bool fullPage = false)
    {
        Logger.LogInformation("Taking screenshot: {Name}", name);
        return await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(GlobalConstants.Paths.Screenshots, $"{name}.png"),
            FullPage = fullPage
        }).ConfigureAwait(false);
    }

    #endregion

    #region Page State

    /// <summary>
    /// Gets the current page URL.
    /// </summary>
    public string CurrentUrl => Page.Url;

    /// <summary>
    /// Gets the current page title.
    /// </summary>
    public async Task<string> GetTitleAsync()
    {
        return await Page.TitleAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Checks if the page is currently at the expected URL.
    /// </summary>
    public bool IsAtExpectedUrl()
    {
        return Page.Url.Contains(PagePath, StringComparison.OrdinalIgnoreCase);
    }

    #endregion
}
