// BaseComponent.cs - Base class for reusable UI components

using PlaywrightTestFramework.Core.Constants;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.PageObjects.Base;

/// <summary>
/// Base class for reusable UI components (headers, modals, forms, navigation bars, etc.).
/// Components are scoped to a root locator, ensuring all interactions are within the component boundary.
/// </summary>
public abstract class BaseComponent
{
    /// <summary>
    /// Gets the Playwright page instance.
    /// </summary>
    protected IPage Page { get; }

    /// <summary>
    /// Gets the root locator that scopes this component.
    /// All child locators are relative to this root.
    /// </summary>
    protected ILocator Root { get; }

    /// <summary>
    /// Gets the logger instance.
    /// </summary>
    protected ILogger Logger { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseComponent"/> class.
    /// </summary>
    /// <param name="page">The Playwright page instance.</param>
    /// <param name="rootSelector">CSS selector for the component root element.</param>
    /// <param name="logger">Logger instance.</param>
    protected BaseComponent(IPage page, string rootSelector, ILogger logger)
    {
        Page = page;
        Root = page.Locator(rootSelector);
        Logger = logger;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseComponent"/> class with a parent locator.
    /// </summary>
    /// <param name="page">The Playwright page instance.</param>
    /// <param name="parentLocator">Parent locator to scope within.</param>
    /// <param name="logger">Logger instance.</param>
    protected BaseComponent(IPage page, ILocator parentLocator, ILogger logger)
    {
        Page = page;
        Root = parentLocator;
        Logger = logger;
    }

    #region Scoped Locators

    /// <summary>
    /// Gets a locator scoped within this component by ARIA role.
    /// </summary>
    protected ILocator ByRole(AriaRole role, string? name = null)
    {
        return name is not null
            ? Root.GetByRole(role, new() { Name = name })
            : Root.GetByRole(role);
    }

    /// <summary>
    /// Gets a locator scoped within this component by label text.
    /// </summary>
    protected ILocator ByLabel(string text, bool exact = false)
    {
        return Root.GetByLabel(text, new() { Exact = exact });
    }

    /// <summary>
    /// Gets a locator scoped within this component by visible text.
    /// </summary>
    protected ILocator ByText(string text, bool exact = false)
    {
        return Root.GetByText(text, new() { Exact = exact });
    }

    /// <summary>
    /// Gets a locator scoped within this component by placeholder.
    /// </summary>
    protected ILocator ByPlaceholder(string text, bool exact = false)
    {
        return Root.GetByPlaceholder(text, new() { Exact = exact });
    }

    /// <summary>
    /// Gets a locator scoped within this component by test ID.
    /// </summary>
    protected ILocator ByTestId(string testId)
    {
        return Root.GetByTestId(testId);
    }

    /// <summary>
    /// Gets a locator scoped within this component by CSS selector.
    /// </summary>
    protected ILocator ByCss(string selector)
    {
        return Root.Locator(selector);
    }

    /// <summary>
    /// Filters elements within this component by text.
    /// </summary>
    protected ILocator FilterByText(ILocator locator, string text)
    {
        return locator.Filter(new() { HasText = text });
    }

    #endregion

    #region Web-First Assertions

    /// <summary>
    /// Asserts that this component is visible.
    /// </summary>
    public async Task AssertVisibleAsync(int? timeout = null)
    {
        await Expect(Root)
            .ToBeVisibleAsync(new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that this component is hidden.
    /// </summary>
    public async Task AssertHiddenAsync(int? timeout = null)
    {
        await Expect(Root)
            .ToBeHiddenAsync(new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element within this component is visible.
    /// </summary>
    protected async Task AssertChildVisibleAsync(ILocator locator, int? timeout = null)
    {
        await Expect(locator)
            .ToBeVisibleAsync(new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element within this component has expected text.
    /// </summary>
    protected async Task AssertChildTextAsync(ILocator locator, string expectedText, int? timeout = null)
    {
        await Expect(locator)
            .ToHaveTextAsync(expectedText, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that an element within this component contains expected text.
    /// </summary>
    protected async Task AssertChildContainsTextAsync(ILocator locator, string expectedText, int? timeout = null)
    {
        await Expect(locator)
            .ToContainTextAsync(expectedText, new() { Timeout = timeout ?? GlobalConstants.Timeouts.DefaultMs })
            .ConfigureAwait(false);
    }

    #endregion

    #region Common Actions

    /// <summary>
    /// Clicks an element within this component.
    /// </summary>
    protected async Task ClickAsync(ILocator locator)
    {
        await locator.ClickAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Fills an input within this component.
    /// </summary>
    protected async Task FillAsync(ILocator locator, string value)
    {
        await locator.FillAsync(value).ConfigureAwait(false);
    }

    /// <summary>
    /// Selects an option from a dropdown within this component.
    /// </summary>
    protected async Task SelectAsync(ILocator locator, string value)
    {
        await locator.SelectOptionAsync(value).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks a checkbox within this component.
    /// </summary>
    protected async Task CheckAsync(ILocator locator)
    {
        await locator.CheckAsync().ConfigureAwait(false);
    }

    #endregion
}
