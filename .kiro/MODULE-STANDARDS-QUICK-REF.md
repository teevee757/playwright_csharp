# Module Standards - Quick Reference

## 🎯 Core Principle
**NO HARDCODED VALUES** - Everything must be a constant!

## 📋 Required Files for Every Module

```
src/PlaywrightTestFramework.{ModuleName}/
├── Constants/
│   └── {ModuleName}Constants.cs    ✓ Module-specific constants
├── GlobalUsings.cs                  ✓ Global using directives
├── README.md                        ✓ Module documentation
└── {ModuleName}.csproj              ✓ Project file
```

Plus in Core module:
```
src/PlaywrightTestFramework.Core/Configuration/
└── {ModuleName}Options.cs           ✓ Configuration options
```

## 🤖 Automatic Hooks

| Hook | Trigger | Action |
|------|---------|--------|
| **New Module Scaffold** | Create `.csproj` | Auto-scaffold required files |
| **Constants Audit** | Save `.cs` file | Check for hardcoded values |
| **Structure Validator** | Manual button | Validate module compliance |

## 🚀 Quick Commands

### Create New Module
```
Create a new module PlaywrightTestFramework.{Name} following module-structure-standards.md
```

### Audit for Hardcoded Values
```
Audit src/PlaywrightTestFramework.{Name} for hardcoded values
```

### Validate Module Structure
Click: **🔍 Validate Module Structure** button

### Migrate Hardcoded Values
```
Migrate hardcoded values in {FilePath} to constants
```

## 📝 Constants Template

```csharp
// {ModuleName}Constants.cs

namespace PlaywrightTestFramework.Core.Constants;

/// <summary>
/// Constants specific to {module description}.
/// </summary>
public static class {ModuleName}Constants
{
    /// <summary>
    /// {Category description}.
    /// </summary>
    public static class {Category}
    {
        /// <summary>
        /// {Constant description}.
        /// </summary>
        public const string {Name} = "{value}";
    }
}
```

## 🎨 GlobalUsings.cs Template

```csharp
// Global using directives for PlaywrightTestFramework.{ModuleName}

global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.Logging;
global using Microsoft.Playwright;
global using PlaywrightTestFramework.Core.Constants;
global using System.ComponentModel.DataAnnotations;
```

## ⚙️ Configuration Options Template

```csharp
// {ModuleName}Options.cs

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Configuration options for {module description}.
/// </summary>
public record {ModuleName}Options
{
    /// <summary>
    /// Gets or initializes {property description}.
    /// </summary>
    [Required]
    public string Property { get; init; } = {ModuleName}Constants.Category.Default;
}
```

## ✅ Checklist for New Module

- [ ] Module-specific constants file created
- [ ] GlobalUsings.cs with common namespaces
- [ ] Configuration options class (if needed)
- [ ] README.md with purpose and examples
- [ ] .csproj references Core module
- [ ] No hardcoded values in code
- [ ] All constants have XML documentation
- [ ] Configuration section in GlobalConstants.ConfigSections
- [ ] Module added to solution file

## 🚫 Anti-Patterns

| ❌ Bad | ✅ Good |
|--------|---------|
| `var timeout = 30000;` | `var timeout = GlobalConstants.Timeouts.DefaultMs;` |
| `if (status == "success")` | `if (status == ApiConstants.Status.Success)` |
| `var url = "https://api.com";` | `var url = ApiConstants.BaseUrl;` |
| `Thread.Sleep(5000);` | `Thread.Sleep(GlobalConstants.Timeouts.ShortMs);` |

## 🎯 When to Use Which Constants

### GlobalConstants
- Used across multiple modules
- Framework-wide defaults
- Common timeouts, viewports
- Environment variables
- Standard paths

### {ModuleName}Constants
- Module-specific values
- Feature-specific defaults
- Module endpoints/routes
- Module error messages
- Module-specific timeouts

## 📚 Documentation

- **Full Standards**: `.kiro/steering/module-structure-standards.md`
- **Skills Guide**: `.kiro/skills/module-management.md`
- **Hooks Config**: `.kiro/hooks/*.json`

## 🔍 Validation

Run validation anytime:
```
Validate all modules against module-structure-standards.md
```

Or click: **🔍 Validate Module Structure**

## 💡 Tips

1. **Constants first** - Define before using
2. **Check existing** - Search GlobalConstants first
3. **Group logically** - Use nested classes
4. **Document everything** - XML comments required
5. **Descriptive names** - No `Value1`, `Option2`

## 🆘 Need Help?

```
Explain module structure standards for {specific topic}
```

```
Show me examples of {ModuleName}Constants from existing modules
```

```
Why is my module validation failing?
```

---

**Remember**: If you're typing a literal value, it should probably be a constant!
