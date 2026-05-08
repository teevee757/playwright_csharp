// CheckoutPage.cs - Page object for the demo app checkout flow

using PlaywrightTestFramework.PageObjects.Base;

namespace PlaywrightTestFramework.PageObjects.Pages;

/// <summary>
/// Page object for the checkout page (multi-step: shipping → payment → confirmation).
/// </summary>
public class CheckoutPage(IPage page, ILogger logger) : BasePage(page, logger)
{
    protected override string PagePath => "/checkout";

    // Shipping step
    private ILocator StreetInput => ByLabel("Street Address");
    private ILocator CityInput => ByLabel("City");
    private ILocator StateInput => ByLabel("State");
    private ILocator ZipInput => ByLabel("Zip Code");
    private ILocator ShippingOptions => Page.GetByTestId("shipping-options");
    private ILocator ContinueButton => ByRole(AriaRole.Button, "Continue");

    // Payment step
    private ILocator CardNumberInput => ByLabel("Card Number");
    private ILocator ExpiryInput => ByLabel("Expiry");
    private ILocator CvvInput => ByLabel("CVV");
    private ILocator PlaceOrderButton => ByRole(AriaRole.Button, "Place Order");
    private ILocator PaymentForm => Page.GetByTestId("payment-form");

    // Confirmation
    private ILocator OrderConfirmation => Page.GetByTestId("order-confirmation");
    private ILocator OrderNumber => Page.GetByTestId("order-number");

    /// <summary>
    /// Fills in shipping address.
    /// </summary>
    public async Task<CheckoutPage> EnterShippingAsync(
        string street, string city, string state, string zip)
    {
        await FillAsync(StreetInput, street);
        await FillAsync(CityInput, city);
        await FillAsync(StateInput, state);
        await FillAsync(ZipInput, zip);
        return this;
    }

    /// <summary>
    /// Selects a shipping method and continues to payment.
    /// </summary>
    public async Task<CheckoutPage> ContinueToPaymentAsync()
    {
        await ClickAsync(ContinueButton);
        await AssertVisibleAsync(PaymentForm);
        return this;
    }

    /// <summary>
    /// Fills in payment details and places the order.
    /// </summary>
    public async Task<CheckoutPage> PlaceOrderAsync(
        string cardNumber, string expiry, string cvv)
    {
        await FillAsync(CardNumberInput, cardNumber);
        await FillAsync(ExpiryInput, expiry);
        await FillAsync(CvvInput, cvv);
        await ClickAsync(PlaceOrderButton);
        return this;
    }

    /// <summary>
    /// Asserts the order confirmation is displayed.
    /// </summary>
    public async Task AssertOrderConfirmedAsync()
    {
        await AssertVisibleAsync(OrderConfirmation);
        await AssertVisibleAsync(OrderNumber);
    }

    public override async Task WaitForPageLoadAsync()
    {
        await AssertUrlAsync("**/checkout");
    }
}
