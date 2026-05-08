// CheckoutSteps.cs - Step definitions for checkout scenarios

using static Microsoft.Playwright.Assertions;

namespace PlaywrightTestFramework.Tests.BDD.StepDefinitions;

[Binding]
public class CheckoutSteps(ScenarioContext scenarioContext)
{
    private IPage Page => scenarioContext.Get<IPage>("Page");

    [When(@"I click proceed to checkout")]
    public async Task WhenIClickProceedToCheckout()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Proceed to Checkout" }).ClickAsync();
    }

    [Then(@"I should see the checkout page")]
    [Given(@"I am on the checkout page")]
    public async Task ThenIShouldSeeTheCheckoutPage()
    {
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/checkout"));
    }

    [Then(@"I should see shipping options")]
    public async Task ThenIShouldSeeShippingOptions()
    {
        await Expect(Page.GetByTestId("shipping-options")).ToBeVisibleAsync();
    }

    [When(@"I enter my shipping address")]
    public async Task WhenIEnterMyShippingAddress()
    {
        await Page.GetByLabel("Street Address").FillAsync("123 Test Street");
        await Page.GetByLabel("City").FillAsync("Test City");
        await Page.GetByLabel("State").FillAsync("CA");
        await Page.GetByLabel("Zip Code").FillAsync("90210");
    }

    [When(@"I select a shipping method")]
    public async Task WhenISelectAShippingMethod()
    {
        await Page.GetByLabel("Standard Shipping").CheckAsync();
    }

    [When(@"I click continue")]
    public async Task WhenIClickContinue()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Continue" }).ClickAsync();
    }

    [Then(@"I should see the payment step")]
    [Given(@"I am on the payment step")]
    public async Task ThenIShouldSeeThePaymentStep()
    {
        await Expect(Page.GetByTestId("payment-form")).ToBeVisibleAsync();
    }

    [When(@"I enter card number ""(.*)""")]
    public async Task WhenIEnterCardNumber(string cardNumber)
    {
        await Page.GetByLabel("Card Number").FillAsync(cardNumber);
    }

    [When(@"I enter expiry ""(.*)""")]
    public async Task WhenIEnterExpiry(string expiry)
    {
        await Page.GetByLabel("Expiry").FillAsync(expiry);
    }

    [When(@"I enter CVV ""(.*)""")]
    public async Task WhenIEnterCvv(string cvv)
    {
        await Page.GetByLabel("CVV").FillAsync(cvv);
    }

    [When(@"I click place order")]
    public async Task WhenIClickPlaceOrder()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Place Order" }).ClickAsync();
    }

    [Then(@"the payment should be processed")]
    public async Task ThenThePaymentShouldBeProcessed()
    {
        await Expect(Page.GetByText("Payment Successful")).ToBeVisibleAsync();
    }

    [Given(@"my order has been placed")]
    public async Task GivenMyOrderHasBeenPlaced()
    {
        // This step assumes the previous scenario completed successfully
        // The orchestration hooks handle dependency tracking
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/confirmation"));
    }

    [Then(@"I should see the order confirmation page")]
    public async Task ThenIShouldSeeTheOrderConfirmationPage()
    {
        await Expect(Page.GetByTestId("order-confirmation")).ToBeVisibleAsync();
    }

    [Then(@"I should see an order number")]
    public async Task ThenIShouldSeeAnOrderNumber()
    {
        await Expect(Page.GetByTestId("order-number")).ToBeVisibleAsync();
    }

    [Then(@"I should see the order summary")]
    public async Task ThenIShouldSeeTheOrderSummary()
    {
        await Expect(Page.GetByTestId("order-summary")).ToBeVisibleAsync();
    }
}
