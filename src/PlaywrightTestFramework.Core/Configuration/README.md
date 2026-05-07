# Configuration Management

This directory contains the configuration management system for the Playwright Test Framework.

## Overview

The configuration system uses the **Options pattern** from .NET and supports multiple configuration sources with proper precedence:

1. `appsettings.json` - Base configuration
2. `appsettings.{Environment}.json` - Environment-specific overrides
3. `.env` file - Local secrets (not committed to version control)
4. Environment variables - System-level overrides (prefixed with `TEST_`)
5. User secrets - Development secrets (only in Development environment)

## Configuration Classes

### Main Configuration

- **`TestConfiguration`** - Main configuration class that aggregates all options
- **`ConfigurationExtensions`** - Extension methods for loading and validating configuration
- **`ConfigurationException`** - Custom exception for configuration errors

### Option Classes

- **`BrowserOptions`** - Browser settings (type, headless, timeouts, viewport)
- **`ApiOptions`** - API testing settings (base URL, timeouts, headers, retries)
- **`DatabaseOptions`** - Database settings (connection string, provider, timeouts)
- **`AuthenticationOptions`** - Authentication state management settings
- **`ParallelOptions`** - Parallel execution settings (workers, sharding)
- **`LoggingOptions`** - Logging configuration (levels, outputs, sanitization)
- **`ReportingOptions`** - Test reporting settings (formats, artifacts)

## Usage Examples

### Basic Usage

```csharp
// Build configuration from multiple sources
var configuration = new ConfigurationBuilder()
    .BuildTestConfiguration();

// Load and validate configuration (fail-fast)
var testConfig = configuration.LoadTestConfiguration();

// Access configuration values
Console.WriteLine($"Browser: {testConfig.Browser.Type}");
Console.WriteLine($"Headless: {testConfig.Browser.Headless}");
```

### With Dependency Injection

```csharp
// In your test setup or Program.cs
var services = new ServiceCollection();

// Build configuration
var configuration = new ConfigurationBuilder()
    .BuildTestConfiguration();

// Register configuration with DI
services.AddTestConfiguration(configuration);

// Register other services
services.AddSingleton<BrowserFactory>();
services.AddSingleton<ILogger, TestLogger>();

var serviceProvider = services.BuildServiceProvider();

// Resolve services with injected configuration
var browserFactory = serviceProvider.GetRequiredService<BrowserFactory>();
```

### Using Individual Options

```csharp
public class BrowserFactory
{
    private readonly BrowserOptions _options;
    private readonly ILogger<BrowserFactory> _logger;

    // Options injected via DI
    public BrowserFactory(
        IOptions<BrowserOptions> options,
        ILogger<BrowserFactory> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IBrowser> CreateBrowserAsync()
    {
        _logger.LogInformation("Creating {BrowserType} browser", _options.Type);
        
        var playwright = await Playwright.CreateAsync();
        
        return _options.Type.ToLower() switch
        {
            "chromium" => await playwright.Chromium.LaunchAsync(_options.ToLaunchOptions()),
            "firefox" => await playwright.Firefox.LaunchAsync(_options.ToLaunchOptions()),
            "webkit" => await playwright.Webkit.LaunchAsync(_options.ToLaunchOptions()),
            _ => throw new ArgumentException($"Unsupported browser: {_options.Type}")
        };
    }
}
```

### Environment-Specific Configuration

```csharp
// Set environment via environment variable
Environment.SetEnvironmentVariable("TEST_ENVIRONMENT", "Staging");

// Or pass explicitly
var configuration = new ConfigurationBuilder()
    .BuildTestConfiguration(environment: "Staging");

// Configuration will load:
// 1. appsettings.json
// 2. appsettings.Staging.json (overrides base)
// 3. Environment variables
```

### Using .env Files

Create a `.env` file in the `config/` directory:

