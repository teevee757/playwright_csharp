// ApiResponseValidator.cs - Validates API responses against expected criteria and JSON schemas

using System.Text.Json;
using PlaywrightTestFramework.Core.Exceptions;

namespace PlaywrightTestFramework.Api.Validation;

/// <summary>
/// Validates API responses: status codes, headers, body content, and JSON schema compliance.
/// </summary>
public class ApiResponseValidator(ILogger<ApiResponseValidator> logger)
{
    /// <summary>
    /// Validates that the response has the expected status code.
    /// </summary>
    public ApiResponseValidator ExpectStatus(IAPIResponse response, int expectedStatus)
    {
        if (response.Status != expectedStatus)
        {
            throw new ApiException(
                "VALIDATE", response.Url, response.Status,
                $"Expected status {expectedStatus} but got {response.Status}");
        }

        logger.LogDebug("Status validated: {Status}", response.Status);
        return this;
    }

    /// <summary>
    /// Validates that the response status is in the success range (200-299).
    /// </summary>
    public ApiResponseValidator ExpectSuccess(IAPIResponse response)
    {
        if (!response.Ok)
        {
            throw new ApiException(
                "VALIDATE", response.Url, response.Status,
                $"Expected success status but got {response.Status}");
        }

        return this;
    }

    /// <summary>
    /// Validates that the response contains a specific header.
    /// </summary>
    public ApiResponseValidator ExpectHeader(IAPIResponse response, string headerName, string? expectedValue = null)
    {
        var headers = response.Headers;

        if (!headers.ContainsKey(headerName.ToLowerInvariant()))
        {
            throw new ApiException(
                "VALIDATE", response.Url, response.Status,
                $"Expected header '{headerName}' not found");
        }

        if (expectedValue is not null && headers[headerName.ToLowerInvariant()] != expectedValue)
        {
            throw new ApiException(
                "VALIDATE", response.Url, response.Status,
                $"Header '{headerName}' expected '{expectedValue}' but got '{headers[headerName.ToLowerInvariant()]}'");
        }

        logger.LogDebug("Header validated: {Header}", headerName);
        return this;
    }

    /// <summary>
    /// Validates that the response body contains expected text.
    /// </summary>
    public async Task<ApiResponseValidator> ExpectBodyContainsAsync(IAPIResponse response, string expectedText)
    {
        var body = await response.TextAsync();

        if (!body.Contains(expectedText, StringComparison.OrdinalIgnoreCase))
        {
            throw new ApiException(
                "VALIDATE", response.Url, response.Status,
                $"Response body does not contain '{expectedText}'");
        }

        logger.LogDebug("Body content validated: contains '{Text}'", expectedText);
        return this;
    }

    /// <summary>
    /// Validates the response body against a JSON schema.
    /// Checks that all required properties exist and have the expected types.
    /// </summary>
    /// <param name="response">The API response to validate.</param>
    /// <param name="schema">Schema definition: property name → expected type ("string", "number", "boolean", "array", "object").</param>
    /// <returns>This validator for chaining.</returns>
    public async Task<ApiResponseValidator> ExpectJsonSchemaAsync(
        IAPIResponse response,
        Dictionary<string, string> schema)
    {
        var body = await response.TextAsync();
        JsonDocument doc;

        try
        {
            doc = JsonDocument.Parse(body);
        }
        catch (JsonException ex)
        {
            throw new ApiException(
                "VALIDATE", response.Url, response.Status,
                $"Response is not valid JSON: {ex.Message}", ex);
        }

        var root = doc.RootElement;
        var violations = new List<string>();

        foreach (var (property, expectedType) in schema)
        {
            if (!root.TryGetProperty(property, out var element))
            {
                // Try camelCase
                var camelCase = char.ToLowerInvariant(property[0]) + property[1..];
                if (!root.TryGetProperty(camelCase, out element))
                {
                    violations.Add($"Missing required property: '{property}'");
                    continue;
                }
            }

            var actualType = element.ValueKind switch
            {
                JsonValueKind.String => "string",
                JsonValueKind.Number => "number",
                JsonValueKind.True or JsonValueKind.False => "boolean",
                JsonValueKind.Array => "array",
                JsonValueKind.Object => "object",
                JsonValueKind.Null => "null",
                _ => "unknown"
            };

            if (expectedType != "any" && actualType != expectedType)
            {
                violations.Add($"Property '{property}': expected type '{expectedType}' but got '{actualType}'");
            }
        }

        if (violations.Count > 0)
        {
            var message = $"JSON schema validation failed:\n{string.Join("\n", violations.Select(v => $"  - {v}"))}";
            logger.LogError("Schema validation failed for {Url}: {Violations}", response.Url, message);
            throw new ApiException("VALIDATE", response.Url, response.Status, message);
        }

        logger.LogDebug("JSON schema validated: {PropertyCount} properties checked", schema.Count);
        return this;
    }

    /// <summary>
    /// Validates that the response body deserializes to the expected type without errors.
    /// </summary>
    public async Task<T> ExpectDeserializesTo<T>(IAPIResponse response)
    {
        var body = await response.TextAsync();

        try
        {
            var result = JsonSerializer.Deserialize<T>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (result is null)
            {
                throw new ApiException(
                    "VALIDATE", response.Url, response.Status,
                    $"Response deserialized to null for type {typeof(T).Name}");
            }

            logger.LogDebug("Deserialization validated: {Type}", typeof(T).Name);
            return result;
        }
        catch (JsonException ex)
        {
            throw new ApiException(
                "VALIDATE", response.Url, response.Status,
                $"Failed to deserialize to {typeof(T).Name}: {ex.Message}", ex);
        }
    }
}
