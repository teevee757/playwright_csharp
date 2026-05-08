# Kiro Steering Files

This directory contains Kiro steering files that provide guidance and best practices for the framework.

## Available Steering Files

### General Guidelines (Auto-Included)
- `csharp-best-practices.md` - C# 13 and .NET 9 best practices
- `playwright-patterns.md` - Playwright-specific patterns and anti-patterns
- `page-object-model.md` - Page Object Model implementation guide
- `bdd-guidelines.md` - BDD and Gherkin best practices
- `wait-strategy-enforcement.md` - Playwright wait strategy rules (auto-enforced)
- `module-structure-standards.md` - Module organization and constants standards

### Code Quality Audits (Manual - Use Context Keys)
- `playwright-audit.md` - Comprehensive Playwright framework audit checklist (Use: `#playwright-audit`)
- `csharp-dotnet-audit.md` - C# 13 & .NET 9 best practices audit (Use: `#csharp-audit`)
- `oop-principles-audit.md` - Object-oriented design principles audit (Use: `#oop-audit`)

## Pain Points Documentation

### Comprehensive Guides
- `../PLAYWRIGHT-PAIN-POINTS.md` - 12 major Playwright pain points and solutions
- `../CSHARP-DOTNET-PAIN-POINTS.md` - 12 major C# & .NET pain points and solutions

### Quick References
- `../CSHARP-ANTI-PATTERNS-QUICK-REF.md` - 27 common C# anti-patterns with fixes
- `../WAIT-STRATEGY-SUMMARY.md` - Playwright wait strategies quick reference

## Using Audit Steering Files

Audit files are **manual inclusion** - activate them using context keys in your Kiro chat:

### Single Audit
```
#playwright-audit
Review the LoginPage.cs for Playwright best practices violations.
```

### Multiple Audits
```
#playwright-audit #csharp-audit #oop-audit
Audit BrowserFactory.cs against all standards.
```

### Full Stack Audit
```
#full-audit
Perform comprehensive code quality review of the entire framework.
```

## Audit Philosophy

These audits adopt a **devil's advocate** approach:
- Challenge every design decision
- Enforce industry standards rigorously
- Treat code quality as non-negotiable
- Identify violations at all severity levels
- Provide specific, actionable fixes

The goal is **excellence**, not just "good enough".

## See Also

- `.kiro/skills/code-quality-audit.md` - Detailed audit skill documentation
