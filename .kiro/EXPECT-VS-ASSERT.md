# Expect vs Assert - When to Use Which

## The Rule

**Use `Expect` for UI state. Use `Assert` for everything else.**

---

## Quick Answer

### ✅ Use `Expect` (Playwright Assertions)

For **anything related to the page/UI** that might need time to appear or change:

```csharp
// ✅ UI element visibility
await Expect(page.Locator(".message")).ToBeVisibleAsync();

// ✅ UI element text content
await Expect(page.Locator(".status")).ToHaveTextAsync("Complete");

// ✅ UI element count
await Expect(page.Locator(".item")).ToHaveCountAsync(5);

// ✅ Page URL
await Expect(page).ToHaveURLAsync("/dashboard");

// ✅ Element attributes
await Expect(page.Locator(".button")).ToHaveAttributeAsync("disabled", "true");
```

### ✅ Use `Assert` (Test Framework Assertions)

For **everything else** - data, calculations, API responses, non-UI logic:

```csharp
// ✅ API response data
var response = await apiClient.GetUserAsync(123);
Assert.AreEqual("John Doe", response.Name);
Assert.AreEqual(30, response.Age);

// ✅ Calculations
var total = CalculateTotal(items);
Assert.AreEqual(100.50m, total);

// ✅ Collections (non-UI)
var users = await database.GetUsersAsync();
Assert.AreEqual(5, users.Count);
Assert.IsTrue(users.Any(u => u.Name == "John"));

// ✅ Boolean conditions
Assert.IsTrue(user.IsActive);
Assert.IsFalse(user.IsDeleted);

// ✅ Null checks
Assert.IsNotNull(result);
Assert.IsNull(error);

// ✅ Type checks
Assert.IsInstanceOfType(result, typeof(UserDto));

// ✅ String operations (non-UI)
Assert.IsTrue(email.Contains("@"));
Assert.IsTrue(password.Length >= 8);
```

---

## Why the Distinction?

### `Expect` = Async UI Waiting

Playwright's `Expect` is designed for **asynchronous UI state** that changes over time:

```csharp
// UI takes time to update
await page.Locator(".submit").ClickAsync();

// ✅ Expect waits/retries for UI to update
await Expect(page.Locator(".success")).ToBeVisibleAsync();
// Retries: Is it visible? No... wait... Is it visible? No... wait... Yes! ✓
```

### `Assert` = Immediate Value Check

Test framework `Assert` is for **synchronous data** that's already available:

```csharp
// Data is already available
var response = await apiClient.GetDataAsync();

// ✅ Assert checks the value immediately
Assert.AreEqual(200, response.StatusCode);
// No retry needed - value is already there
```

---

## Detailed Comparison

### Scenario 1: Checking UI Element Text

```csharp
// ❌ WRONG - Assert doesn't wait for UI
await page.Locator(".submit").ClickAsync();
var text = await page.Locator(".result").TextContentAsync();
Assert.AreEqual("Success", text);  // Might fail if result appears slowly

// ✅ CORRECT - Expect waits for UI
await page.Locator(".submit").ClickAsync();
await Expect(page.Locator(".result")).ToHaveTextAsync("Success");
// Retries until text appears
```

### Scenario 2: Checking API Response

```csharp
// ❌ WRONG - Expect is overkill for non-UI data
var response = await apiClient.GetUserAsync(123);
await Expect(response.Name).ToBe("John");  // This doesn't even compile!

// ✅ CORRECT - Assert for immediate data
var response = await apiClient.GetUserAsync(123);
Assert.AreEqual("John", response.Name);
// Data is already there, no waiting needed
```

### Scenario 3: Checking Element Count

```csharp
// ❌ WRONG - Assert doesn't wait for elements to load
await page.Locator(".load-items").ClickAsync();
var count = await page.Locator(".item").CountAsync();
Assert.AreEqual(5, count);  // Might fail if items load slowly

// ✅ CORRECT - Expect waits for elements
await page.Locator(".load-items").ClickAsync();
await Expect(page.Locator(".item")).ToHaveCountAsync(5);
// Retries until 5 items appear
```

