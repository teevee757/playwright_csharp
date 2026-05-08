// AuthenticationSteps.cs - Step definitions for authentication scenarios

using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.Tests.BDD.StepDefinitions;

[Binding]
public class AuthenticationSteps(ScenarioContext scenarioContext)
{
    private IPage Page => scenarioContext.Get<IPage>("Page");

    [Given(@"I am on the home page")]
    public async Task GivenIAmOnTheHomePage()
    {
        await Page.GotoAsync("/");
    }

    [Given(@"I am on the login page")]
    public async Task GivenIAmOnTheLoginPage()
    {
        await Page.GotoAsync("/login");
    }

    [Given(@"I am logged in as ""(.*)""")]
    public async Task GivenIAmLoggedInAs(string email)
    {
        await Page.GotoAsync("/login");
        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password").FillAsync("Test123!");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/dashboard|.*/products"));
    }

    [When(@"I click the login link")]
    public async Task WhenIClickTheLoginLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
    }

    [When(@"I enter email ""(.*)""")]
    public async Task WhenIEnterEmail(string email)
    {
        await Page.GetByLabel("Email").FillAsync(email);
    }

    [When(@"I enter password ""(.*)""")]
    public async Task WhenIEnterPassword(string password)
    {
        await Page.GetByLabel("Password").FillAsync(password);
    }

    [When(@"I click the sign in button")]
    public async Task WhenIClickTheSignInButton()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();
    }

    [Then(@"I should see the login form")]
    public async Task ThenIShouldSeeTheLoginForm()
    {
        await Expect(Page.GetByLabel("Email")).ToBeVisibleAsync();
        await Expect(Page.GetByLabel("Password")).ToBeVisibleAsync();
    }

    [Then(@"I should be redirected to the dashboard")]
    public async Task ThenIShouldBeRedirectedToTheDashboard()
    {
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/dashboard"));
    }

    [Then(@"I should see a welcome message")]
    public async Task ThenIShouldSeeAWelcomeMessage()
    {
        await Expect(Page.GetByText("Welcome")).ToBeVisibleAsync();
    }
}
