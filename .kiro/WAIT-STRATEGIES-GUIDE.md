# Playwright Wait Strategies - The Complete Guide

## The Auto-Wait Misconception

**Common belief**: "Playwright waits automatically, so I don't need to worry about timing."

**Reality**: Playwright auto-waits for **actionability**, not for **your specific business logic**.

---

## What Playwright Auto-Waits For

### Actions That Auto-Wait (On ANY Element)
These methods automatically wait for elements to be **actionable**, regardless of element type:

```csharp
// ✅ Auto-waits on ANY element - not just buttons/inputs
await page.Locator(".any-element").ClickAsync();           // ANY clickable element
await page.Locator(".any-element").DblClickAsync();        // ANY element
await page.Locator(".any-element").HoverAsync();           // ANY element
await page.Locator(".any-element").FocusAsync();           // ANY element
await page.Locator(".any-element").TapAsync();             // ANY element (mobile)
await page.Locator(".any-element").FillAsync("text");      // ANY fillable element
await page.Locator(".any-element").CheckAsync();           // Checkboxes/radio buttons
await page.Locator(".any-element").UncheckAsync();         // Checkboxes
await page.Locator(".any-element").SelectOptionAsync();    // Select dropdowns
await page.Locator(".any-element").SetInputFilesAsync();   // File inputs
await page.Locator(".any-element").PressAsync("Enter");    // ANY element
await page.Locator(".any-element").TypeAsync("text");      // ANY element
await page.Locator(".any-element").DispatchEventAsync();   // ANY element
await page.Locator(".any-element").DragToAsync();          // ANY element
```

**Key Point**: Auto-wait is based on the **ACTION**, not the **ELEMENT TYPE**.

### Examples of Auto-Wait on Different Elements

```csharp
// ✅ Auto-waits on a <div> with click handler
await page.Locator("div.custom-button").ClickAsync();

// ✅ Auto-waits on a <span> with click handler
await page.Locator("span.clickable").ClickAsync();

// ✅ Auto-waits on an <a> link
await page.Locator("a.nav-link").ClickAsync();

// ✅ Auto-waits on a <li> list item
await page.Locator("li.menu-item").ClickAsync();

// ✅ Auto-waits on custom elements
await page.Locator("custom-component").ClickAsync();

// ✅ Auto-waits on SVG elements
await page.Locator("svg.icon").ClickAsync();
```

### What "Actionable" Means
Playwright waits until the element is:
1. **Attached** to the DOM
2. **Visible** (not `display: none`, `visibility: hidden`, or `opacity: 0`)
3. **Stable** (not animating or moving)
4. **Enabled** (not `disabled` attribute - for form controls)
5. **Not covered** by other elements (not obscured)
6. **Receives events** (pointer-events not disabled)

**This applies to ANY element when you use an action method, not just specific element types.**

### What Playwright Does NOT Auto-Wait For
```csharp
// ❌ Does NOT auto-wait - these are QUERY methods (one-shot checks)
var isVisible = await page.Locator(".status").IsVisibleAsync();
var text = await page.Locator(".message").TextContentAsync();
var count = await page.Locator("li").CountAsync();
var innerHTML = await page.Locator(".content").InnerHTMLAsync();
var innerText = await page.Locator(".content").InnerTextAsync();
var attribute = await page.Locator(".element").GetAttributeAsync("data-id");
var boundingBox = await page.Locator(".element").BoundingBoxAsync();

// ❌ Does NOT auto-wait - immediate state check
if (await page.Locator(".error").IsVisibleAsync())
{
    // This might be false even if error appears 100ms later
}
```

**Key Distinction**:
- **ACTION methods** (Click, Fill, etc.) = Auto-wait ✅
- **QUERY methods** (IsVisible, TextContent, etc.) = No auto-wait ❌

---

## Why Auto-Wait "Doesn't Work"

### Problem 1: Using One-Shot Checks Instead of Assertions

