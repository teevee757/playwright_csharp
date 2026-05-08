// FormComponent.cs - Reusable form component

using PlaywrightTestFramework.PageObjects.Base;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.PageObjects.Components;

/// <summary>
/// Reusable form component with common form interactions.
/// </summary>
public class FormComponent : BaseComponent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FormComponent"/> class.
    /// </summary>
    public FormComponent(IPage page, string formSelector, ILogger logger)
        : base(page, formSelector, logger)
    {
    }

    /// <summary>
    /// Fills a form field by its label.
    /// </summary>
    /// <param name="label">The label text for the field.</param>
    /// <param name="value">The value to fill.</param>
    public async Task FillFieldAsync(string label, string value)
    {
        Logger.LogDebug("Filling field '{Label}'", label);
        await FillAsync(ByLabel(label), value).ConfigureAwait(false);
    }

    /// <summary>
    /// Selects a dropdown option by label and value.
    /// </summary>
    /// <param name="label">The label text for the dropdown.</param>
    /// <param name="value">The value to select.</param>
    public async Task SelectFieldAsync(string label, string value)
    {
        Logger.LogDebug("Selecting '{Value}' in field '{Label}'", value, label);
        await SelectAsync(ByLabel(label), value).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks a checkbox by its label.
    /// </summary>
    /// <param name="label">The label text for the checkbox.</param>
    public async Task CheckFieldAsync(string label)
    {
        await CheckAsync(ByLabel(label)).ConfigureAwait(false);
    }

    /// <summary>
    /// Submits the form by clicking the submit button.
    /// </summary>
    /// <param name="buttonText">Text of the submit button (default: "Submit").</param>
    public async Task SubmitAsync(string buttonText = "Submit")
    {
        Logger.LogInformation("Submitting form");
        await ClickAsync(ByRole(AriaRole.Button, buttonText)).ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that a field-level error message is displayed.
    /// </summary>
    /// <param name="errorText">Expected error text.</param>
    public async Task AssertFieldErrorAsync(string errorText)
    {
        await AssertChildVisibleAsync(ByText(errorText)).ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts that the form has no visible error messages.
    /// </summary>
    public async Task AssertNoErrorsAsync()
    {
        var errors = ByCss(PageObjectConstants.Selectors.FormError);
        await Expect(errors).ToHaveCountAsync(0).ConfigureAwait(false);
    }

    /// <summary>
    /// Fills multiple fields at once from a dictionary.
    /// </summary>
    /// <param name="fields">Dictionary of label-value pairs.</param>
    public async Task FillFieldsAsync(Dictionary<string, string> fields)
    {
        foreach (var (label, value) in fields)
        {
            await FillFieldAsync(label, value).ConfigureAwait(false);
        }
    }
}
