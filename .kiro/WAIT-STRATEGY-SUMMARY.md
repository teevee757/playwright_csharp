# Wait Strategy - Quick Summary

## The Core Problem

**You said**: "Playwright has automatic wait but I cannot seem to get it to work properly."

**The truth**: Playwright auto-waits for **actionability**, not for **your business logic**.

---

## What Playwright Auto-Waits For

✅ **Actions auto-wait** for elements to be actionable:
- `ClickAsync()` - Waits for clickable
- `FillAsync()` - Waits for fillable
- `CheckAsync()` - Waits for checkable

❌ **Checks do NOT auto-wait** - they're one-shot:
- `IsVisibleAsync()` - Checks right now
- `TextContentAsync()` - Gets text right now
- `CountAsync()` - Counts right now

---

## The Solution

### ❌ WRONG - One-Shot Checks

```csharp
// This checks ONCE and might be too early
await page.Locator(".submit").ClickAsync();
var text = await page.Locator(".success").TextContentAsync();
Assert.AreEqual("Success!", text);  // Fails if message appears 100ms later
```

### ✅ CORRECT - Web-First Assertions

```csharp
// This RETRIES until condition is met or timeout
await page.Locator(".submit").ClickAsync();
await Expect(page.Locator(".success")).ToHaveTextAsync("Success!");
// Automatically retries for up to 5 seconds (default)
```

---

## Common Mistakes

### Mistake 1: Using Hardcoded Waits

```csharp
// ❌ NEVER DO THIS
await page.WaitForTimeoutAsync(5000);
await Task.Delay(5000);
```

### Mistake 2: Relying on networkidle

```csharp
// ❌ UNRELIABLE for SPAs
await page.GotoAsync("/app", new() { WaitUntil = WaitUntilState.NetworkIdle });
```

### Mistake 3: Redundant Waits

```csharp
// ❌ REDUNDANT - ClickAsync already waits
await page.Locator(".button").WaitForAsync();
await page.Locator(".button").ClickAsync();
```

### Mistake 4: Race Conditions with API

```csharp
// ❌ RACE CONDITION - response might arrive before listener
await page.Locator(".load").ClickAsync();
await page.WaitForResponseAsync(r => r.Url.Contains("/api/data"));
```

---

## The Right Way

### 1. Use Web-First Assertions

```csharp
await Expect(page.Locator(".element")).ToBeVisibleAsync();
await Expect(page.Locator(".text")).ToHaveTextAsync("Expected");
await Expect(page.Locator(".items")).ToHaveCountAsync(5);
```

### 2. Wait for API Responses Correctly

```csharp
// 1. Set up listener FIRST (no await)
var responsePromise = page.WaitForResponseAsync(r => r.Url.Contains("/api/data"));

// 2. Trigger action SECOND
await page.Locator(".load").ClickAsync();

// 3. Await response THIRD
await responsePromise;
```

### 3. Use Framework Helpers

```csharp
// Wait for loading spinner
await page.WaitForLoadingAsync();

// Wait for API with action
var response = await page.WaitForApiResponseAsync(
    "/api/users",
    async () => await page.Locator(".load").ClickAsync()
);

// Wait for success or error
var success = await page.WaitForFeedbackAsync(".success", ".error");
```

---

## Quick Reference

| Scenario | Solution |
|----------|----------|
| Wait for visible | `await Expect(locator).ToBeVisibleAsync()` |
| Wait for text | `await Expect(locator).ToHaveTextAsync("text")` |
| Wait for count | `await Expect(locator).ToHaveCountAsync(5)` |
| Wait for hidden | `await Expect(locator).ToBeHiddenAsync()` |
| Wait for API | `await page.WaitForApiResponseAsync(...)` |
| Wait for loading | `await page.WaitForLoadingAsync()` |
| Wait for URL | `await page.WaitForUrlAsync("/dashboard")` |

---

## What Your Framework Provides

✅ **WaitHelpers.cs** - Smart wait utilities
✅ **Wait strategy constants** - Standardized timeouts and selectors
✅ **Comprehensive guide** - `.kiro/WAIT-STRATEGIES-GUIDE.md`
✅ **Usage examples** - `.kiro/WAIT-HELPERS-EXAMPLES.md`
✅ **Audit rules** - Detect wait anti-patterns

---

## Key Takeaways

1. **Playwright auto-waits for actionability, not business logic**
2. **Use web-first assertions (`Expect`) instead of one-shot checks**
3. **Never use hardcoded sleeps (`WaitForTimeoutAsync`)**
4. **Set up API listeners BEFORE triggering actions**
5. **Wait for what users see, not what the network does**

---

## Next Steps

1. Read: `.kiro/WAIT-STRATEGIES-GUIDE.md` - Complete guide
2. Use: `WaitHelpers` extension methods - Common patterns
3. Reference: `.kiro/WAIT-HELPERS-EXAMPLES.md` - Real examples
4. Audit: Run `#playwright-audit` to find wait anti-patterns

**Remember**: If you're using `WaitForTimeoutAsync`, you're doing it wrong!
