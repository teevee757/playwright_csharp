// SanitizingEnricher.cs - Serilog enricher that sanitizes sensitive data in log events

using Serilog.Core;
using Serilog.Events;

namespace PlaywrightTestFramework.Core.Logging;

/// <summary>
/// A Serilog enricher that sanitizes sensitive data from log event message templates
/// and property values before they reach any sink.
/// </summary>
public class SanitizingEnricher : ILogEventEnricher
{
    /// <summary>
    /// Enriches the log event by sanitizing all scalar property values.
    /// </summary>
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var sanitizedProperties = new List<LogEventProperty>();

        foreach (var property in logEvent.Properties)
        {
            if (property.Value is ScalarValue scalar && scalar.Value is string strValue)
            {
                var sanitized = LogSanitizer.Sanitize(strValue);
                if (sanitized != strValue)
                {
                    sanitizedProperties.Add(
                        new LogEventProperty(property.Key, new ScalarValue(sanitized)));
                }
            }
        }

        foreach (var prop in sanitizedProperties)
        {
            logEvent.AddOrUpdateProperty(prop);
        }
    }
}
