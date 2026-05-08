// LogSanitizer.cs - Detects and masks sensitive data in log output

using System.Text.RegularExpressions;

namespace PlaywrightTestFramework.Core.Logging;

/// <summary>
/// Detects and masks sensitive data patterns in log messages.
/// Handles passwords, API keys, tokens, credit card numbers, SSNs, and connection strings.
/// </summary>
public static partial class LogSanitizer
{
    private const string Mask = "***REDACTED***";
    private const string PartialMask = "***";

    /// <summary>
    /// Sanitizes a log message by replacing sensitive data patterns with masks.
    /// </summary>
    /// <param name="message">The raw log message.</param>
    /// <returns>The sanitized message with sensitive data masked.</returns>
    public static string Sanitize(string message)
    {
        if (string.IsNullOrEmpty(message))
            return message;

        var result = message;

        // Order matters — more specific patterns first
        result = MaskCreditCards(result);
        result = MaskJwtTokens(result);
        result = MaskBearerTokens(result);
        result = MaskApiKeys(result);
        result = MaskPasswords(result);
        result = MaskConnectionStrings(result);
        result = MaskSsns(result);
        result = MaskEmails(result);

        return result;
    }

    /// <summary>
    /// Masks credit card numbers (13-19 digits, with or without separators).
    /// Preserves last 4 digits for identification.
    /// </summary>
    private static string MaskCreditCards(string input)
    {
        // Matches 13-19 digit sequences (with optional spaces/dashes)
        return CreditCardRegex().Replace(input, match =>
        {
            var digits = match.Value.Replace(" ", "").Replace("-", "");
            if (digits.Length < 13)
                return match.Value;
            return $"{PartialMask}{digits[^4..]}";
        });
    }

    /// <summary>
    /// Masks JWT tokens (three base64url segments separated by dots).
    /// </summary>
    private static string MaskJwtTokens(string input)
    {
        return JwtRegex().Replace(input, $"jwt:{Mask}");
    }

    /// <summary>
    /// Masks Bearer token values in authorization headers.
    /// </summary>
    private static string MaskBearerTokens(string input)
    {
        return BearerRegex().Replace(input, $"Bearer {Mask}");
    }

    /// <summary>
    /// Masks API key patterns (key=value, x-api-key, apikey, etc.).
    /// </summary>
    private static string MaskApiKeys(string input)
    {
        return ApiKeyRegex().Replace(input, match =>
            $"{match.Groups[1].Value}{Mask}");
    }

    /// <summary>
    /// Masks password values in common patterns (password=, pwd=, passwd=, secret=).
    /// </summary>
    private static string MaskPasswords(string input)
    {
        return PasswordRegex().Replace(input, match =>
            $"{match.Groups[1].Value}{Mask}");
    }

    /// <summary>
    /// Masks password/user credentials in connection strings.
    /// </summary>
    private static string MaskConnectionStrings(string input)
    {
        return ConnectionStringPasswordRegex().Replace(input, match =>
            $"{match.Groups[1].Value}{Mask};");
    }

    /// <summary>
    /// Masks Social Security Numbers (XXX-XX-XXXX pattern).
    /// </summary>
    private static string MaskSsns(string input)
    {
        return SsnRegex().Replace(input, $"SSN:{Mask}");
    }

    /// <summary>
    /// Partially masks email addresses (preserves first char and domain).
    /// </summary>
    private static string MaskEmails(string input)
    {
        return EmailRegex().Replace(input, match =>
        {
            var local = match.Groups[1].Value;
            var domain = match.Groups[2].Value;
            if (local.Length <= 1)
                return match.Value;
            return $"{local[0]}{PartialMask}@{domain}";
        });
    }

    // Regex patterns using source generators for performance

    [GeneratedRegex(@"\b\d{4}[\s-]?\d{4}[\s-]?\d{4}[\s-]?\d{1,7}\b")]
    private static partial Regex CreditCardRegex();

    [GeneratedRegex(@"eyJ[A-Za-z0-9_-]+\.eyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+")]
    private static partial Regex JwtRegex();

    [GeneratedRegex(@"Bearer\s+[A-Za-z0-9\-._~+/]+=*", RegexOptions.IgnoreCase)]
    private static partial Regex BearerRegex();

    [GeneratedRegex(@"((?:api[_-]?key|x-api-key|apikey|access[_-]?key)\s*[=:]\s*)[""']?([A-Za-z0-9\-._~+/]{8,})[""']?", RegexOptions.IgnoreCase)]
    private static partial Regex ApiKeyRegex();

    [GeneratedRegex(@"((?:password|passwd|pwd|secret|token|credential)\s*[=:]\s*)[""']?([^\s;,""'}{]+)[""']?", RegexOptions.IgnoreCase)]
    private static partial Regex PasswordRegex();

    [GeneratedRegex(@"((?:Password|Pwd)\s*=\s*)([^;]+);", RegexOptions.IgnoreCase)]
    private static partial Regex ConnectionStringPasswordRegex();

    [GeneratedRegex(@"\b\d{3}-\d{2}-\d{4}\b")]
    private static partial Regex SsnRegex();

    [GeneratedRegex(@"([A-Za-z0-9._%+-]+)@([A-Za-z0-9.-]+\.[A-Za-z]{2,})")]
    private static partial Regex EmailRegex();
}
