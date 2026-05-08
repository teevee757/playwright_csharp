// LoggingExtensions.cs - Extension methods for configuring logging in the framework

using PlaywrightTestFramework.Core.Configuration;

namespace PlaywrightTestFramework.Core.Logging;

/// <summary>
/// Extension methods for registering logging services with dependency injection.
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Adds test framework logging services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration root.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddTestLogging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var loggingOptions = configuration.GetSection("Logging").Get<LoggingOptions>() ?? new();

        var loggerFactory = TestLoggerFactory.Create(loggingOptions);

        services.AddSingleton(loggerFactory);
        services.AddSingleton(loggingOptions);
        services.AddSingleton<TestActionLogger>();
        services.AddSingleton<PlaywrightTracingManager>(sp =>
        {
            var browserOptions = configuration.GetSection("Browser").Get<BrowserOptions>() ?? new();
            var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger<PlaywrightTracingManager>();
            return new PlaywrightTracingManager(browserOptions, logger);
        });

        return services;
    }
}
