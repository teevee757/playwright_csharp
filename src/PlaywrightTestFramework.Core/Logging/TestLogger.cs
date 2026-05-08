// TestLogger.cs - Structured test logger with Playwright tracing integration

using PlaywrightTestFramework.Core.Configuration;
using Serilog;
using Serilog.Events;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace PlaywrightTestFramework.Core.Logging;

/// <summary>
/// Configures and provides structured logging for the test framework.
/// Integrates with Serilog for structured output and supports Playwright tracing.
/// </summary>
public static class TestLoggerFactory
{
    private static ILoggerFactory? _loggerFactory;

    /// <summary>
    /// Creates a configured ILoggerFactory based on LoggingOptions.
    /// Call once at test run startup.
    /// </summary>
    /// <param name="options">Logging configuration options.</param>
    /// <returns>A configured ILoggerFactory.</returns>
    public static ILoggerFactory Create(LoggingOptions options)
    {
        var logLevel = ParseLogLevel(options.MinimumLevel);

        var serilogConfig = new LoggerConfiguration()
            .MinimumLevel.Is(logLevel);

        if (options.SanitizeSensitiveData)
        {
            serilogConfig.Enrich.With<SanitizingEnricher>();
        }

        if (options.EnableConsole)
        {
            serilogConfig.WriteTo.Console(
                outputTemplate: options.IncludeTimestamps
                    ? "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}"
                    : "[{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}");
        }

        if (options.EnableFile)
        {
            var dir = Path.GetDirectoryName(options.LogFilePath);
            if (dir is not null && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            serilogConfig.WriteTo.File(
                options.LogFilePath,
                rollingInterval: RollingInterval.Day,
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}");
        }

        Log.Logger = serilogConfig.CreateLogger();

        _loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(Log.Logger, dispose: true);
            builder.SetMinimumLevel(MapToMicrosoftLogLevel(logLevel));
        });

        return _loggerFactory;
    }

    /// <summary>
    /// Gets or creates the default logger factory with default options.
    /// </summary>
    public static ILoggerFactory GetOrCreate(LoggingOptions? options = null)
    {
        return _loggerFactory ?? Create(options ?? new LoggingOptions());
    }

    /// <summary>
    /// Creates a typed logger for a specific class.
    /// </summary>
    public static ILogger<T> CreateLogger<T>(LoggingOptions? options = null)
    {
        var factory = GetOrCreate(options);
        return factory.CreateLogger<T>();
    }

    /// <summary>
    /// Flushes all log sinks and disposes resources. Call at test run end.
    /// </summary>
    public static void Shutdown()
    {
        Log.CloseAndFlush();
        _loggerFactory?.Dispose();
        _loggerFactory = null;
    }

    private static LogEventLevel ParseLogLevel(string level) => level.ToLowerInvariant() switch
    {
        "debug" or "verbose" => LogEventLevel.Debug,
        "information" or "info" => LogEventLevel.Information,
        "warning" or "warn" => LogEventLevel.Warning,
        "error" => LogEventLevel.Error,
        "critical" or "fatal" => LogEventLevel.Fatal,
        _ => LogEventLevel.Information
    };

    private static Microsoft.Extensions.Logging.LogLevel MapToMicrosoftLogLevel(LogEventLevel level) => level switch
    {
        LogEventLevel.Verbose => Microsoft.Extensions.Logging.LogLevel.Trace,
        LogEventLevel.Debug => Microsoft.Extensions.Logging.LogLevel.Debug,
        LogEventLevel.Information => Microsoft.Extensions.Logging.LogLevel.Information,
        LogEventLevel.Warning => Microsoft.Extensions.Logging.LogLevel.Warning,
        LogEventLevel.Error => Microsoft.Extensions.Logging.LogLevel.Error,
        LogEventLevel.Fatal => Microsoft.Extensions.Logging.LogLevel.Critical,
        _ => Microsoft.Extensions.Logging.LogLevel.Information
    };
}
