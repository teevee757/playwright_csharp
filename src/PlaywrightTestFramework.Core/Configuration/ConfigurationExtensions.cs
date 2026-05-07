// ConfigurationExtensions.cs - Extension methods for configuration loading

using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.Options;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Extension methods for building and loading test configuration.
/// Supports multiple configuration sources with proper precedence.
/// </summary>
public static class ConfigurationExtensions
{
    /// <summary>
    /// Builds test configuration from multiple sources with proper precedence:
    /// 1. appsettings.json (base configuration)
    /// 2. appsettings.{Environment}.json (environment-specific overrides)
    /// 3. .env file (local secrets)
    /// 4. Environment variables (system-level overrides)
    /// 5. User secrets (development secrets)
    /// </summary>
    /// <param name="builder">The configuration builder.</param>
    /// <param name="basePath">The base path for configuration files. Defaults to current directory.</param>
    /// <param name="environment">The environment name. Defaults to TEST_ENVIRONMENT variable or "Development".</param>
    /// <returns>The built configuration.</returns>
    public static IConfiguration BuildTestConfiguration(
        this IConfigurationBuilder builder,
        string? basePath = null,
        string? environment = null)
    {
        basePath ??= Directory.GetCurrentDirectory();
        environment ??= Environment.GetEnvironmentVariable("TEST_ENVIRONMENT") ?? "Development";

        // Determine config directory - check both root and config/ subdirectory
        var configDir = Path.Combine(basePath, "config");
        var configPath = Directory.Exists(configDir) ? configDir : basePath;

        try
        {
            // 1. Base configuration from appsettings.json
            var baseConfigFile = Path.Combine(configPath, "appsettings.json");
            builder.AddJsonFile(baseConfigFile, optional: false, reloadOnChange: true);

            // 2. Environment-specific configuration
            var envConfigFile = Path.Combine(configPath, $"appsettings.{environment}.json");
            builder.AddJsonFile(envConfigFile, optional: true, reloadOnChange: true);

            // 3. .env file for local secrets
            var envFile = Path.Combine(configPath, ".env");
            if (File.Exists(envFile))
            {
                builder.AddDotEnvFile(envFile);
            }

            // 4. Environment variables (prefixed with TEST_)
            builder.AddEnvironmentVariables(prefix: "TEST_");

            // 5. User secrets (only in Development)
            if (environment.Equals("Development", StringComparison.OrdinalIgnoreCase))
            {
                builder.AddUserSecrets<TestConfiguration>(optional: true);
            }

            return builder.Build();
        }
        catch (Exception ex)
        {
            throw new ConfigurationException(
                $"Failed to build test configuration. Base path: {basePath}, Environment: {environment}",
                ex);
        }
    }

    /// <summary>
    /// Adds .env file support to the configuration builder.
    /// </summary>
    /// <param name="builder">The configuration builder.</param>
    /// <param name="filePath">The path to the .env file.</param>
    /// <returns>The configuration builder.</returns>
    public static IConfigurationBuilder AddDotEnvFile(
        this IConfigurationBuilder builder,
        string filePath)
    {
        if (!File.Exists(filePath))
        {
            return builder;
        }

        try
        {
            var envVars = new Dictionary<string, string?>();
            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                // Skip empty lines and comments
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
                {
                    continue;
                }

                // Parse KEY=VALUE format
                var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
                if (parts.Length == 2)
                {
                    var key = parts[0];
                    var value = parts[1];

                    // Remove quotes if present
                    if ((value.StartsWith('"') && value.EndsWith('"')) ||
                        (value.StartsWith('\'') && value.EndsWith('\'')))
                    {
                        value = value[1..^1];
                    }

                    envVars[key] = value;
                }
            }

            builder.AddInMemoryCollection(envVars);
        }
        catch (Exception ex)
        {
            throw new ConfigurationException(
                $"Failed to load .env file: {filePath}",
                ex);
        }

        return builder;
    }

    /// <summary>
    /// Loads and validates TestConfiguration from IConfiguration.
    /// Implements fail-fast behavior - throws immediately if configuration is invalid.
    /// </summary>
    /// <param name="configuration">The configuration source.</param>
    /// <returns>Validated TestConfiguration instance.</returns>
    /// <exception cref="ConfigurationException">Thrown when configuration is missing or invalid.</exception>
    public static TestConfiguration LoadTestConfiguration(this IConfiguration configuration)
    {
        try
        {
            var testConfig = new TestConfiguration();
            configuration.Bind(testConfig);

            // Validate configuration (fail-fast)
            testConfig.Validate();

            return testConfig;
        }
        catch (Exception ex) when (ex is not ConfigurationException)
        {
            throw new ConfigurationException(
                "Failed to load test configuration. Ensure appsettings.json exists and is valid.",
                ex);
        }
    }

    /// <summary>
    /// Configures TestConfiguration with the Options pattern for dependency injection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration source.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddTestConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Bind and validate main configuration
        services.Configure<TestConfiguration>(configuration);
        services.AddSingleton(sp => 
        {
            var config = sp.GetRequiredService<IOptions<TestConfiguration>>().Value;
            config.Validate();
            return config;
        });

        // Bind individual option sections for granular access
        services.Configure<BrowserOptions>(configuration.GetSection(nameof(TestConfiguration.Browser)));
        services.Configure<ApiOptions>(configuration.GetSection(nameof(TestConfiguration.Api)));
        services.Configure<DatabaseOptions>(configuration.GetSection(nameof(TestConfiguration.Database)));
        services.Configure<AuthenticationOptions>(configuration.GetSection(nameof(TestConfiguration.Authentication)));
        services.Configure<ParallelOptions>(configuration.GetSection(nameof(TestConfiguration.Parallel)));
        services.Configure<LoggingOptions>(configuration.GetSection(nameof(TestConfiguration.Logging)));
        services.Configure<ReportingOptions>(configuration.GetSection(nameof(TestConfiguration.Reporting)));

        return services;
    }

    /// <summary>
    /// Gets a required configuration value or throws with a clear error message.
    /// </summary>
    /// <param name="configuration">The configuration source.</param>
    /// <param name="key">The configuration key.</param>
    /// <returns>The configuration value.</returns>
    /// <exception cref="ConfigurationException">Thrown when the key is missing or empty.</exception>
    public static string GetRequiredValue(this IConfiguration configuration, string key)
    {
        var value = configuration[key];
        
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ConfigurationException(
                $"Required configuration value '{key}' is missing or empty. " +
                $"Please ensure it is set in appsettings.json, environment variables, or .env file.",
                key);
        }

        return value;
    }

    /// <summary>
    /// Checks if sensitive data should be masked in logs based on configuration.
    /// </summary>
    /// <param name="configuration">The configuration source.</param>
    /// <returns>True if sensitive data should be sanitized, false otherwise.</returns>
    public static bool ShouldSanitizeSensitiveData(this IConfiguration configuration)
    {
        var loggingSection = configuration.GetSection("Logging");
        var sanitize = loggingSection.GetValue<bool?>("SanitizeSensitiveData");
        return sanitize ?? true; // Default to true for security
    }
}
