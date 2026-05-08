// NavigationComponent.cs - Reusable navigation bar component

using PlaywrightTestFramework.PageObjects.Base;

namespace PlaywrightTestFramework.PageObjects.Components;

/// <summary>
/// Reusable navigation bar component. Demonstrates BaseComponent usage.
/// </summary>
public class NavigationComponent : BaseComponent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NavigationComponent"/> class.
    /// </summary>
    public NavigationComponent(IPage page, ILogger logger)
        : base(page, "nav, [role='navigation']", logger)
    {
    }

    /// <summary>
    /// Clicks a navigation link by its visible text.
    /// </summary>
    /// <param name="linkText">The visible text of the link.</param>
    public async Task ClickLinkAsync(string linkText)
    {
        Logger.LogInformation("Clicking nav link: {LinkText}", linkText);
        await ClickAsync(ByRole(AriaRole.Link, linkText)).ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that a navigation link is visible.
    /// </summary>
    /// <param name="linkText">The visible text of the link.</param>
    public async Task AssertLinkVisibleAsync(string linkText)
    {
        await AssertChildVisibleAsync(ByRole(AriaRole.Link, linkText)).ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that the navigation contains the expected links.
    /// </summary>
    /// <param name="expectedLinks">Expected link texts.</param>
    public async Task AssertLinksAsync(params string[] expectedLinks)
    {
        foreach (var link in expectedLinks)
        {
            await AssertChildVisibleAsync(ByRole(AriaRole.Link, link)).ConfigureAwait(false);
        }
    }
}
