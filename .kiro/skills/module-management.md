# Module Management Skill

## Purpose
Automate and enforce module structure standards across the PlaywrightTestFramework.

## Agent Hooks

### 1. New Module Scaffold (Automatic)
**Trigger**: When a new `.csproj` file is created in `src/PlaywrightTestFramework.*`

**What it does**:
- Detects new module creation
- Automatically scaffolds required components:
  - `Constants/{ModuleName}Constants.cs`
  - `GlobalUsings.cs`
  - `README.md`
  - `Configuration/{ModuleName}Options.cs` (in Core)
- Updates `GlobalConstants.ConfigSections`
- Verifies `.csproj` structure
- Adds module to solution file

**Example**:
```bash
# Create a new module
dotnet new classlib -n PlaywrightTestFramework.Reporting -o src/PlaywrightTestFramework.Reporting

# Hook automatically triggers and scaffolds:
# ✓ src/PlaywrightTestFramework.Reporting/Constants/ReportingConstants.cs
# ✓ src/PlaywrightTestFramework.Reporting/GlobalUsings.cs
# ✓ src/PlaywrightTestFramework.Reporting/README.md
# ✓ src/PlaywrightTestFramework.Core/Configuration/ReportingOptions.cs
```

### 2. Module Constants Audit (Automatic)
**Trigger**: When any `.cs` file is saved in `src/`

**What it does**:
- Scans for hardcoded values:
  - String literals (URLs, paths, messages)
  - Numeric literals (timeouts, sizes, limits)
  - Magic values that should be constants
- Reports violations with recommendations
- Suggests constant location (Global vs Module-specific)
- Provides suggested constant names

**Example Output**:
```
⚠️ Hardcoded values detected in BrowserFactory.cs:

[Line 42] Hardcoded string: "en-US"
  → Should be: GlobalConstants.Localization.DefaultLocale
  
[Line 58] Hardcoded number: 30000
  → Should be: GlobalConstants.Timeouts.DefaultMs
  
[Line 73] Hardcoded string: "iPhone 13"
  → Should be: BrowserConstants.MobileDevices.IPhone13
```

### 3. Module Structure Validator (Manual)
**Trigger**: Click "🔍 Validate Module Structure" button in Kiro

**What it does**:
- Validates all modules against standards
- Checks required files exist
- Verifies `.csproj` configuration
- Validates `GlobalUsings.cs` content
- Checks constants file structure
- Validates configuration options classes
- Generates compliance report

**Example Output**:
```
Module Structure Validation Report
===================================

✅ PlaywrightTestFramework.Core
   All required components present and compliant

⚠️ PlaywrightTestFramework.Api
   Missing: README.md
   Warning: GlobalUsings.cs not sorted alphabetically

❌ PlaywrightTestFramework.PageObjects
   Missing: Constants/PageObjectsConstants.cs
   Missing: GlobalUsings.cs
   Violation: .csproj missing nullable enable

📋 Recommended Fixes:
1. Create missing constants files
2. Add GlobalUsings.cs to PageObjects module
3. Update .csproj files to enable nullable
4. Create README.md for Api module
```

## Manual Commands

### Create New Module
```
Create a new module called PlaywrightTestFramework.{ModuleName} following module-structure-standards.md
```

This will:
1. Create the module directory structure
2. Generate `.csproj` with correct settings
3. Scaffold all required components
4. Add to solution file
5. Create initial constants file
6. Generate README template

### Audit Module for Constants
```
Audit src/PlaywrightTestFramework.{ModuleName} for hardcoded values that should be constants
```

### Validate Single Module
```
Validate src/PlaywrightTestFramework.{ModuleName} against module-structure-standards.md
```

### Migrate Hardcoded Values
```
Migrate all hardcoded values in {FilePath} to appropriate constants
```

This will:
1. Identify all hardcoded values
2. Determine if they should be Global or Module constants
3. Add constants to appropriate file
4. Update code to reference constants
5. Verify no hardcoded values remain

## Module Creation Workflow

### Step 1: Create Module
```bash
dotnet new classlib -n PlaywrightTestFramework.NewModule -o src/PlaywrightTestFramework.NewModule
```

### Step 2: Hook Triggers Automatically
The "New Module Scaffold" hook detects the new `.csproj` and scaffolds required components.

### Step 3: Customize
- Update `Constants/NewModuleConstants.cs` with module-specific values
- Fill in `README.md` with module documentation
- Implement module functionality
- Update `Configuration/NewModuleOptions.cs` if needed

### Step 4: Validate
Click "🔍 Validate Module Structure" to ensure compliance.

### Step 5: Develop
As you write code, the "Module Constants Audit" hook automatically checks for hardcoded values.

## Best Practices

### When Creating Constants
1. **Check if it exists**: Search GlobalConstants first
2. **Determine scope**: Global vs Module-specific
3. **Group logically**: Use nested static classes
4. **Document**: Add XML comments
5. **Name descriptively**: `DefaultTimeout` not `Timeout1`

### When Adding Module Features
1. **Constants first**: Define constants before using values
2. **Configuration**: Add to Options class if configurable
3. **Documentation**: Update README with new features
4. **Validation**: Run structure validator

### When Refactoring
1. **Audit first**: Run constants audit to find violations
2. **Migrate**: Move hardcoded values to constants
3. **Verify**: Re-run audit to confirm clean
4. **Test**: Ensure functionality unchanged

## Hook Configuration

Hooks are stored in `.kiro/hooks/` and can be:
- **Enabled/Disabled**: Set `"enabled": true/false`
- **Modified**: Edit trigger patterns or messages
- **Created**: Add new hooks for custom workflows

### Disable a Hook
Edit the hook JSON file and set:
```json
{
  "enabled": false
}
```

### Modify Trigger Pattern
Change the `pattern` to match different files:
```json
{
  "trigger": {
    "type": "file_saved",
    "pattern": "src/PlaywrightTestFramework.Api/**/*.cs"
  }
}
```

## Integration with Audits

Module management works with code quality audits:

```
#csharp-audit #oop-audit
Audit src/PlaywrightTestFramework.NewModule for compliance with module standards
```

This combines:
- Module structure validation
- C# best practices
- OOP principles
- Constants usage

## Troubleshooting

### Hook Not Triggering
1. Check hook is enabled in JSON file
2. Verify file pattern matches
3. Check Kiro hooks panel for errors

### Constants Not Being Suggested
1. Ensure `module-structure-standards.md` is in steering
2. Check file is in `src/` directory
3. Verify constants audit hook is enabled

### Module Validation Failing
1. Review module-structure-standards.md checklist
2. Check all required files exist
3. Verify .csproj settings
4. Run manual validation for detailed report

## Examples

### Example 1: Create Reporting Module
```
Create a new module PlaywrightTestFramework.Reporting for test report generation.
Include constants for report formats (HTML, JSON, XML) and output paths.
```

### Example 2: Audit Existing Module
```
Audit src/PlaywrightTestFramework.PageObjects for:
1. Hardcoded locator strings
2. Missing constants
3. Module structure compliance
```

### Example 3: Migrate Legacy Code
```
Migrate src/PlaywrightTestFramework.Api/ApiClient.cs to use constants instead of hardcoded values.
```

## Summary

The module management system ensures:
- ✅ Consistent module structure
- ✅ No hardcoded values
- ✅ Proper documentation
- ✅ Standards compliance
- ✅ Automated scaffolding
- ✅ Continuous validation

Use hooks for automation, manual commands for control, and audits for quality assurance.
