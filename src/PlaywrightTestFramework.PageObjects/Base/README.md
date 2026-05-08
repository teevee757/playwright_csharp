# Base Page Objects

This directory contains base classes for the Page Object Model.

## BasePage

Base class for all page objects. Provides:

- **Fluent navigation**: `NavigateAsync()`, `NavigateAndWaitAsync()`, `GoBackAsync()`
- **Web-first assertions**: `AssertVisibleAsync()`, `AssertTextAsync()`, `AssertUrlAsync()`, etc.
- **Resilient locators**: `ByRole()`, `ByLabel()`, `ByText()`, `ByTestId()`, `ByPlaceholder()`
- **Common actions**: `FillAsync()`, `ClickAsync()`, `SelectAsync()`, `CheckAsync()`
- **Page state**: `CurrentUrl`, `GetTitleAsync()`, `IsAtExpectedUrl()`

### Base URL

The base URL is configured at the browser context level via `BrowserOptions.BaseUrl` in `appsettings.json`. Page objects use relative paths only — Playwright resolves them against the context's `BaseURL` automatically.

```json
{
  "Browser": {
    "BaseUrl": "https://localhost:5000"
  }
}
```

### Usage

```csharp
public class LoginPage : BasePage
{
    protected override string PagePath => "/login";

    public LoginPage(IPage page, ILogger<LoginPage> logger)
        : base(page, logger) { }

    public async Task LoginAsync(string username, string password)
    {
        await FillAsync(ByLabel("Username"), username);
        await FillAsync(ByLabel("Password"), password);
        await ClickAsync(ByRole(AriaRole.Button, "Sign in"));
    }

    public override async Task WaitForPageLoadAsync()
    {
        await AssertVisibleAsync(ByRole(AriaRole.Heading, "Sign In"));
    }
}
```

## BaseComponent

Base class for reusable UI components. All locators are scoped to the component root.

### Usage

```csharp
public class HeaderComponent : BaseComponent
{
    public HeaderComponent(IPage page, ILogger logger)
        : base(page, "header", logger) { }

    public async Task ClickLogoAsync()
    {
        await ClickAsync(ByRole(AriaRole.Link, "Home"));
    }
}
```
