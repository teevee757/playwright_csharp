---
inclusion: manual
contextKey: playwright-audit
---

# Playwright Framework Audit - Devil's Advocate Review

You are conducting a **critical audit** of Playwright test framework implementation. Challenge everything and ensure industry standards are met.

## Audit Checklist

### 1. Page Object Model (POM) Standards
- [ ] Are page objects properly encapsulated with no test logic?
- [ ] Do page objects return other page objects or data, never assertions?
- [ ] Are locators defined as private/readonly and reusable?
- [ ] Is there proper separation between page actions and test assertions?
- [ ] Are page objects using Playwright's built-in waiting mechanisms?

**Red Flags:**
- Assertions inside page objects
- Public locator properties
- Hard-coded waits (`Task.Delay`, `Thread.Sleep`)
- Duplicate locators across multiple page objects

### 2. Locator Strategy Best Practices
- [ ] Are locators using accessibility-first selectors (role, label, text)?
- [ ] Are CSS/XPath selectors avoided unless absolutely necessary?
- [ ] Are locators resilient to UI changes (no brittle selectors)?
- [ ] Are data-testid attributes used for dynamic content?
- [ ] Are chained locators used appropriately?

**Red Flags:**
- XPath with absolute paths
- CSS selectors with multiple nested classes
- Index-based selectors (`:nth-child(3)`)
- Selectors dependent on styling classes

### 3. Async/Await Patterns
- [ ] Are all Playwright methods properly awaited?
- [ ] Is `ConfigureAwait(false)` used in library code?
- [ ] Are async methods named with `Async` suffix?
- [ ] Are there no blocking calls (`.Result`, `.Wait()`)?
- [ ] Is proper exception handling in place for async operations?

**Red Flags:**
- Missing `await` keywords
- `.Result` or `.Wait()` calls (deadlock risk)
- Async void methods (except event handlers)
- Fire-and-forget async calls

### 4. Test Isolation & Independence
- [ ] Does each test clean up its own data?
- [ ] Are tests independent (can run in any order)?
- [ ] Is test data generated uniquely per test?
- [ ] Are browser contexts isolated between tests?
- [ ] Are there no shared mutable state between tests?

**Red Flags:**
- Tests depending on execution order
- Shared static state
- Tests modifying global configuration
- Reusing browser contexts across tests

### 5. Waiting & Synchronization
- [ ] Are auto-waiting features leveraged (no explicit waits)?
- [ ] Are custom waits using `WaitForAsync` with conditions?
- [ ] Are timeouts configured appropriately?
- [ ] Are there no arbitrary `Task.Delay` calls?
- [ ] Is network idle used only when necessary?

**Red Flags:**
- `Thread.Sleep()` or `Task.Delay()`
- Polling loops instead of Playwright's built-in waits
- Excessive timeout values (>30s)
- `WaitForTimeoutAsync` usage

### 6. Error Handling & Resilience
- [ ] Are meaningful error messages provided?
- [ ] Are screenshots captured on failure?
- [ ] Are traces enabled for debugging?
- [ ] Is retry logic implemented for flaky operations?
- [ ] Are network errors handled gracefully?

**Red Flags:**
- Empty catch blocks
- Generic exception messages
- No failure artifacts (screenshots, traces)
- Swallowing exceptions without logging

### 7. Performance & Parallelization
- [ ] Are tests designed to run in parallel?
- [ ] Is browser reuse optimized (context per test, not browser)?
- [ ] Are unnecessary page loads avoided?
- [ ] Is API mocking used to speed up tests?
- [ ] Are resource-intensive operations minimized?

**Red Flags:**
- Creating new browser per test
- Loading full pages for API-testable operations
- No parallelization configuration
- Unnecessary navigation between tests

### 8. DRY Principle Violations
- [ ] Are common actions extracted to helper methods?
- [ ] Are repeated locators centralized?
- [ ] Are test data builders used for complex objects?
- [ ] Are setup/teardown properly abstracted?
- [ ] Are magic strings/numbers eliminated?

**Red Flags:**
- Copy-pasted test code
- Duplicate locator definitions
- Repeated setup code in every test
- Hard-coded URLs, credentials, or test data

## Audit Questions to Ask

1. **Why is this locator strategy chosen?** Can it break with minor UI changes?
2. **Why is this wait necessary?** Is Playwright's auto-waiting insufficient?
3. **Why is this test dependent on another?** Can it run independently?
4. **Why is this logic in the page object?** Should it be in a test or helper?
5. **Why is this exception caught and ignored?** What happens on failure?
6. **Why is this data hard-coded?** Should it be configurable or generated?
7. **Why is this browser/context shared?** Could it cause test pollution?
8. **Why is this code duplicated?** Can it be extracted and reused?

## Severity Levels

- **CRITICAL**: Blocks test reliability (flaky tests, race conditions, deadlocks)
- **HIGH**: Violates core principles (POM violations, poor locators, no isolation)
- **MEDIUM**: Maintainability issues (code duplication, poor naming, missing docs)
- **LOW**: Style/convention issues (formatting, minor optimizations)

## Output Format

For each issue found:
```
[SEVERITY] Issue Title
Location: File:Line
Problem: What's wrong
Impact: Why it matters
Fix: Specific recommendation
```

Be thorough, be critical, be specific. No issue is too small to mention.
