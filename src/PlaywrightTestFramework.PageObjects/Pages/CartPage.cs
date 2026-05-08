// CartPage.cs - Page object for the demo app shopping cart

using PlaywrightTestFramework.PageObjects.Base;

namespace PlaywrightTestFramework.PageObjects.Pages;

/// <summary>
/// Page object for the shopping cart page.
/// </summary>
public class CartPage(IPage page, ILogger<CartPage> logger) : BasePage(page, logger)
{
    protected override string PagePath => "/cart";

    private ILocator CartItems => Page.GetByTestId("cart-item");
    private ILocator CartTotal => Page.GetByTestId("cart-total");
    private ILocator CheckoutButton => ByRole(AriaRole.Button, "Proceed to Checkout");
    private ILocator EmptyCartMessage => ByText("Your cart is empty");

    /// <summary>
    /// Proceeds to checkout.
    /// </summary>
    public async Task<CheckoutPage> ProceedToCheckoutAsync()
    {
        await ClickAsync(CheckoutButton);
        return new CheckoutPage(Page, logger);
    }

    /// <summary>
    /// Removes an item from the cart by index.
    /// </summary>
    public async Task RemoveItemAsync(int index = 0)
    {
        var removeButton = Nth(CartItems, index)
            .GetByRole(AriaRole.Button, new() { Name = "Remove" });
        await ClickAsync(removeButton);
    }

    /// <summary>
    /// Asserts the cart has items.
    /// </summary>
    public async Task AssertHasItemsAsync()
    {
        await AssertVisibleAsync(CartItems.First);
        await AssertVisibleAsync(CartTotal);
    }

    /// <summary>
    /// Asserts the cart is empty.
    /// </summary>
    public async Task AssertEmptyAsync()
    {
        await AssertVisibleAsync(EmptyCartMessage);
    }

    public override async Task WaitForPageLoadAsync()
    {
        await AssertUrlAsync("**/cart");
    }
}
