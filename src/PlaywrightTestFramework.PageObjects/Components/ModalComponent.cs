// ModalComponent.cs - Reusable modal/dialog component

using PlaywrightTestFramework.PageObjects.Base;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.PageObjects.Components;

/// <summary>
/// Reusable modal/dialog component. Demonstrates BaseComponent with dynamic visibility.
/// </summary>
public class ModalComponent : BaseComponent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ModalComponent"/> class.
    /// </summary>
    public ModalComponent(IPage page, ILogger logger)
        : base(page, "[role='dialog'], .modal", logger)
    {
    }

    /// <summary>
    /// Initializes with a specific selector for the modal.
    /// </summary>
    public ModalComponent(IPage page, string selector, ILogger logger)
        : base(page, selector, logger)
    {
    }

    /// <summary>
    /// Gets the modal title locator.
    /// </summary>
    private ILocator Title => ByRole(AriaRole.Heading);

    /// <summary>
    /// Gets the close button locator.
    /// </summary>
    private ILocator CloseButton => ByRole(AriaRole.Button, "Close");

    /// <summary>
    /// Waits for the modal to appear.
    /// </summary>
    public async Task WaitForOpenAsync(int? timeout = null)
    {
        await AssertVisibleAsync(timeout).ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for the modal to disappear.
    /// </summary>
    public async Task WaitForClosedAsync(int? timeout = null)
    {
        await AssertHiddenAsync(timeout).ConfigureAwait(false);
    }

    /// <summary>
    /// Closes the modal by clicking the close button.
    /// </summary>
    public async Task CloseAsync()
    {
        Logger.LogInformation("Closing modal");
        await ClickAsync(CloseButton).ConfigureAwait(false);
        await AssertHiddenAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts the modal title matches expected text.
    /// </summary>
    /// <param name="expectedTitle">Expected title text.</param>
    public async Task AssertTitleAsync(string expectedTitle)
    {
        await AssertChildTextAsync(Title, expectedTitle).ConfigureAwait(false);
    }

    /// <summary>
    /// Clicks a button within the modal by its text.
    /// </summary>
    /// <param name="buttonText">The button text.</param>
    public async Task ClickButtonAsync(string buttonText)
    {
        Logger.LogInformation("Clicking modal button: {ButtonText}", buttonText);
        await ClickAsync(ByRole(AriaRole.Button, buttonText)).ConfigureAwait(false);
    }
}
