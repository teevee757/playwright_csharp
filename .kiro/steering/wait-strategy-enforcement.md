---
inclusion: always
---

# Wait Strategy Enforcement

When writing or reviewing Playwright tests, enforce these wait strategy rules automatically.

## Critical Rules - Auto-Enforced

### Rule 1: NO Hardcoded Waits
**NEVER allow these in test code:**

```csharp
// ❌ FORBIDDEN
await page.WaitForTimeoutAsync(5000);
await Task.Delay(5000);
Thread.Sleep(5000);
```

**Action**: Flag immediately and suggest web-first assertion or wait helper.

### Rule 2: Use Expect for UI State
**For any UI state check, use `Expect`, not query + `Assert`:**

```csharp
// ❌ WRONG - Flag this pattern
var isVisible = await page.Locator(".element").IsVisibleAsync();
Assert.IsTrue(isVisible);

var text = await page.Locator(".element").TextContentAsync();
Assert.AreEqual("Expected", text);

var count = await page.Locator(".item").CountAsync();
Assert.AreEqual(5, count);

// ✅ CORRECT - Suggest this instead
await Expect(page.Locator(".element")).ToBeVisibleAsync();
await Expect(page.Locator(".element")).ToHaveTextAsync("Expected");
await Expect(page.Locator(".item")).ToHaveCountAsync(5);
```

**Action**: Detect query method + Assert pattern and suggest Expect assertion.

### Rule 3: NO networkidle for SPAs
**Detect and flag unreliable wait strategies:**

```csharp
// ❌ FORBIDDEN for SPAs
await page.GotoAsync("/app", new() { WaitUntil = WaitUntilState.NetworkIdle });

// ✅ CORRECT - Suggest this
await page.GotoAsync("/app");
await Expect(page.Locator(".app-loaded-indicator")).ToBeVisibleAsync();
```

**Action**: Flag `WaitUntilState.NetworkIdle` and suggest waiting for visible element.

### Rule 4: NO Redundant Waits Before Actions
**Actions already auto-wait, don't add redundant waits:**

```csharp
// ❌ REDUNDANT - Flag this
await page.Locator(".button").WaitForAsync();
await page.Locator(".button").ClickAsync();

// ✅ CORRECT - Suggest this
await page.Locator(".button").ClickAsync();
```

**Action**: Detect `WaitForAsync()` immediately before action method.

### Rule 5: Correct API Wait Order
**Detect race conditions in API waiting:**

```csharp
// ❌ RACE CONDITION - Flag this
await page.Locator(".load").ClickAsync();
await page.WaitForResponseAsync(r => r.Url.Contains("/api/data"));

// ❌ ALSO WRONG - Flag this
await page.WaitForResponseAsync(r => r.Url.Contains("/api/data"));
await page.Locator(".load").ClickAsync();

// ✅ CORRECT - Suggest this
var responsePromise = page.WaitForResponseAsync(r => r.Url.Contains("/api/data"));
await page.Locator(".load").ClickAsync();
await responsePromise;

// ✅ OR use helper
var response = await page.WaitForApiResponseAsync(
    "/api/data",
    async () => await page.Locator(".load").ClickAsync()
);
```

**Action**: Detect incorrect API wait patterns and suggest correct order or helper.

### Rule 6: NO Force Actions
**Force actions skip actionability checks and hide real issues:**

```csharp
// ❌ FORBIDDEN - Flag this
await page.Locator(".button").ClickAsync(new() { Force = true });
await page.Locator(".input").FillAsync("text", new() { Force = true });

// ✅ CORRECT - Suggest fixing the test flow
await page.Locator(".overlay").Locator(".close").ClickAsync();  // Close overlay first
await page.Locator(".button").ClickAsync();  // Now button is accessible
```

**Action**: Flag `Force = true` and suggest fixing test flow instead.

### Rule 7: Use Assert for Non-UI Data
**Don't use Expect for non-UI data:**

```csharp
// ❌ WRONG - Flag this (if it were possible)
var response = await apiClient.GetUserAsync(123);
await Expect(response.Name).ToBe("John");  // Expect is for UI only

// ✅ CORRECT - Suggest this
var response = await apiClient.GetUserAsync(123);
Assert.AreEqual("John", response.Name);
```

**Action**: Detect Expect used on non-locator/non-page objects.

## Detection Patterns

### Pattern 1: Query Method + Assert
```csharp
// Detect this anti-pattern
var {variable} = await {locator}.{QueryMethod}Async();
Assert.{AssertMethod}({variable});

// Suggest
await Expect({locator}).{ExpectMethod}Async();
```

**Query methods to detect:**
- `IsVisibleAsync()`
- `IsHiddenAsync()`
- `IsEnabledAsync()`
- `IsDisabledAsync()`
- `IsCheckedAsync()`
- `TextContentAsync()`
- `InnerTextAsync()`
- `InnerHTMLAsync()`
- `InputValueAsync()`
- `GetAttributeAsync()`
- `CountAsync()`

### Pattern 2: Hardcoded Timeout
```csharp
// Detect these exact patterns
WaitForTimeoutAsync(
Task.Delay(
Thread.Sleep(
```

**Action**: Immediate flag with severity CRITICAL.

### Pattern 3: Redundant Wait
```csharp
// Detect this sequence
await {locator}.WaitForAsync(
await {locator}.{ActionMethod}Async(

// Where ActionMethod is: Click, Fill, Check, Hover, etc.
```