```csharp
// ❌ WRONG - One-shot check, no retry
await page.Locator(".submit").ClickAsync();
var successMessage = await page.Locator(".success").TextContentAsync();
Assert.AreEqual("Success!", successMessage);
// Fails if message takes 100ms to appear

// ✅ CORRECT - Web-first assertion with auto-retry
await page.Locator(".submit").ClickAsync();
await Expect(page.Locator(".success")).ToHaveTextAsync("Success!");
// Retries until text appears or timeout
```

### Problem 2: Checking State Before It's Ready

```csharp
// ❌ WRONG - Checking too early
await page.Locator(".load-data").ClickAsync();
var items = await page.Locator(".item").CountAsync();
Assert.AreEqual(5, items);
// Fails if items load asynchronously

// ✅ CORRECT - Wait for expected state
await page.Locator(".load-data").ClickAsync();
await Expect(page.Locator(".item")).ToHaveCountAsync(5);
// Retries until 5 items appear
```

### Problem 3: Waiting for Network, Not UI

```csharp
// ❌ WRONG - networkidle is unreliable
await page.GotoAsync("/dashboard", new() { WaitUntil = WaitUntilState.NetworkIdle });
// Fails with WebSockets, long-polling, or slow APIs

// ✅ CORRECT - Wait for visible UI element
await page.GotoAsync("/dashboard");
await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" }))
    .ToBeVisibleAsync();
// Waits for what users actually see
```

### Problem 4: Race Conditions with API Calls

```csharp
// ❌ WRONG - Listener set up after action (race condition)
await page.Locator(".load-button").ClickAsync();
await page.WaitForResponseAsync(r => r.Url.Contains("/api/data"));
// Response might arrive before listener is ready

// ✅ CORRECT - Set up listener BEFORE action
var responsePromise = page.WaitForResponseAsync(r => 
    r.Url.Contains("/api/data") && r.Status == 200);
await page.Locator(".load-button").ClickAsync();
await responsePromise;
// Listener is ready before request is triggered
```

---

## The Right Way to Wait

### 1. Use Web-First Assertions (Primary Strategy)

```csharp
// ✅ Wait for visibility
await Expect(page.Locator(".status")).ToBeVisibleAsync();

// ✅ Wait for text content
await Expect(page.Locator(".message")).ToHaveTextAsync("Complete");

// ✅ Wait for count
await Expect(page.Locator(".item")).ToHaveCountAsync(5);

// ✅ Wait for attribute
await Expect(page.Locator(".progress")).ToHaveAttributeAsync("data-status", "done");

// ✅ Wait for URL
await Expect(page).ToHaveURLAsync(new Regex("/dashboard$"));

// ✅ Wait for enabled state
await Expect(page.Locator(".submit")).ToBeEnabledAsync();
```

### 2. Wait for Specific Conditions

```csharp
// ✅ Wait for element to be attached
await page.Locator(".dynamic-content").WaitForAsync(new() { State = WaitForSelectorState.Attached });

// ✅ Wait for element to be hidden
await Expect(page.Locator(".loading-spinner")).ToBeHiddenAsync();

// ✅ Wait for element to be detached
await page.Locator(".modal").WaitForAsync(new() { State = WaitForSelectorState.Detached });
```

### 3. Wait for Network Events

```csharp
// ✅ Wait for specific response
var responsePromise = page.WaitForResponseAsync(r => 
    r.Url.Contains("/api/users") && r.Status == 200);
await page.Locator(".load-users").ClickAsync();
var response = await responsePromise;

// ✅ Wait for request
var requestPromise = page.WaitForRequestAsync(r => r.Url.Contains("/api/save"));
await page.Locator(".save-button").ClickAsync();
await requestPromise;

// ✅ Wait for multiple responses
var response1 = page.WaitForResponseAsync(r => r.Url.Contains("/api/data1"));
var response2 = page.WaitForResponseAsync(r => r.Url.Contains("/api/data2"));
await page.Locator(".load-all").ClickAsync();
await Task.WhenAll(response1, response2);
```

### 4. Wait for Custom Conditions (Last Resort)

