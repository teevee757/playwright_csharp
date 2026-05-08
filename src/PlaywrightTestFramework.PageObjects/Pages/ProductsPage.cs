// ProductsPage.cs - Page object for the demo app products catalog

using PlaywrightTestFramework.PageObjects.Base;

namespace PlaywrightTestFramework.PageObjects.Pages;

/// <summary>
/// Page object for the products catalog page.
/// </summary>
public class ProductsPage(IPage page, ILogger<ProductsPage> logger) : BasePage(page, logger)
{
    protected override string PagePath => "/products";

    private ILocator SearchInput => ByPlaceholder("Search products");
    private ILocator SearchButton => ByRole(AriaRole.Button, "Search");
    private ILocator ProductCards => Page.GetByTestId("product-card");
    private ILocator CategoryFilter => ByLabel("Category");

    /// <summary>
    /// Searches for a product by name.
    /// </summary>
    public async Task<ProductsPage> SearchAsync(string query)
    {
        await FillAsync(SearchInput, query);
        await ClickAsync(SearchButton);
        return this;
    }

    /// <summary>
    /// Filters products by category.
    /// </summary>
    public async Task<ProductsPage> FilterByCategoryAsync(string category)
    {
        await SelectAsync(CategoryFilter, category);
        return this;
    }

    /// <summary>
    /// Clicks on a product card by index.
    /// </summary>
    public async Task<ProductDetailPage> ViewProductAsync(int index = 0)
    {
        await ClickAsync(Nth(ProductCards, index));
        return new ProductDetailPage(Page, logger);
    }

    /// <summary>
    /// Asserts that products are displayed.
    /// </summary>
    public async Task AssertProductsVisibleAsync()
    {
        await AssertVisibleAsync(ProductCards.First);
    }

    public override async Task WaitForPageLoadAsync()
    {
        await AssertVisibleAsync(SearchInput);
    }
}

/// <summary>
/// Page object for a single product detail page.
/// </summary>
public class ProductDetailPage(IPage page, ILogger logger) : BasePage(page, logger)
{
    protected override string PagePath => "/products/detail";

    private ILocator ProductName => Page.GetByTestId("product-name");
    private ILocator ProductPrice => Page.GetByTestId("product-price");
    private ILocator AddToCartButton => ByRole(AriaRole.Button, "Add to Cart");
    private ILocator Description => Page.GetByTestId("product-description");

    /// <summary>
    /// Adds the product to the cart.
    /// </summary>
    public async Task<ProductDetailPage> AddToCartAsync()
    {
        await ClickAsync(AddToCartButton);
        return this;
    }

    /// <summary>
    /// Asserts the product detail page is loaded.
    /// </summary>
    public async Task AssertProductLoadedAsync()
    {
        await AssertVisibleAsync(ProductName);
        await AssertVisibleAsync(ProductPrice);
        await AssertVisibleAsync(Description);
    }

    public override async Task WaitForPageLoadAsync()
    {
        await AssertVisibleAsync(Page.GetByTestId("product-detail"));
    }
}
