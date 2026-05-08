# Wait Helpers - Usage Examples

## Quick Start

The `WaitHelpers` class provides extension methods for common wait scenarios.

```csharp
using PlaywrightTestFramework.Core.Utilities;
```

---

## Common Scenarios

### 1. Wait for Loading Spinner to Disappear

```csharp
// ✅ Simple - uses default selectors
await page.WaitForLoadingAsync();

// ✅ Custom selector
await page.WaitForLoadingAsync(".my-custom-spinner");

// ✅ With custom timeout
await page.WaitForLoadingAsync(timeout: 60_000);
```

**When to use**: After clicking buttons that trigger data loading, form submissions, page transitions.

---

### 2. Wait for API Response

```csharp
// ✅ Wait for single API call
var response = await page.WaitForApiResponseAsync(
    urlPattern: "/api/users",
    action: async () => await page.Locator(".load-users").ClickAsync()
);

// ✅ With expected status code
var response = await page.WaitForApiResponseAsync(
    urlPattern: "/api/save",
    action: async () => await page.Locator(".save-button").ClickAsync(),
    expectedStatus: 201
);

// ✅ With custom timeout
var response = await page.WaitForApiResponseAsync(
    urlPattern: "/api/slow-endpoint",
    action: async () => await page.Locator(".trigger").ClickAsync(),
    timeout: 60_000
);
```

**When to use**: When you need to verify API calls complete successfully, or need response data for assertions.

---

### 3. Wait for Multiple API Responses

```csharp
// ✅ Wait for multiple parallel API calls
var responses = await page.WaitForMultipleApiResponsesAsync(
    urlPatterns: ["/api/users", "/api/products", "/api/settings"],
    action: async () => await page.Locator(".load-all").ClickAsync()
);

// Verify all responses
Assert.AreEqual(3, responses.Length);
Assert.IsTrue(responses.All(r => r.Ok));
```

**When to use**: Dashboard loads, batch operations, parallel data fetching.

---

### 4. Wait for Text to Change

```csharp
// ✅ Wait for counter to update
await page.Locator(".increment").ClickAsync();
await page.Locator(".counter").WaitForTextChangeAsync("1");

// ✅ Wait for status to change
await page.Locator(".process").ClickAsync();
await page.Locator(".status").WaitForTextChangeAsync("Complete");

// ✅ With custom timeout
await page.Locator(".slow-update").WaitForTextChangeAsync(
    expectedText: "Updated",
    timeout: 10_000
);
```

**When to use**: Counters, status indicators, dynamic text updates.

---

### 5. Wait for Attribute Change

```csharp
// ✅ Wait for data attribute
await page.Locator(".submit").ClickAsync();
await page.Locator(".form").WaitForAttributeAsync(
    attributeName: "data-status",
    expectedValue: "submitted"
);

// ✅ Wait for class change
await page.Locator(".toggle").ClickAsync();
await page.Locator(".panel").WaitForAttributeAsync(
    attributeName: "class",
    expectedValue: "panel expanded"
);

// ✅ Wait for aria attribute
await page.Locator(".button").WaitForAttributeAsync(
    attributeName: "aria-expanded",
    expectedValue: "true"
);
```

**When to use**: State changes tracked via attributes, ARIA states, CSS classes.

---

### 6. Wait for Element Count

```csharp
// ✅ Wait for items to load
await page.Locator(".load-items").ClickAsync();
await page.Locator(".item").WaitForCountAsync(5);

// ✅ Wait for list to be empty
await page.Locator(".clear-all").ClickAsync();
await page.Locator(".item").WaitForCountAsync(0);

// ✅ With custom timeout
await page.Locator(".item").WaitForCountAsync(
    expectedCount: 100,
    timeout: 30_000
);
```

**When to use**: Lists, tables, search results, filtered data.

---

### 7. Wait for Custom Condition

```csharp
// ✅ Wait for complex business logic
await WaitHelpers.WaitForConditionAsync(
    condition: async () =>
    {
        var total = await page.Locator(".total").TextContentAsync();
        var parsed = int.Parse(total ?? "0");
        return parsed > 100;
    },
    errorMessage: "Total never exceeded 100"
);

// ✅ Wait for multiple conditions
await WaitHelpers.WaitForConditionAsync(
    condition: async () =>
    {
        var isVisible = await page.Locator(".success").IsVisibleAsync();
        var hasText = await page.Locator(".message").TextContentAsync() == "Done";
        return isVisible && hasText;
    },
    timeout: 10_000,
    pollInterval: 200
);
```

**When to use**: Complex business logic, multiple conditions, calculated values.

---

### 8. Wait for Success or Error Feedback

```csharp
// ✅ Handle either outcome
await page.Locator(".submit-form").ClickAsync();
var wasSuccessful = await page.WaitForFeedbackAsync(
    successSelector: ".success-message",
    errorSelector: ".error-message"
);

if (wasSuccessful)
{
    // Assert success scenario
    await Expect(page.Locator(".success-message"))
        .ToHaveTextAsync("Form submitted successfully");
}
else
{
    // Assert error scenario
    await Expect(page.Locator(".error-message"))
        .ToBeVisibleAsync();
}
```

**When to use**: Form submissions, operations that can succeed or fail, validation scenarios.

---

### 9. Wait for Page Ready

```csharp
// ✅ Wait for specific element that indicates page is loaded
await page.GotoAsync("/dashboard");
await page.WaitForPageReadyAsync(".dashboard-header");

// ✅ Wait for main content
await page.GotoAsync("/products");
await page.WaitForPageReadyAsync("[data-testid='product-list']");

// ✅ With custom timeout
await page.GotoAsync("/slow-page");
await page.WaitForPageReadyAsync(
    readySelector: ".content-loaded",
    timeout: 60_000
);
```

