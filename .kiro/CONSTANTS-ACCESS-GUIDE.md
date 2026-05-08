# How Modules Access Constants

## The Two-Step Process

### Step 1: Project Reference (Dependency)
Every non-core module references Core in its `.csproj`:

```xml
<ItemGroup>
  <ProjectReference Include="..\PlaywrightTestFramework.Core\PlaywrightTestFramework.Core.csproj" />
</ItemGroup>
```

**What this does:**
- Compiles Core module first
- Makes all public types from Core available to the module
- Creates a dependency: Module → Core

### Step 2: Global Using (Namespace Import)
Every module includes Core constants in its `GlobalUsings.cs`:

```csharp
global using PlaywrightTestFramework.Core.Constants;  // GlobalConstants, BrowserConstants
global using PlaywrightTestFramework.Api.Constants;   // ApiConstants (own module)
```

**What this does:**
- Automatically imports these namespaces in **every** `.cs` file
- No need to write `using` statements in individual files
- Constants are available directly by name

## Complete Example

### Module Structure
```
PlaywrightTestFramework.Api/
├── PlaywrightTestFramework.Api.csproj    ← References Core
├── GlobalUsings.cs                        ← Imports Core.Constants
├── Constants/
│   └── ApiConstants.cs                    ← Module-specific constants
└── ApiClient.cs                           ← Uses both Global and Api constants
```

### 1. Project Reference
```xml
<!-- PlaywrightTestFramework.Api.csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="..\PlaywrightTestFramework.Core\PlaywrightTestFramework.Core.csproj" />
  </ItemGroup>
</Project>
```

### 2. Global Usings
```csharp
// PlaywrightTestFramework.Api/GlobalUsings.cs
global using PlaywrightTestFramework.Core.Constants;  // Access to GlobalConstants
global using PlaywrightTestFramework.Api.Constants;   // Access to ApiConstants
```

### 3. Use Constants Anywhere
```csharp
// PlaywrightTestFramework.Api/ApiClient.cs
// NO using statements needed!

public class ApiClient
{
    // From GlobalConstants (Core module)
    private readonly int _timeout = GlobalConstants.Timeouts.DefaultMs;
    
    // From ApiConstants (own module)
    private readonly string _contentType = ApiConstants.ContentTypes.Json;
    
    public async Task<bool> IsHealthyAsync()
    {
        // Both constants available without any using statements!
        var response = await GetAsync(ApiConstants.Endpoints.Health);
        return response.StatusCode == ApiConstants.StatusCodes.Ok;
    }
}
```

## Dependency Chain

```
┌─────────────────────────────────────┐
│  PlaywrightTestFramework.Core      │
│  ├── GlobalConstants.cs             │
│  └── BrowserConstants.cs            │
└─────────────────────────────────────┘
                ▲
                │ ProjectReference
                │
┌─────────────────────────────────────┐
│  PlaywrightTestFramework.Api        │
│  ├── .csproj (references Core)      │
│  ├── GlobalUsings.cs                │
│  │   └── global using Core.Constants│
│  ├── ApiConstants.cs                │
│  └── ApiClient.cs                   │
│      ├── Uses GlobalConstants ✓     │
│      └── Uses ApiConstants ✓        │
└─────────────────────────────────────┘
```

## What Each Module Can Access

### Core Module
```csharp
// Can access:
✓ GlobalConstants
✓ BrowserConstants

// Cannot access:
✗ ApiConstants (in different module)
✗ PageObjectConstants (in different module)
```

### Api Module
```csharp
// Can access:
✓ GlobalConstants (from Core via ProjectReference)
✓ BrowserConstants (from Core via ProjectReference)
✓ ApiConstants (own module)

// Cannot access:
✗ PageObjectConstants (different module, no reference)
```

### PageObjects Module
```csharp
// Can access:
✓ GlobalConstants (from Core via ProjectReference)
✓ BrowserConstants (from Core via ProjectReference)
✓ PageObjectConstants (own module)

// Cannot access:
✗ ApiConstants (different module, no reference)
```

### Test Module
```csharp
// Can access (if it references all modules):
✓ GlobalConstants (from Core)
✓ BrowserConstants (from Core)
✓ ApiConstants (from Api via ProjectReference)
✓ PageObjectConstants (from PageObjects via ProjectReference)
✓ TestConstants (own module)
```

## Why This Works

### 1. Compile-Time Resolution
When you build the Api module:
1. .NET builds Core first (dependency)
2. Core's DLL contains GlobalConstants
3. Api module links to Core's DLL
4. GlobalConstants is available at compile-time

### 2. Namespace Resolution
When you write code in Api module:
1. GlobalUsings.cs imports `PlaywrightTestFramework.Core.Constants`
2. Compiler automatically adds this namespace to every file
3. You can use `GlobalConstants` directly
4. No explicit `using` statement needed

## Common Patterns

### Pattern 1: Use Global Defaults
```csharp
// In any module
public class MyService
{
    // Use global timeout
    private readonly int _timeout = GlobalConstants.Timeouts.DefaultMs;
}
```

### Pattern 2: Override with Module-Specific
```csharp
// In Api module
public class ApiClient
{
    // Use API-specific timeout (which might reference global)
    private readonly int _timeout = ApiConstants.Timeouts.DefaultRequestMs;
}
```

### Pattern 3: Combine Global and Module Constants
```csharp
// In Api module
public class ApiClient
{
    public async Task<string> GetDataAsync()
    {
        // Global timeout
        using var cts = new CancellationTokenSource(
            TimeSpan.FromMilliseconds(GlobalConstants.Timeouts.DefaultMs));
        
        // Module-specific endpoint and content type
        var request = new HttpRequestMessage(HttpMethod.Get, ApiConstants.Endpoints.Health);
        request.Headers.Add(ApiConstants.Headers.Accept, ApiConstants.ContentTypes.Json);
        
        return await SendAsync(request, cts.Token);
    }
}
```

## Troubleshooting

### "GlobalConstants not found"
**Problem**: Module can't find GlobalConstants

**Solutions**:
1. Check `.csproj` has `<ProjectReference>` to Core
2. Check `GlobalUsings.cs` has `global using PlaywrightTestFramework.Core.Constants;`
3. Rebuild solution to ensure Core is compiled first

### "Ambiguous reference"
**Problem**: Same constant name in multiple modules

**Solution**: Use fully qualified name:
```csharp
// Ambiguous
var timeout = Timeouts.DefaultMs;  // Which module?

// Clear
var timeout = GlobalConstants.Timeouts.DefaultMs;  // From Core
var apiTimeout = ApiConstants.Timeouts.DefaultRequestMs;  // From Api
```

### "Circular dependency"
**Problem**: Module A references Module B, Module B references Module A

**Solution**: Extract shared constants to Core:
```
Before (circular):
Api → PageObjects
PageObjects → Api

After (no circular):
Api → Core
PageObjects → Core
```

## Summary

**How non-core modules access GlobalConstants:**

1. **ProjectReference** in `.csproj` → Gives access to Core's types
2. **global using** in `GlobalUsings.cs` → Imports namespace automatically
3. **Use directly** in any `.cs` file → No explicit using needed

**Result**: Every file in the module can use `GlobalConstants.Timeouts.DefaultMs` without any imports!