### Scenario 4: Checking Calculation Result

```csharp
// ❌ WRONG - Expect is for UI, not calculations
var total = items.Sum(i => i.Price);
await Expect(total).ToBe(100.50m);  // This doesn't even compile!

// ✅ CORRECT - Assert for calculations
var total = items.Sum(i => i.Price);
Assert.AreEqual(100.50m, total);
// Immediate calculation, no waiting needed
```

---

## When to Use Each

### Use `Expect` When:

✅ Checking if an element is visible/hidden  
✅ Checking element text content  
✅ Checking element count  
✅ Checking element attributes  
✅ Checking page URL  
✅ Checking element state (enabled/disabled/checked)  
✅ Anything that involves the DOM/UI  

**Rule of thumb**: If it's on the page and might take time to appear/change, use `Expect`.

### Use `Assert` When:

✅ Checking API response data  
✅ Checking database query results  
✅ Checking calculations  
✅ Checking business logic  
✅ Checking collections (non-UI)  
✅ Checking null/not null  
✅ Checking types  
✅ Checking boolean conditions  
✅ Anything that's not UI-related  

**Rule of thumb**: If it's data that's already available (not UI), use `Assert`.

---

## Common Patterns

### Pattern 1: UI Assertion + Data Assertion

```csharp
// ✅ Expect for UI
await Expect(page.Locator(".user-name")).ToHaveTextAsync("John Doe");

// ✅ Assert for extracted data
var userName = await page.Locator(".user-name").TextContentAsync();
Assert.IsTrue(userName?.Contains("John"));  // Additional check on the data
```

### Pattern 2: API Response + UI Update

```csharp
// ✅ Wait for API response
var response = await page.WaitForApiResponseAsync(
    "/api/users",
    async () => await page.Locator(".load").ClickAsync()
);

// ✅ Assert on API data
Assert.AreEqual(200, response.Status);
var json = await response.JsonAsync();
Assert.IsNotNull(json);

// ✅ Expect for UI update
await Expect(page.Locator(".user-list")).ToBeVisibleAsync();
await Expect(page.Locator(".user-item")).ToHaveCountAsync(5);
```

### Pattern 3: Form Validation

```csharp
// ✅ Expect for UI validation messages
await page.Locator("#email").FillAsync("invalid-email");
await page.Locator(".submit").ClickAsync();
await Expect(page.Locator(".error-message")).ToBeVisibleAsync();
await Expect(page.Locator(".error-message")).ToHaveTextAsync("Invalid email format");

// ✅ Assert for validation logic (if testing the validator directly)
var isValid = EmailValidator.IsValid("invalid-email");
Assert.IsFalse(isValid);
```

---

## Real-World Examples

### Example 1: Login Test

```csharp
[Test]
public async Task LoginTest()
{
    await page.GotoAsync("/login");
    
    // Actions
    await page.Locator("#username").FillAsync("user@test.com");
    await page.Locator("#password").FillAsync("password");
    await page.Locator(".login-button").ClickAsync();
    
    // ✅ Expect for UI checks
    await Expect(page).ToHaveURLAsync("/dashboard");
    await Expect(page.Locator(".welcome-message")).ToBeVisibleAsync();
    await Expect(page.Locator(".user-name")).ToHaveTextAsync("John Doe");
    
    // ✅ Assert for extracted data
    var userName = await page.Locator(".user-name").TextContentAsync();
    Assert.IsNotNull(userName);
    Assert.IsTrue(userName.Length > 0);
}
```

### Example 2: API + UI Test

```csharp
[Test]
public async Task CreateUserTest()
{
    // Wait for API call
    var response = await page.WaitForApiResponseAsync(
        "/api/users",
        async () =>
        {
            await page.Locator("#name").FillAsync("John Doe");
            await page.Locator(".create-button").ClickAsync();
        }
    );
    
    // ✅ Assert on API response
    Assert.AreEqual(201, response.Status);
    var json = await response.JsonAsync<UserResponse>();
    Assert.IsNotNull(json);
    Assert.AreEqual("John Doe", json.Name);
    Assert.IsTrue(json.Id > 0);
    
    // ✅ Expect for UI feedback
    await Expect(page.Locator(".success-message")).ToBeVisibleAsync();
    await Expect(page.Locator(".success-message")).ToHaveTextAsync("User created successfully");
}
```