```env
# .env file (not committed to version control)
API_BASE_URL=https://localhost:5001
DB_CONNECTION_STRING=Server=localhost;Database=TestDb;User Id=sa;Password=YourPassword123;
AUTH_USERNAME=admin@test.com
AUTH_PASSWORD=SecurePassword123
```

The configuration system will automatically load these values.

### Environment Variable Overrides

Environment variables prefixed with `TEST_` will override configuration:

```bash
# Override browser type
export TEST_Browser__Type=Firefox

# Override API base URL
export TEST_Api__BaseUrl=https://production-api.example.com

# Override parallel workers
export TEST_Parallel__MaxDegreeOfParallelism=8
```

Note: Use double underscores (`__`) to represent nested configuration paths.

### Validation and Fail-Fast

The configuration system validates all settings on load and fails fast with clear error messages:

```csharp
try
{
    var testConfig = configuration.LoadTestConfiguration();
}
catch (ConfigurationException ex)
{
    // Clear error message indicating what's wrong
    Console.WriteLine($"Configuration error: {ex.Message}");
    // Example: "Required configuration value 'Api.BaseUrl' is missing or empty"
}
```

### Required Values

Use `GetRequiredValue` for critical configuration:

```csharp
var apiKey = configuration.GetRequiredValue("API_KEY");
// Throws ConfigurationException with clear message if missing
```

### Sensitive Data Handling

The configuration system automatically sanitizes sensitive data in logs:

```csharp
// Check if sanitization is enabled
if (configuration.ShouldSanitizeSensitiveData())
{
    // Mask passwords, tokens, API keys in logs
    logger.LogInformation("Password: {Password}", MaskSensitiveData(password));
}
```

## Configuration File Structure

### appsettings.json (Base)

```json
{
  "Browser": {
    "Type": "Chromium",
    "Headless": true,
    "TimeoutMs": 30000
  },
  "Api": {
    "BaseUrl": "https://api.example.com",
    "TimeoutSeconds": 30
  },
  "Parallel": {
    "MaxDegreeOfParallelism": 4
  }
}
```

### appsettings.Development.json (Override)

```json
{
  "Browser": {
    "Headless": false,
    "SlowMo": 100,
    "EnableTracing": true
  },
  "Logging": {
    "MinimumLevel": "Debug"
  }
}
```

## Best Practices

1. **Never commit secrets** - Use `.env` files or user secrets for sensitive data
2. **Use environment-specific files** - Keep environment differences in separate files
3. **Validate early** - Call `Validate()` immediately after loading configuration
4. **Use Options pattern** - Inject `IOptions<T>` for type-safe configuration access
5. **Document required values** - Use `[Required]` attributes and clear error messages
6. **Sanitize logs** - Always enable `SanitizeSensitiveData` in production
7. **Use fail-fast** - Let configuration errors surface immediately, not during test execution

## Security Considerations

- **Sensitive data**: Never log passwords, API keys, tokens, or connection strings
- **Environment variables**: Prefix with `TEST_` to avoid conflicts
- **User secrets**: Only available in Development environment
- **SSL validation**: Keep `IgnoreSslErrors` false in production
- **Connection strings**: Store in secure vaults or environment variables, not in code

## Troubleshooting

### Configuration not loading

1. Check file paths - configuration files should be in `config/` directory
2. Verify JSON syntax - use a JSON validator
3. Check environment variable - `TEST_ENVIRONMENT` should match file name
4. Ensure required values are present

### Validation errors

1. Read the error message - it indicates which property failed validation
2. Check data types - ensure numbers are numbers, URLs are valid, etc.
3. Verify required properties - all `[Required]` properties must have values
4. Check ranges - ensure values are within specified `[Range]` attributes

### Environment overrides not working

1. Verify environment variable prefix - must start with `TEST_`
2. Use double underscores - `TEST_Browser__Type` not `TEST_Browser.Type`
3. Check precedence - environment variables override JSON files
4. Restart application - environment variables are loaded at startup
