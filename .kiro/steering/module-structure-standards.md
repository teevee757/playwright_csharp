---
inclusion: always
---

# Module Structure Standards

When creating or modifying modules in the PlaywrightTestFramework, follow these mandatory standards.

## Required Components for Every Module

### 1. Module-Specific Constants File
**Location**: `src/PlaywrightTestFramework.{ModuleName}/Constants/{ModuleName}Constants.cs`

**Purpose**: Centralize all hardcoded values specific to this module.

**Template**:
```csharp
// {ModuleName}Constants.cs - {ModuleName} module-specific constants

namespace PlaywrightTestFramework.Core.Constants;

/// <summary>
/// Constants specific to {module purpose/description}.
/// </summary>
public static class {ModuleName}Constants
{
    /// <summary>
    /// {Category description}.
    /// </summary>
    public static class {CategoryName}
    {
        /// <summary>
        /// {Constant description}.
        /// </summary>
        public const string {ConstantName} = "{value}";
    }
}
```

**Rules**:
- NO hardcoded strings, numbers, or magic values in code
- Group related constants into nested static classes
- Use XML documentation for all constants
- Use descriptive names (not `Value1`, `Option2`)
- Use `const` for compile-time constants, `static readonly` for runtime values

### 2. GlobalUsings.cs
**Location**: `src/PlaywrightTestFramework.{ModuleName}/GlobalUsings.cs`

**Purpose**: Define global using directives for the module.

**Template**:
```csharp
// Global using directives for PlaywrightTestFramework.{ModuleName}

global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.Logging;
global using Microsoft.Playwright;
global using PlaywrightTestFramework.Core.Constants;
global using System.ComponentModel.DataAnnotations;
```

**Rules**:
- Include common namespaces used across the module
- Always include `PlaywrightTestFramework.Core.Constants`
- Keep sorted alphabetically
- Only include namespaces used in 80%+ of files

### 3. Configuration Options Class
**Location**: `src/PlaywrightTestFramework.Core/Configuration/{ModuleName}Options.cs`

**Purpose**: Strongly-typed configuration for the module.

**Template**:
```csharp
// {ModuleName}Options.cs - {ModuleName} configuration options

using System.ComponentModel.DataAnnotations;
using PlaywrightTestFramework.Core.Constants;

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
    public string PropertyName { get; init; } = {ModuleName}Constants.Category.DefaultValue;
    
    // Add validation attributes: [Required], [Range], [RegularExpression]
    // Use constants for default values
    // Use init-only properties for immutability
}
```

**Rules**:
- Use `record` for immutability
- Use `init` properties, not `set`
- Add validation attributes (`[Required]`, `[Range]`, etc.)
- Default values MUST reference constants
- Include XML documentation
- Configuration section name in `GlobalConstants.ConfigSections`

### 4. Module README
**Location**: `src/PlaywrightTestFramework.{ModuleName}/README.md`

**Purpose**: Document module purpose, usage, and examples.

**Template**:
```markdown
# PlaywrightTestFramework.{ModuleName}

## Purpose
{Brief description of what this module does}

## Key Components
- **{ComponentName}**: {Description}
- **{ComponentName}**: {Description}

## Configuration
```json
{
  "{ModuleName}": {
    "Property": "value"
  }
}
```

## Usage Example
```csharp
// Example code showing how to use the module
```

## Constants
Module-specific constants are defined in `Constants/{ModuleName}Constants.cs`.

## Dependencies
- PlaywrightTestFramework.Core
- {Other dependencies}
```

### 5. Module .csproj Structure
**Location**: `src/PlaywrightTestFramework.{ModuleName}/PlaywrightTestFramework.{ModuleName}.csproj`

**Template**:
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>13</LangVersion>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\PlaywrightTestFramework.Core\PlaywrightTestFramework.Core.csproj" />
  </ItemGroup>

</Project>
```

**Rules**:
- Always reference `PlaywrightTestFramework.Core`
- Use centralized package management (no version numbers here)
- Enable nullable reference types
- Use C# 13 language version

## Module Organization Structure

```
src/PlaywrightTestFramework.{ModuleName}/
├── Constants/
│   └── {ModuleName}Constants.cs          # Module-specific constants
├── {FeatureArea1}/
│   ├── {Component1}.cs
│   └── {Component2}.cs
├── {FeatureArea2}/
│   └── {Component3}.cs
├── GlobalUsings.cs                        # Global using directives
├── README.md                              # Module documentation
└── PlaywrightTestFramework.{ModuleName}.csproj
```

## Constants Organization Guidelines

### When to Create Module-Specific Constants
- Values used multiple times within the module
- Configuration defaults
- API endpoints, routes, paths
- Error messages, validation messages
- File names, extensions, patterns
- Timeouts specific to this module
- Feature flags, categories, types

### When to Use Global Constants
- Values shared across multiple modules
- Framework-wide defaults
- Common timeouts, viewport sizes
- Standard HTTP headers, status codes
- Environment variable names
- Common paths (screenshots, reports)

### Constant Naming Conventions
- Use PascalCase for constant names
- Use descriptive names: `DefaultTimeout` not `Timeout1`
- Group related constants in nested classes
- Prefix with context if needed: `ApiTimeout`, `BrowserTimeout`

## Checklist for New Modules

When creating a new module, ensure:

- [ ] Module-specific constants file created
- [ ] GlobalUsings.cs with common namespaces
- [ ] Configuration options class (if needed)
- [ ] README.md with purpose and examples
- [ ] .csproj references Core module
- [ ] No hardcoded values in code
- [ ] All constants have XML documentation
- [ ] Configuration section added to GlobalConstants.ConfigSections
- [ ] Module added to solution file (.sln)
- [ ] Module follows naming convention: `PlaywrightTestFramework.{ModuleName}`

## Anti-Patterns to Avoid

❌ **Hardcoded values in code**
```csharp
// BAD
var timeout = 30000;
var url = "https://api.example.com";
```

✅ **Use constants**
```csharp
// GOOD
var timeout = GlobalConstants.Timeouts.DefaultMs;
var url = ApiConstants.BaseUrl;
```

❌ **Magic strings**
```csharp
// BAD
if (status == "success") { }
```

✅ **Named constants**
```csharp
// GOOD
if (status == ApiConstants.StatusValues.Success) { }
```

❌ **Duplicate constants across modules**
```csharp
// BAD - in multiple files
public const int Timeout = 30000;
```

✅ **Centralized in appropriate location**
```csharp
// GOOD - in GlobalConstants or module constants
GlobalConstants.Timeouts.DefaultMs
```

## Enforcement

These standards are enforced through:
1. **Code reviews** - Check for hardcoded values
2. **Audit hooks** - Automated scanning for violations
3. **Steering rules** - Kiro guidance during development
4. **CI/CD checks** - Static analysis for magic values

## Examples

See existing modules for reference:
- `PlaywrightTestFramework.Core` - Core functionality with GlobalConstants
- `PlaywrightTestFramework.Api` - API testing with ApiConstants
- `PlaywrightTestFramework.PageObjects` - Page objects with UI constants

## Questions?

When in doubt:
1. Check existing modules for patterns
2. Ask: "Will this value be used elsewhere?"
3. Ask: "Could this value change?"
4. If yes to either, make it a constant
5. Use the audit hooks to validate your module structure