### Example 3: Data Processing Test

```csharp
[Test]
public async Task DataProcessingTest()
{
    // Load data
    await page.GotoAsync("/data");
    await page.Locator(".load-data").ClickAsync();
    
    // ✅ Expect for UI to show data loaded
    await Expect(page.Locator(".data-row")).ToHaveCountAsync(10);
    
    // Extract data for processing
    var values = await page.Locator(".data-value").AllTextContentsAsync();
    
    // ✅ Assert on processed data
    Assert.AreEqual(10, values.Count);
    var sum = values.Select(v => int.Parse(v)).Sum();
    Assert.AreEqual(550, sum);
    Assert.IsTrue(values.All(v => int.Parse(v) > 0));
}
```

---

## Common Mistakes

### ❌ Mistake 1: Using Assert for UI State

```csharp
// ❌ WRONG - Assert doesn't wait
await page.Locator(".submit").ClickAsync();
var isVisible = await page.Locator(".success").IsVisibleAsync();
Assert.IsTrue(isVisible);  // Flaky!

// ✅ CORRECT - Expect waits
await page.Locator(".submit").ClickAsync();
await Expect(page.Locator(".success")).ToBeVisibleAsync();
```

### ❌ Mistake 2: Using Expect for Non-UI Data

```csharp
// ❌ WRONG - Expect is for UI, not data
var response = await apiClient.GetUserAsync(123);
await Expect(response.Name).ToBe("John");  // Doesn't compile!

// ✅ CORRECT - Assert for data
var response = await apiClient.GetUserAsync(123);
Assert.AreEqual("John", response.Name);
```

### ❌ Mistake 3: Mixing Them Incorrectly

```csharp
// ❌ WRONG - Using Assert after getting UI data without waiting
var text = await page.Locator(".result").TextContentAsync();
Assert.AreEqual("Success", text);  // Flaky!

// ✅ CORRECT - Use Expect to wait, then Assert if needed
await Expect(page.Locator(".result")).ToHaveTextAsync("Success");
var text = await page.Locator(".result").TextContentAsync();
Assert.IsTrue(text?.Contains("Success"));  // Additional check
```

---

## Decision Tree

```
Is it related to the UI/DOM?
├─ YES → Use Expect
│   └─ await Expect(locator).ToBeVisibleAsync()
│
└─ NO → Use Assert
    └─ Assert.AreEqual(expected, actual)
```

---

## Summary Table

| What You're Checking | Use | Example |
|---------------------|-----|---------|
| Element visibility | `Expect` | `await Expect(locator).ToBeVisibleAsync()` |
| Element text | `Expect` | `await Expect(locator).ToHaveTextAsync("text")` |
| Element count | `Expect` | `await Expect(locator).ToHaveCountAsync(5)` |
| Page URL | `Expect` | `await Expect(page).ToHaveURLAsync("/path")` |
| Element attribute | `Expect` | `await Expect(locator).ToHaveAttributeAsync("attr", "value")` |
| API response data | `Assert` | `Assert.AreEqual(200, response.Status)` |
| Calculations | `Assert` | `Assert.AreEqual(100, total)` |
| Collections (non-UI) | `Assert` | `Assert.AreEqual(5, list.Count)` |
| Boolean logic | `Assert` | `Assert.IsTrue(condition)` |
| Null checks | `Assert` | `Assert.IsNotNull(value)` |

---

## Key Takeaways

1. **`Expect` = UI/DOM state that needs waiting**
2. **`Assert` = Data/logic that's already available**
3. **Use `Expect` for anything on the page**
4. **Use `Assert` for everything else**
5. **You can use both in the same test** - they serve different purposes

---

## Bottom Line

**Not "always use Expect, no Assert" - use the right tool for the job:**

- **UI checks** → `Expect` (waits/retries)
- **Data checks** → `Assert` (immediate)

Both have their place in a well-written test!