**When to use**: After navigation, instead of `networkidle`, for SPA page loads.

---

### 10. Wait for URL Change

```csharp
// ✅ Wait for navigation to complete
await page.Locator(".go-to-dashboard").ClickAsync();
await page.WaitForUrlAsync("/dashboard");

// ✅ Wait for URL with query params
await page.Locator(".filter-active").ClickAsync();
await page.WaitForUrlAsync(@"\?status=active");

// ✅ Wait for URL pattern
await page.Locator(".view-details").ClickAsync();
await page.WaitForUrlAsync(@"/products/\d+");
```

**When to use**: After navigation, URL-based routing, query parameter changes.

---

## Real-World Examples

### Example 1: Login Flow

```csharp
[Test]
public async Task LoginFlow()
{
    await page.GotoAsync("/login");
    
    // Fill credentials
    await page.Locator("#username").FillAsync("user@test.com");
    await page.Locator("#password").FillAsync("password");
    
    // Wait for login API call
    var response = await page.WaitForApiResponseAsync(
        urlPattern: "/api/auth/login",
        action: async () => await page.Locator(".login-button").ClickAsync()
    );
    
    // Verify response
    Assert.AreEqual(200, response.Status);
    
    // Wait for redirect
    await page.WaitForUrlAsync("/dashboard");
    
    // Wait for dashboard to load
    await page.WaitForPageReadyAsync(".dashboard-header");
}
```

### Example 2: Data Loading with Spinner

```csharp
[Test]
public async Task LoadDataWithSpinner()
{
    await page.GotoAsync("/users");
    
    // Trigger data load
    await page.Locator(".load-users").ClickAsync();
    
    // Wait for spinner to disappear
    await page.WaitForLoadingAsync();
    
    // Verify data loaded
    await page.Locator(".user-row").WaitForCountAsync(10);
}
```

### Example 3: Form Submission with Validation

```csharp
[Test]
public async Task FormSubmissionWithValidation()
{
    await page.GotoAsync("/contact");
    
    // Fill form
    await page.Locator("#name").FillAsync("John Doe");
    await page.Locator("#email").FillAsync("john@example.com");
    
    // Submit and wait for either success or error
    await page.Locator(".submit").ClickAsync();
    var wasSuccessful = await page.WaitForFeedbackAsync(
        successSelector: ".success-message",
        errorSelector: ".error-message"
    );
    
    Assert.IsTrue(wasSuccessful, "Form submission should succeed");
}
```

### Example 4: Search with Dynamic Results

```csharp
[Test]
public async Task SearchWithDynamicResults()
{
    await page.GotoAsync("/search");
    
    // Type search query
    await page.Locator("#search-input").FillAsync("playwright");
    
    // Wait for search API
    var response = await page.WaitForApiResponseAsync(
        urlPattern: "/api/search",
        action: async () => await page.Locator(".search-button").ClickAsync()
    );
    
    // Wait for results to appear
    await page.Locator(".search-result").WaitForCountAsync(5);
    
    // Verify first result
    await Expect(page.Locator(".search-result").First)
        .ToContainTextAsync("playwright");
}
```

### Example 5: Multi-Step Wizard

```csharp
[Test]
public async Task MultiStepWizard()
{
    await page.GotoAsync("/wizard");
    
    // Step 1
    await page.Locator("#step1-input").FillAsync("Value 1");
    await page.Locator(".next-button").ClickAsync();
    await page.WaitForUrlAsync(@"/wizard\?step=2");
    
    // Step 2
    await page.Locator("#step2-input").FillAsync("Value 2");
    await page.Locator(".next-button").ClickAsync();
    await page.WaitForUrlAsync(@"/wizard\?step=3");
    
    // Step 3 - Submit
    var response = await page.WaitForApiResponseAsync(
        urlPattern: "/api/wizard/submit",
        action: async () => await page.Locator(".submit-button").ClickAsync()
    );
    
    // Wait for success
    await page.WaitForPageReadyAsync(".success-page");
}
```

---

## Best Practices

### ✅ DO

1. **Use the right helper for the scenario** - Don't force-fit helpers
2. **Combine with web-first assertions** - Helpers + assertions = robust tests
3. **Set appropriate timeouts** - Longer for slow operations
4. **Wait for user-visible state** - What users see, not network
5. **Use constants for selectors** - Centralize common selectors

### ❌ DON'T

1. **Don't use helpers as a crutch** - Fix flaky tests, don't mask them
2. **Don't set excessive timeouts** - If you need 60s, something's wrong
3. **Don't wait for network when UI is enough** - UI feedback is more reliable
4. **Don't create custom helpers for one-off scenarios** - Use built-in Playwright methods
5. **Don't ignore failures** - If a wait times out, investigate why

---

## Troubleshooting

### Helper times out
- Check selector is correct
- Verify element actually appears
- Check if there's a loading state blocking it
- Increase timeout temporarily to diagnose

### Helper passes but test still fails
- You might be waiting for the wrong thing
- Check if there's additional state to wait for
- Verify the element is actually ready for interaction

### Helper is too slow
- Reduce timeout if you know it should be fast
- Check if you're waiting for something unnecessary
- Consider if you need to wait at all

---

## Summary

Wait helpers provide:
- ✅ Common wait patterns out of the box
- ✅ Proper async/await handling
- ✅ Race condition prevention
- ✅ Consistent timeout configuration
- ✅ Better test readability

Use them to make your tests more reliable and maintainable!