```csharp
// ✅ Wait for custom JavaScript condition
await page.WaitForFunctionAsync(@"
    () => window.appState && window.appState.initialized === true
");

// ✅ Poll for complex state
await Expect.Poll(async () =>
{
    var state = await page.Locator(".status").GetAttributeAsync("data-state");
    return state;
}).ToBe("ready");
```

---

## Common Wait Scenarios & Solutions

### Scenario 1: Waiting for Data to Load

```csharp
// ❌ WRONG
await page.Locator(".load-data").ClickAsync();
await page.WaitForTimeoutAsync(2000);  // Blind wait
var items = await page.Locator(".item").CountAsync();

// ✅ CORRECT
await page.Locator(".load-data").ClickAsync();
await Expect(page.Locator(".item")).ToHaveCountAsync(5, new() { Timeout = 10_000 });
```

### Scenario 2: Waiting for Loading Spinner to Disappear

```csharp
// ❌ WRONG
await page.Locator(".submit").ClickAsync();
while (await page.Locator(".spinner").IsVisibleAsync())
{
    await Task.Delay(100);  // Manual polling
}

// ✅ CORRECT
await page.Locator(".submit").ClickAsync();
await Expect(page.Locator(".spinner")).ToBeHiddenAsync();
```

### Scenario 3: Waiting for Text to Change

```csharp
// ❌ WRONG
var oldText = await page.Locator(".counter").TextContentAsync();
await page.Locator(".increment").ClickAsync();
await page.WaitForTimeoutAsync(500);
var newText = await page.Locator(".counter").TextContentAsync();

// ✅ CORRECT
await page.Locator(".increment").ClickAsync();
await Expect(page.Locator(".counter")).ToHaveTextAsync("1");
```

### Scenario 4: Waiting for Multiple Elements

```csharp
// ❌ WRONG
await page.Locator(".load-all").ClickAsync();
await page.WaitForTimeoutAsync(3000);

// ✅ CORRECT
await page.Locator(".load-all").ClickAsync();
await Expect(page.Locator(".item-1")).ToBeVisibleAsync();
await Expect(page.Locator(".item-2")).ToBeVisibleAsync();
await Expect(page.Locator(".item-3")).ToBeVisibleAsync();
```

### Scenario 5: Waiting for API Call to Complete

```csharp
// ❌ WRONG
await page.Locator(".save").ClickAsync();
await page.WaitForTimeoutAsync(1000);
await Expect(page.Locator(".success")).ToBeVisibleAsync();

// ✅ CORRECT - Option 1: Wait for response
var responsePromise = page.WaitForResponseAsync(r => 
    r.Url.Contains("/api/save") && r.Status == 200);
await page.Locator(".save").ClickAsync();
await responsePromise;
await Expect(page.Locator(".success")).ToBeVisibleAsync();

// ✅ CORRECT - Option 2: Just wait for UI feedback
await page.Locator(".save").ClickAsync();
await Expect(page.Locator(".success")).ToBeVisibleAsync();
// If success message appears, API call succeeded
```

### Scenario 6: Waiting for Animation to Complete

```csharp
// ❌ WRONG
await page.Locator(".menu-toggle").ClickAsync();
await page.WaitForTimeoutAsync(500);  // Guess animation duration
await page.Locator(".menu-item").ClickAsync();

// ✅ CORRECT - Playwright waits for stability automatically
await page.Locator(".menu-toggle").ClickAsync();
await page.Locator(".menu-item").ClickAsync();
// ClickAsync waits for element to stop animating
```

### Scenario 7: Waiting for Conditional Content

```csharp
// ❌ WRONG
await page.Locator(".submit").ClickAsync();
if (await page.Locator(".error").IsVisibleAsync())
{
    // Might miss error that appears 50ms later
}

// ✅ CORRECT - Use toPass for conditional logic
await page.Locator(".submit").ClickAsync();
await Expect(async () =>
{
    var errorVisible = await page.Locator(".error").IsVisibleAsync();
    var successVisible = await page.Locator(".success").IsVisibleAsync();
    Assert.IsTrue(errorVisible || successVisible, "Either error or success should appear");
}).ToPassAsync(new() { Timeout = 5_000 });
```

