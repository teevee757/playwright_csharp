# Code Quality Audit Skill

## Purpose
Perform comprehensive code quality audits on the Playwright test framework, enforcing industry standards, best practices, and design principles.

## Audit Types

### 1. Playwright Framework Audit
**Trigger**: `#playwright-audit`
**Focus**: Playwright-specific patterns, anti-patterns, and test framework best practices

**Scope**:
- Page Object Model implementation
- Locator strategies
- Async/await patterns
- Test isolation and independence
- Waiting and synchronization
- Error handling
- Performance and parallelization
- DRY principle violations

**Command**:
```
Conduct a thorough Playwright framework audit using #playwright-audit guidelines.

Scan these areas:
- src/PlaywrightTestFramework.PageObjects/
- tests/PlaywrightTestFramework.Tests.*/
- src/PlaywrightTestFramework.Core/Browser/

For each file, identify:
1. POM violations
2. Poor locator strategies
3. Async/await issues
4. Test isolation problems
5. Unnecessary waits
6. Missing error handling
7. Performance bottlenecks
8. Code duplication

Be critical. Challenge every decision. Report all issues with severity levels.
```

### 2. C# & .NET Best Practices Audit
**Trigger**: `#csharp-audit`
**Focus**: Modern C# 13 and .NET 9 standards, async patterns, and code quality

**Scope**:
- Modern C# 13 feature usage
- Nullable reference types
- Async/await best practices
- Dependency injection
- SOLID principles
- Exception handling
- Performance and memory
- Code maintainability

**Command**:
```
Conduct a thorough C# and .NET audit using #csharp-audit guidelines.

Scan the entire src/ directory:
- Check for C# 13 feature adoption
- Verify nullable reference type usage
- Audit async/await patterns
- Review dependency injection
- Validate SOLID principles
- Examine exception handling
- Identify performance issues
- Check code quality metrics

Report violations with specific code examples and fixes.
```

### 3. Object-Oriented Design Audit
**Trigger**: `#oop-audit`
**Focus**: OOP principles, design patterns, and architectural quality

**Scope**:
- Encapsulation
- Abstraction
- Inheritance vs composition
- Polymorphism
- Interface design
- Design patterns
- Law of Demeter
- Tell, don't ask principle

**Command**:
```
Conduct a rigorous OOP design audit using #oop-audit guidelines.

Scan all source code:
- Verify encapsulation (no public fields, proper properties)
- Check abstraction layers
- Identify inheritance misuse
- Find type-checking that should be polymorphism
- Review interface design
- Validate design pattern usage
- Check Law of Demeter violations
- Find anemic domain models

Be uncompromising. OOP principles are non-negotiable.
```

### 4. Full Stack Audit
**Trigger**: `#full-audit`
**Focus**: All three audits combined for comprehensive review

**Command**:
```
Conduct a FULL STACK audit combining #playwright-audit, #csharp-audit, and #oop-audit.

Perform all three audits sequentially:
1. Playwright framework audit
2. C# & .NET best practices audit
3. OOP principles audit

Provide a consolidated report with:
- Total issues by severity (Critical, High, Medium, Low)
- Top 10 most critical issues to fix immediately
- Quick wins (easy fixes with high impact)
- Technical debt assessment
- Refactoring recommendations

This is a comprehensive code review. Leave no stone unturned.
```

## Usage Examples

### Quick Playwright Check
```
#playwright-audit

Review the LoginPage.cs page object and LoginTests.cs for Playwright best practices.
```

### C# Standards Review
```
#csharp-audit

Audit the BrowserFactory.cs and Configuration classes for C# 13 and .NET 9 compliance.
```

### OOP Design Review
```
#oop-audit

Review the Core module for OOP principle violations, focusing on encapsulation and abstraction.
```

### Pre-Commit Full Audit
```
#full-audit

Perform a complete code quality audit before merging this feature branch.
```

### Targeted File Audit
```
#playwright-audit #csharp-audit #oop-audit

Audit src/PlaywrightTestFramework.Core/Browser/BrowserFactory.cs against all standards.
```

## Audit Output Format

Each audit should produce:

```markdown
# [Audit Type] Report
Generated: [Date/Time]
Scope: [Files/Directories Audited]

## Summary
- Total Issues: X
- Critical: X
- High: X
- Medium: X
- Low: X

## Critical Issues
[CRITICAL] Issue Title
Location: File.cs:Line
Problem: Description
Impact: Why this matters
Fix: Specific recommendation

## High Priority Issues
[HIGH] Issue Title
...

## Medium Priority Issues
[MEDIUM] Issue Title
...

## Low Priority Issues
[LOW] Issue Title
...

## Recommendations
1. Immediate actions (Critical/High)
2. Short-term improvements (Medium)
3. Long-term refactoring (Low)

## Positive Findings
- What's done well
- Good patterns to replicate
```

## Integration with Development Workflow

### Pre-Commit Hook
Run targeted audits on changed files before commit.

### Pull Request Review
Run full audit on PR branches before merge.

### Continuous Improvement
Schedule weekly audits to track technical debt trends.

### Onboarding
Use audits to teach new team members about standards.

## Notes

- Audits are **critical reviews**, not suggestions
- Every violation should be justified or fixed
- Standards are enforced, not negotiated
- Use audits to maintain code quality over time
- Combine with automated linting and static analysis

## Devil's Advocate Mode

When conducting audits, adopt a **devil's advocate** mindset:
- Question every design decision
- Challenge assumptions
- Demand justification for deviations
- Assume nothing is too small to matter
- Treat warnings as errors
- Enforce zero-tolerance for anti-patterns

The goal is **excellence**, not just "good enough".
