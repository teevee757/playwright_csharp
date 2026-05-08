# Constants Organization Guide

## Principle: Module Ownership

**Each module owns its constants.** Constants should live in the module that uses them, not centralized in Core unless they're truly global.

## Current Organization

### Core Module (`PlaywrightTestFramework.Core`)

**GlobalConstants.cs** - Only truly cross-cutting constants:
- `Timeouts` - Default, short, long, navigation timeouts (used by all modules)
- `Viewport` - Default dimensions and ranges (used by browser and UI modules)
- `Localization` - Default locale and timezone (used across modules)
- `ConfigSections` - Configuration section names (used by all modules)
- `EnvironmentVariables` - Env var names (used across modules)
- `Paths` - Common paths like screenshots, videos, traces (used by all modules)
- `Retry` - Retry logic constants (used across modules)

**BrowserConstants.cs** - Browser-specific constants (Browser is part of Core):
- `Defaults` - Browser type, headless mode, slow motion
- `Types` - Chromium, Firefox, Webkit
- `MobileDevices` - iPhone 13, Pixel 5, iPad Pro, etc.
- `LaunchArgs` - Browser launch arguments
- `ContextOptions` - Browser context settings
- `Video` - Video recording settings
- `Tracing` - Trace capture settings

### Api Module (`PlaywrightTestFramework.Api`)

**ApiConstants.cs** - API testing-specific constants:
- `HttpMethods` - GET, POST, PUT, DELETE, etc.
- `Headers` - Content-Type, Authorization, API-Key, etc.
- `ContentTypes` - JSON, XML, form data
- `StatusCodes` - 200, 201, 400, 404, 500, etc.
- `Endpoints` - /health, /version, /auth, /token
- `Timeouts` - API-specific timeout values

### Test Modules (Future)

**Test constants should be in test modules**, not in Core:
- `PlaywrightTestFramework.Tests.Unit` → UnitTestConstants.cs
- `PlaywrightTestFramework.Tests.Integration` → IntegrationTestConstants.cs
- `PlaywrightTestFramework.Tests.BDD` → BddTestConstants.cs

Each would contain:
- Test categories (Smoke, Regression, etc.)
- Test priorities
- Test data generation settings
- Screenshot settings
- Assertion messages
- Wait strategies

## Decision Tree: Where Should My Constant Go?

```
Is this constant used by multiple modules?
├─ YES → Is it a core framework concern?
│   ├─ YES → GlobalConstants.cs in Core
│   └─ NO → Consider if it should be in a shared module
└─ NO → Is it specific to one module?
    └─ YES → {ModuleName}Constants.cs in that module
```

### Examples

**Timeout for API requests:**
- Used only by Api module → `ApiConstants.Timeouts.DefaultRequestMs`

**Default viewport size:**
- Used by Browser, PageObjects, Tests → `GlobalConstants.Viewport.DefaultWidth`

**HTTP status codes:**
- Used only by Api module → `ApiConstants.StatusCodes.Ok`

**Test categories:**
- Used only by test modules → `TestConstants.Categories.Smoke` (in test module)

**Mobile device names:**
- Used by Browser module → `BrowserConstants.MobileDevices.IPhone13`

**Configuration section names:**
- Used across all modules → `GlobalConstants.ConfigSections.Browser`

## Anti-Patterns to Avoid

### ❌ Don't Put Everything in GlobalConstants

```csharp
// BAD - API-specific constant in GlobalConstants
public static class GlobalConstants
{
    public const string JsonContentType = "application/json";  // Should be in ApiConstants
}
```

### ❌ Don't Duplicate Constants Across Modules

```csharp
// BAD - Same constant in multiple modules
// In ApiConstants:
public const int DefaultTimeout = 30000;

// In BrowserConstants:
public const int DefaultTimeout = 30000;

// GOOD - Use GlobalConstants for shared values
public const int DefaultTimeout = GlobalConstants.Timeouts.DefaultMs;
```

### ❌ Don't Put Module Constants in Core

```csharp
// BAD - Test-specific constants in Core
namespace PlaywrightTestFramework.Core.Constants;
public static class TestConstants { }  // Should be in test module

// GOOD - Test constants in test module
namespace PlaywrightTestFramework.Tests.Unit.Constants;
public static class UnitTestConstants { }
```

## Best Practices

### ✅ Module-Specific Namespace

Each module's constants use the module's namespace:

```csharp
// Core module
namespace PlaywrightTestFramework.Core.Constants;
public static class GlobalConstants { }
public static class BrowserConstants { }

// Api module
namespace PlaywrightTestFramework.Api.Constants;
public static class ApiConstants { }

// PageObjects module
namespace PlaywrightTestFramework.PageObjects.Constants;
public static class PageObjectConstants { }
```

### ✅ Reference Global When Appropriate

Module constants can reference global constants:

```csharp
namespace PlaywrightTestFramework.Api.Constants;

public static class ApiConstants
{
    public static class Timeouts
    {
        // API-specific timeout that references global default
        public const int DefaultRequestMs = GlobalConstants.Timeouts.DefaultMs;
        
        // API-specific timeout that differs from global
        public const int LongRequestMs = 60_000;
    }
}
```

### ✅ Include Module Constants in GlobalUsings

```csharp
// In PlaywrightTestFramework.Api/GlobalUsings.cs
global using PlaywrightTestFramework.Api.Constants;      // Own constants
global using PlaywrightTestFramework.Core.Constants;     // Global constants
```

## Migration Guide

If you find constants in the wrong place:

### Step 1: Identify the Module
Determine which module actually uses the constant.

### Step 2: Move the Constant
Create or update `{ModuleName}Constants.cs` in the appropriate module.

### Step 3: Update References
Update all code that references the constant to use the new location.

### Step 4: Update GlobalUsings
Ensure the module's `GlobalUsings.cs` includes its own constants namespace.

### Step 5: Delete Old Constant
Remove the constant from its old location.

## Summary

| Constant Type | Location | Example |
|---------------|----------|---------|
| Cross-module, framework-wide | `GlobalConstants.cs` in Core | Timeouts, Viewport, Paths |
| Browser-specific | `BrowserConstants.cs` in Core | Mobile devices, launch args |
| API-specific | `ApiConstants.cs` in Api | HTTP methods, status codes |
| PageObject-specific | `PageObjectConstants.cs` in PageObjects | Locator strategies, selectors |
| Test-specific | `TestConstants.cs` in test modules | Categories, priorities |

**Remember**: If only one module uses it, it belongs in that module, not in Core!