### Pattern 4: NetworkIdle Usage
```csharp
// Detect this pattern
WaitUntil = WaitUntilState.NetworkIdle
WaitUntilState.NetworkIdle
```

**Action**: Flag and suggest waiting for visible element instead.

### Pattern 5: Force Option
```csharp
// Detect this pattern
Force = true
new() { Force = true }
```

**Action**: Flag and suggest fixing test flow.

## Enforcement Levels

### CRITICAL (Block PR/Commit)
- Hardcoded waits (`WaitForTimeoutAsync`, `Task.Delay`, `Thread.Sleep`)
- Force actions (`Force = true`)

### HIGH (Require Justification)
- Query method + Assert pattern
- NetworkIdle usage
- Race conditions in API waits

### MEDIUM (Warning)
- Redundant waits before actions
- Missing ConfigureAwait(false) in library code

### LOW (Suggestion)
- Could use wait helper instead of manual pattern
- Could simplify wait logic

## Auto-Fix Suggestions

### Fix 1: Query + Assert → Expect
```csharp
// Before
var isVisible = await page.Locator(".element").IsVisibleAsync();
Assert.IsTrue(isVisible);

// After (auto-suggest)
await Expect(page.Locator(".element")).ToBeVisibleAsync();
```

### Fix 2: Remove Hardcoded Wait
```csharp
// Before
await page.Locator(".submit").ClickAsync();
await page.WaitForTimeoutAsync(2000);
await Expect(page.Locator(".success")).ToBeVisibleAsync();

// After (auto-suggest)
await page.Locator(".submit").ClickAsync();
await Expect(page.Locator(".success")).ToBeVisibleAsync();
```

### Fix 3: Fix API Wait Order
```csharp
// Before
await page.Locator(".load").ClickAsync();
await page.WaitForResponseAsync(r => r.Url.Contains("/api/data"));

// After (auto-suggest)
var responsePromise = page.WaitForResponseAsync(r => r.Url.Contains("/api/data"));
await page.Locator(".load").ClickAsync();
await responsePromise;
```

### Fix 4: Remove Redundant Wait
```csharp
// Before
await page.Locator(".button").WaitForAsync();
await page.Locator(".button").ClickAsync();

// After (auto-suggest)
await page.Locator(".button").ClickAsync();
```

### Fix 5: Replace NetworkIdle
```csharp
// Before
await page.GotoAsync("/dashboard", new() { WaitUntil = WaitUntilState.NetworkIdle });

// After (auto-suggest)
await page.GotoAsync("/dashboard");
await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" })).ToBeVisibleAsync();
```

## Code Review Checklist

When reviewing test code, check for:

- [ ] No `WaitForTimeoutAsync`, `Task.Delay`, or `Thread.Sleep`
- [ ] No `Force = true` in actions
- [ ] No `WaitUntilState.NetworkIdle` for SPAs
- [ ] UI state checks use `Expect`, not query + `Assert`
- [ ] API waits set up listener before action
- [ ] No redundant waits before actions
- [ ] Non-UI data uses `Assert`, not `Expect`
- [ ] All waits have clear purpose and justification

## When to Override Rules

### Rare Valid Cases for Hardcoded Waits
```csharp
// ✅ ACCEPTABLE: Testing animation duration
await page.Locator(".animate").ClickAsync();
await page.WaitForTimeoutAsync(500);  // Animation is exactly 500ms
// But add comment explaining why!

// ✅ ACCEPTABLE: Debounce testing
await page.Locator(".search").FillAsync("query");
await page.WaitForTimeoutAsync(300);  // Testing 300ms debounce
// But add comment explaining why!
```

**Requirement**: Must have comment explaining why hardcoded wait is necessary.

### Valid Cases for Force
```csharp
// ✅ ACCEPTABLE: Testing drag-and-drop with overlapping elements
await page.Locator(".draggable").DragToAsync(
    page.Locator(".drop-zone"),
    new() { Force = true }  // Elements intentionally overlap
);
// But add comment explaining why!
```

**Requirement**: Must have comment explaining why force is necessary.

## Integration with Development Workflow

### Pre-Commit Hook
Run wait strategy audit on changed test files:
```bash
# Scan for wait anti-patterns
kiro audit --wait-strategy tests/**/*.cs
```

### Pull Request Check
Automated comment on PR with wait strategy violations:
```
⚠️ Wait Strategy Issues Found:

tests/LoginTests.cs:45
  ❌ CRITICAL: Hardcoded wait detected
  await page.WaitForTimeoutAsync(5000);
  
  Suggestion: Use web-first assertion instead
  await Expect(page.Locator(".success")).ToBeVisibleAsync();

tests/DashboardTests.cs:78
  ⚠️ HIGH: Query + Assert pattern detected
  var text = await page.Locator(".status").TextContentAsync();
  Assert.AreEqual("Ready", text);
  
  Suggestion: Use Expect assertion
  await Expect(page.Locator(".status")).ToHaveTextAsync("Ready");
```

### IDE Integration
Real-time feedback while writing tests:
- Squiggly underline on violations
- Quick fix suggestions
- Hover tooltips with explanations

## Summary

These rules are **automatically enforced** through:
1. **Steering file** (this file) - Guides Kiro during development
2. **Audit hooks** - Scans code on save
3. **Code review** - Automated PR comments
4. **Pre-commit** - Blocks commits with critical violations

**Goal**: Make it impossible to write tests with wait anti-patterns.