---

## Timeout Configuration

### Default Timeouts
```csharp
// Playwright defaults
// - Action timeout: 30 seconds
// - Navigation timeout: 30 seconds
// - Expect timeout: 5 seconds
```

### Setting Timeouts

```csharp
// ✅ Global timeout (in BrowserOptions)
var options = new BrowserOptions
{
    TimeoutMs = 30_000,
    NavigationTimeoutMs = 30_000
};

// ✅ Per-assertion timeout
await Expect(page.Locator(".slow-element"))
    .ToBeVisibleAsync(new() { Timeout = 60_000 });

// ✅ Per-action timeout
await page.Locator(".button").ClickAsync(new() { Timeout = 10_000 });

// ✅ Per-navigation timeout
await page.GotoAsync("/slow-page", new() { Timeout = 60_000 });
```

---

## Anti-Patterns to Avoid

### ❌ Never Use These

```csharp
// ❌ NEVER: Hardcoded sleep
await page.WaitForTimeoutAsync(5000);
await Task.Delay(5000);
Thread.Sleep(5000);

// ❌ NEVER: networkidle for SPAs
await page.GotoAsync("/app", new() { WaitUntil = WaitUntilState.NetworkIdle });

// ❌ NEVER: Manual retry loops
int retries = 5;
while (retries > 0)
{
    if (await page.Locator(".element").IsVisibleAsync())
        break;
    await Task.Delay(1000);
    retries--;
}

// ❌ NEVER: Redundant waits before actions
await page.Locator(".button").WaitForAsync();
await page.Locator(".button").ClickAsync();  // Already waits!

// ❌ NEVER: Force actions to skip waiting
await page.Locator(".button").ClickAsync(new() { Force = true });
```

---

## Best Practices Summary

### ✅ DO

1. **Use web-first assertions** - `Expect(locator).ToBeVisibleAsync()`
2. **Wait for user-visible state** - What users see, not network
3. **Set up listeners before actions** - Avoid race conditions
4. **Use specific conditions** - Wait for exact state you need
5. **Configure timeouts appropriately** - Longer for slow operations
6. **Trust auto-wait for actions** - Don't add redundant waits

### ❌ DON'T

1. **Use hardcoded sleeps** - `WaitForTimeoutAsync`, `Task.Delay`
2. **Use one-shot checks** - `IsVisibleAsync()`, `TextContentAsync()`
3. **Rely on networkidle** - Unreliable for modern apps
4. **Write manual retry loops** - Use `ToPassAsync` or `Poll`
5. **Force actions** - `{ Force = true }` hides real issues
6. **Wait before auto-waiting actions** - Redundant and wasteful

---

## Framework Utilities Needed

Your framework should provide:

1. **Smart wait helpers** - Common wait patterns
2. **Retry utilities** - `ToPassAsync` wrappers
3. **Network wait helpers** - Response/request waiting
4. **Custom condition helpers** - Business logic waits
5. **Timeout constants** - Standardized timeout values
6. **Wait strategy documentation** - This guide!

---

## Quick Reference

| Scenario | Solution |
|----------|----------|
| Wait for element visible | `await Expect(locator).ToBeVisibleAsync()` |
| Wait for text | `await Expect(locator).ToHaveTextAsync("text")` |
| Wait for count | `await Expect(locator).ToHaveCountAsync(5)` |
| Wait for hidden | `await Expect(locator).ToBeHiddenAsync()` |
| Wait for API response | `var p = page.WaitForResponseAsync(...); await action; await p;` |
| Wait for URL | `await Expect(page).ToHaveURLAsync(regex)` |
| Wait for custom condition | `await Expect.Poll(async () => ...).ToBe(...)` |
| Wait for multiple conditions | `await Expect(async () => { ... }).ToPassAsync()` |

---

## Remember

**Playwright auto-waits for actionability, not for your business logic.**

You still need to:
- Use web-first assertions for state checks
- Wait for specific UI feedback
- Set up network listeners before actions
- Avoid hardcoded timeouts

When in doubt: **Wait for what the user sees, not what the network does.**
