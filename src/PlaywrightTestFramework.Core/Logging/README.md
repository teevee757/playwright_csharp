# Logging and Diagnostics

Structured logging with Playwright tracing integration.

## Components

- **TestLoggerFactory** — Configures Serilog with console + file sinks, respects `LoggingOptions`
- **TestActionLogger** — Logs test actions (navigation, clicks, assertions) with structured context
- **PlaywrightTracingManager** — Starts/stops Playwright tracing, saves traces on failure
- **LoggingExtensions** — DI registration for all logging services

## Configuration

```json
{
  "Logging": {
    "MinimumLevel": "Information",
    "EnableConsole": true,
    "EnableFile": true,
    "LogFilePath": "logs/test-execution.log",
    "SanitizeSensitiveData": true
  }
}
```

## Usage

```csharp
// In test setup
var loggerFactory = TestLoggerFactory.Create(loggingOptions);
var logger = loggerFactory.CreateLogger<MyTest>();

// In step definitions
var actionLogger = new TestActionLogger(logger);
actionLogger.LogNavigation("/products", "ProductPage");
actionLogger.LogInteraction("Click", "Add to Cart button");
actionLogger.LogAssertion("ToBeVisible", "Success message");

// Tracing (in hooks)
await tracingManager.StartTracingAsync(context, "Checkout test");
// ... test runs ...
await tracingManager.StopTracingAsync(context, "Checkout test", failed: true);
// → View with: npx playwright show-trace TestResults/traces/Checkout_test_20260508.zip
```
