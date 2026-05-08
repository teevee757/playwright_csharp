// CartSteps.cs - Step definitions for shopping cart scenarios

using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.Tests.BDD.StepDefinitions;

[Binding]
public class CartSteps(ScenarioContext scenarioContext)
{
    private IPage Page => scenarioContext.Get<IPage>("Page");

    [When(@"I click the add to cart button")]
    public async Task WhenIClickTheAddToCartButton()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }).ClickAsync();
    }

    [Then(@"the cart count should increase by 1")]
    public async Task ThenTheCartCountShouldIncreaseBy1()
    {
        await Expect(Page.GetByTestId("cart-count")).Not.ToHaveTextAsync("0");
    }

    [Then(@"I should see a confirmation message")]
    public async Task ThenIShouldSeeAConfirmationMessage()
    {
        await Expect(Page.GetByRole(AriaRole.Alert)).ToBeVisibleAsync();
    }

    [Given(@"I have items in my cart")]
    public async Task GivenIHaveItemsInMyCart()
    {
        // Navigate to products and add one
        await Page.GotoAsync("/products");
        await Page.GetByTestId("product-card").First.ClickAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }).ClickAsync();
    }

    [When(@"I navigate to the cart page")]
    public async Task WhenINavigateToTheCartPage()
    {
        await Page.GotoAsync("/cart");
    }

    [Then(@"I should see all cart items")]
    public async Task ThenIShouldSeeAllCartItems()
    {
        await Expect(Page.GetByTestId("cart-item").First).ToBeVisibleAsync();
    }

    [Then(@"I should see the cart total")]
    public async Task ThenIShouldSeeTheCartTotal()
    {
        await Expect(Page.GetByTestId("cart-total")).ToBeVisibleAsync();
    }
}
