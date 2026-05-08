# Code Quality Audit - Quick Start Guide

## What You Have

Three comprehensive audit systems that act as your code quality gatekeepers:

1. **Playwright Framework Audit** - Ensures test framework excellence
2. **C# & .NET Best Practices Audit** - Enforces modern C# 13 and .NET 9 standards
3. **OOP Principles Audit** - Validates object-oriented design quality

## How to Use

### Quick Audits

**Audit a specific file for Playwright issues:**
```
#playwright-audit
Review tests/PlaywrightTestFramework.Tests.Integration/LoginTests.cs
```

**Check C# standards in a module:**
```
#csharp-audit
Audit src/PlaywrightTestFramework.Core/ for C# 13 and .NET 9 compliance
```

**Validate OOP design:**
```
#oop-audit
Review src/PlaywrightTestFramework.Core/Browser/BrowserFactory.cs for OOP violations
```

### Combined Audits

**All three audits on one file:**
```
#playwright-audit #csharp-audit #oop-audit
Comprehensive audit of src/PlaywrightTestFramework.PageObjects/LoginPage.cs
```

**Full codebase audit:**
```
#full-audit
Perform complete code quality review of the entire framework
```

### Targeted Audits

**Focus on specific concerns:**
```
#playwright-audit
Check all page objects for:
- POM violations
- Poor locator strategies
- Missing async/await
```

```
#csharp-audit
Review all services for:
- Dependency injection issues
- SOLID principle violations
- Missing nullable annotations
```

```
#oop-audit
Audit domain models for:
- Encapsulation problems
- Anemic domain models
- Law of Demeter violations
```

## What Gets Checked

### Playwright Audit
✓ Page Object Model compliance
✓ Locator strategies (accessibility-first)
✓ Async/await patterns
✓ Test isolation
✓ Waiting mechanisms
✓ Error handling
✓ Performance & parallelization
✓ DRY principle

### C# & .NET Audit
✓ C# 13 modern features
✓ Nullable reference types
✓ Async/await best practices
✓ Dependency injection
✓ SOLID principles
✓ Exception handling
✓ Performance & memory
✓ Code maintainability

### OOP Audit
✓ Encapsulation
✓ Abstraction
✓ Inheritance vs composition
✓ Polymorphism
✓ Interface design
✓ Design patterns
✓ Law of Demeter
✓ Tell, don't ask

## Severity Levels

- **CRITICAL** - Must fix immediately (blocks reliability, security issues)
- **HIGH** - Fix soon (principle violations, poor patterns)
- **MEDIUM** - Plan to fix (maintainability, code smells)
- **LOW** - Nice to have (style, minor optimizations)

## Example Workflow

### Before Committing
```
#playwright-audit #csharp-audit
Audit my changes in src/PlaywrightTestFramework.Core/Browser/
```

### Before Pull Request
```
#full-audit
Complete code quality review of feature/new-authentication branch
```

### Regular Maintenance
```
#full-audit
Weekly audit - identify technical debt and prioritize fixes
```

### Learning & Onboarding
```
#oop-audit
Review my UserService.cs implementation - teach me OOP best practices
```

## Tips

1. **Start Small** - Audit one file at a time when learning
2. **Be Specific** - Tell Kiro exactly what to focus on
3. **Iterate** - Fix issues, then re-audit to verify
4. **Learn** - Ask "why" for each violation to understand principles
5. **Automate** - Integrate audits into your development workflow

## Devil's Advocate Mode

These audits are **critical reviews**, not gentle suggestions:
- Every violation is reported
- Standards are enforced rigorously
- Deviations require justification
- "Good enough" is not acceptable
- Excellence is the only standard

## Getting Help

**Understand a violation:**
```
#csharp-audit
Why is using .Result on async methods a problem? Show me the correct pattern.
```

**Learn a principle:**
```
#oop-audit
Explain the Law of Demeter with examples from my codebase.
```

**Compare approaches:**
```
#playwright-audit
Compare my locator strategy vs. best practices. What should I change?
```

## Files Location

- Audit steering files: `.kiro/steering/*-audit.md`
- Audit skill documentation: `.kiro/skills/code-quality-audit.md`
- This guide: `.kiro/AUDIT-QUICK-START.md`

## Next Steps

1. Try a simple audit: `#playwright-audit Review one page object file`
2. Fix reported issues
3. Re-audit to verify fixes
4. Expand to full module audits
5. Integrate into your regular workflow

Remember: These audits are your code quality guardians. Use them often!
