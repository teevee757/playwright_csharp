---
inclusion: fileMatch
fileMatchPattern: "**/PageObjects/**/*.cs"
---

# Page Object Model Guidelines

## Core Principles

1. Each page object represents ONE page or distinct view
2. Page objects expose user actions, not raw element interactions
3. Locators are private — only methods are public
4. Use `BasePage` as the base class for all page objects
5. Use `BaseComponent` for reusable UI fragments (headers, modals, forms)

## Constructor Pattern

```csharp
// ✅ Correct: simple constructor, no baseUrl needed
public class LoginPage(IPage page, ILogger<LoginPage> logger) : BasePage(page, logger)
{
    protected override string PagePath => "/login";
}
```

BaseURL is set on the BrowserContext — page objects only use relative paths.

## Locator Strategy (Priority Order)

1. `ByRole(AriaRole.Button, "Submit")` — ARIA role + accessible name
2. `ByLabel("Email")` — form inputs by label
3. `ByText("Sign in")` — visible text
4. `ByPlaceholder("Search...")` — placeholder text
5. `ByTestId("submit-btn")` — data-testid attribute
6. `ByCss(".class")` — CSS selector (last resort)

```csharp
// ✅ Good: user-facing locators
private ILocator EmailInput => ByLabel("Email");
private ILocator SubmitButton => ByRole(AriaRole.Button, "Sign in");

// ❌ Bad: implementation-detail locators
private ILocator EmailInput => ByCss("#email-input-field");
private ILocator SubmitButton => ByCss("button.btn-primary.submit-form");
```

## Method Design

Methods should represent user actions and return the resulting page:

```csharp
// ✅ Good: describes user intent, returns next page
public async Task<DashboardPage> LoginAsync(string email, string password)
{
    await FillAsync(EmailInput, email);
    await FillAsync(PasswordInput, password);
    await ClickAsync(SubmitButton);
    return new DashboardPage(Page, Logger);
}

// ❌ Bad: exposes raw interactions
public async Task TypeEmail(string email) => await EmailInput.FillAsync(email);
public async Task TypePassword(string pwd) => await PasswordInput.FillAsync(pwd);
public async Task ClickLogin() => await SubmitButton.ClickAsync();
```

## Assertions in Page Objects

Use `BasePage` assertion helpers — they use web-first assertions with auto-wait:

```csharp
// ✅ Good: web-first assertion
public async Task AssertOnDashboardAsync()
{
    await AssertUrlAsync("**/dashboard");
    await AssertVisibleAsync(ByRole(AriaRole.Heading, "Dashboard"));
}

// ❌ Bad: query + assert pattern
public async Task<bool> IsOnDashboard()
{
    return await Page.Locator("h1").TextContentAsync() == "Dashboard";
}
```

## Component Composition

For reusable UI elements that appear on multiple pages:

```csharp
public class ProductPage : BasePage
{
    // Compose components
    private NavigationComponent Nav => new(Page, Logger);
    private CartSidebarComponent CartSidebar => new(Page, Logger);

    public async Task AddToCartAsync()
    {
        await ClickAsync(ByRole(AriaRole.Button, "Add to Cart"));
        await CartSidebar.AssertVisibleAsync();
    }
}
```

## Anti-Patterns to Avoid

- ❌ Hardcoded waits (`Task.Delay`, `WaitForTimeoutAsync`)
- ❌ `Force = true` on actions
- ❌ `NetworkIdle` wait strategy for SPAs
- ❌ CSS/XPath selectors when role/label/text works
- ❌ Returning `void` from action methods (return the page for chaining)
- ❌ Storing state in page objects (they should be stateless)
- ❌ BaseUrl in page objects (it belongs on the BrowserContext)
