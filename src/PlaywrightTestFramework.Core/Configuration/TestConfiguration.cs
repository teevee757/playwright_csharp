// TestConfiguration.cs - Main test configuration class

using System.ComponentModel.DataAnnotations;

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Main configuration class for the test framework.
/// Aggregates all configuration sections using the Options pattern.
/// </summary>
public class TestConfiguration
{
    /// <summary>
    /// Gets or sets the browser configuration options.
    /// </summary>
    [Required]
    public BrowserOptions Browser { get; set; } = new();

    /// <summary>
    /// Gets or sets the API configuration options.
    /// </summary>
    public ApiOptions? Api { get; set; }

    /// <summary>
    /// Gets or sets the database configuration options.
    /// </summary>
    public DatabaseOptions? Database { get; set; }

    /// <summary>
    /// Gets or sets the authentication configuration options.
    /// </summary>
    [Required]
    public AuthenticationOptions Authentication { get; set; } = new();

    /// <summary>
    /// Gets or sets the parallel execution configuration options.
    /// </summary>
    [Required]
    public ParallelOptions Parallel { get; set; } = new();

    /// <summary>
    /// Gets or sets the logging configuration options.
    /// </summary>
    [Required]
    public LoggingOptions Logging { get; set; } = new();

    /// <summary>
    /// Gets or sets the reporting configuration options.
    /// </summary>
    [Required]
    public ReportingOptions Reporting { get; set; } = new();

    /// <summary>
    /// Validates the configuration and throws if invalid.
    /// Implements fail-fast behavior as per requirements.
    /// </summary>
    /// <exception cref="ValidationException">Thrown when configuration is invalid.</exception>
    public void Validate()
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(this);

        if (!Validator.TryValidateObject(this, validationContext, validationResults, validateAllProperties: true))
        {
            var errors = string.Join(Environment.NewLine, 
                validationResults.Select(r => $"  - {r.ErrorMessage}"));
            
            throw new ValidationException(
                $"Configuration validation failed:{Environment.NewLine}{errors}");
        }

        // Validate nested objects
        ValidateNestedObject(Browser, nameof(Browser));
        
        if (Api is not null)
        {
            ValidateNestedObject(Api, nameof(Api));
        }
        
        if (Database is not null)
        {
            ValidateNestedObject(Database, nameof(Database));
        }
        
        ValidateNestedObject(Authentication, nameof(Authentication));
        ValidateNestedObject(Parallel, nameof(Parallel));
        ValidateNestedObject(Logging, nameof(Logging));
        ValidateNestedObject(Reporting, nameof(Reporting));
    }

    private static void ValidateNestedObject(object obj, string propertyName)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(obj);

        if (!Validator.TryValidateObject(obj, validationContext, validationResults, validateAllProperties: true))
        {
            var errors = string.Join(Environment.NewLine, 
                validationResults.Select(r => $"  - {propertyName}.{r.ErrorMessage}"));
            
            throw new ValidationException(
                $"Configuration validation failed for {propertyName}:{Environment.NewLine}{errors}");
        }
    }
}
