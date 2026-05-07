// ConfigurationException.cs - Custom exception for configuration errors

namespace PlaywrightTestFramework.Core.Configuration;

/// <summary>
/// Exception thrown when configuration is invalid or missing.
/// </summary>
public class ConfigurationException : Exception
{
    /// <summary>
    /// Gets the configuration key that caused the error.
    /// </summary>
    public string? ConfigKey { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigurationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ConfigurationException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigurationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="configKey">The configuration key that caused the error.</param>
    public ConfigurationException(string message, string configKey) : base(message)
    {
        ConfigKey = configKey;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigurationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ConfigurationException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigurationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="configKey">The configuration key that caused the error.</param>
    /// <param name="innerException">The inner exception.</param>
    public ConfigurationException(string message, string configKey, Exception innerException) 
        : base(message, innerException)
    {
        ConfigKey = configKey;
    }
}
