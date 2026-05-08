// LoginPage.cs - Page object for the demo app login page

using PlaywrightTestFramework.PageObjects.Base;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.PageObjects.Pages;

/// <summary>
/// Page object for the login page. Demonstrates POM best practices.
/// </summary>
public class LoginPage(IPage page, ILogger<LoginPage> logger) : BasePage(page, logger)
{
    protected override string PagePath => "/login";

    // Locators — private, user-facing selectors
    private ILocator EmailInput => ByLabel("Email");
    private ILocator PasswordInput => ByLabel("Password");
    private ILocator SignInButton => ByRole(AriaRole.Button, "Sign in");
    private ILocator ErrorAlert => Page.GetByRole(AriaRole.Alert);
    private ILocator RegisterLink => ByRole(AriaRole.Link, "Register");

    /// <summary>
    /// Performs a complete login flow.
    /// </summary>
    public async Task<LoginPage> LoginAsync(string email, string password)
    {
        await FillAsync(EmailInput, email);
        await FillAsync(PasswordInput, password);
        await ClickAsync(SignInButton);
        return this;
    }

    /// <summary>
    /// Asserts that an error message is displayed.
    /// </summary>
    public async Task AssertErrorVisibleAsync(string? expectedText = null)
    {
        await AssertVisibleAsync(ErrorAlert);
        if (expectedText is not null)
        {
            await AssertContainsTextAsync(ErrorAlert, expectedText);
        }
    }

    /// <summary>
    /// Navigates to the registration page.
    /// </summary>
    public async Task GoToRegisterAsync()
    {
        await ClickAsync(RegisterLink);
    }

    public override async Task WaitForPageLoadAsync()
    {
        await AssertVisibleAsync(EmailInput);
    }
}
