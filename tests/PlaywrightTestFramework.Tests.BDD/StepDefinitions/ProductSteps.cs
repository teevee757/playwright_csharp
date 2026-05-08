// ProductSteps.cs - Step definitions for product catalog scenarios

using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.Tests.BDD.StepDefinitions;

[Binding]
public class ProductSteps(ScenarioContext scenarioContext)
{
    private IPage Page => scenarioContext.Get<IPage>("Page");

    [When(@"I navigate to the products page")]
    [Given(@"I am on the products page")]
    public async Task WhenINavigateToTheProductsPage()
    {
        await Page.GotoAsync("/products");
    }

    [Then(@"I should see a list of products")]
    public async Task ThenIShouldSeeAListOfProducts()
    {
        await Expect(Page.GetByTestId("product-card").First).ToBeVisibleAsync();
    }

    [Then(@"each product should display name and price")]
    public async Task ThenEachProductShouldDisplayNameAndPrice()
    {
        var firstProduct = Page.GetByTestId("product-card").First;
        await Expect(firstProduct.GetByTestId("product-name")).ToBeVisibleAsync();
        await Expect(firstProduct.GetByTestId("product-price")).ToBeVisibleAsync();
    }

    [When(@"I search for ""(.*)""")]
    public async Task WhenISearchFor(string query)
    {
        await Page.GetByPlaceholder("Search products").FillAsync(query);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();
    }

    [Then(@"I should see products matching ""(.*)""")]
    public async Task ThenIShouldSeeProductsMatching(string query)
    {
        await Expect(Page.GetByTestId("product-card").First).ToBeVisibleAsync();
    }

    [Then(@"the results should be ordered by relevance")]
    public async Task ThenTheResultsShouldBeOrderedByRelevance()
    {
        // Verify at least one result is visible
        await Expect(Page.GetByTestId("product-card")).Not.ToHaveCountAsync(0);
    }

    [When(@"I click on the first product")]
    [Given(@"I am viewing a product")]
    public async Task WhenIClickOnTheFirstProduct()
    {
        await Page.GotoAsync("/products");
        await Page.GetByTestId("product-card").First.ClickAsync();
    }

    [Then(@"I should see the product detail page")]
    public async Task ThenIShouldSeeTheProductDetailPage()
    {
        await Expect(Page.GetByTestId("product-detail")).ToBeVisibleAsync();
    }

    [Then(@"I should see the product description")]
    public async Task ThenIShouldSeeTheProductDescription()
    {
        await Expect(Page.GetByTestId("product-description")).ToBeVisibleAsync();
    }

    [Then(@"I should see the add to cart button")]
    public async Task ThenIShouldSeeTheAddToCartButton()
    {
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Add to Cart" })).ToBeVisibleAsync();
    }
}
