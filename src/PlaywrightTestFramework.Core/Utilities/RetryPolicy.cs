// RetryPolicy.cs - Configurable retry logic for flaky operations

using PlaywrightTestFramework.Core.Exceptions;

namespace PlaywrightTestFramework.Core.Utilities;

/// <summary>
/// Provides configurable retry logic for operations that may fail transiently
/// (network requests, dynamic content loading, flaky element interactions).
/// </summary>
public class RetryPolicy(ILogger<RetryPolicy> logger)
{
    /// <summary>
    /// Executes an async operation with retry logic.
    /// </summary>
    /// <typeparam name="T">Return type of the operation.</typeparam>
    /// <param name="operation">The async operation to execute.</param>
    /// <param name="options">Retry configuration options.</param>
    /// <param name="operationName">Name of the operation for logging.</param>
    /// <returns>The result of the successful operation.</returns>
    public async Task<T> ExecuteAsync<T>(
        Func<Task<T>> operation,
        RetryOptions? options = null,
        string? operationName = null)
    {
        options ??= RetryOptions.Default;
        var name = operationName ?? "operation";

        for (var attempt = 1; attempt <= options.MaxAttempts; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex) when (attempt < options.MaxAttempts && ShouldRetry(ex, options))
            {
                var delay = CalculateDelay(attempt, options);

                logger.LogWarning(
                    "Retry {Attempt}/{MaxAttempts} for '{Operation}' after {Delay}ms. Error: {Error}",
                    attempt, options.MaxAttempts, name, delay.TotalMilliseconds, ex.Message);

                await Task.Delay(delay);
            }
        }

        // Final attempt — let it throw
        return await operation();
    }

    /// <summary>
    /// Executes an async void operation with retry logic.
    /// </summary>
    /// <param name="operation">The async operation to execute.</param>
    /// <param name="options">Retry configuration options.</param>
    /// <param name="operationName">Name of the operation for logging.</param>
    public async Task ExecuteAsync(
        Func<Task> operation,
        RetryOptions? options = null,
        string? operationName = null)
    {
        options ??= RetryOptions.Default;
        var name = operationName ?? "operation";

        for (var attempt = 1; attempt <= options.MaxAttempts; attempt++)
        {
            try
            {
                await operation();
                return;
            }
            catch (Exception ex) when (attempt < options.MaxAttempts && ShouldRetry(ex, options))
            {
                var delay = CalculateDelay(attempt, options);

                logger.LogWarning(
                    "Retry {Attempt}/{MaxAttempts} for '{Operation}' after {Delay}ms. Error: {Error}",
                    attempt, options.MaxAttempts, name, delay.TotalMilliseconds, ex.Message);

                await Task.Delay(delay);
            }
        }

        // Final attempt — let it throw
        await operation();
    }

    /// <summary>
    /// Determines if an exception is retryable based on the configured options.
    /// </summary>
    private static bool ShouldRetry(Exception ex, RetryOptions options)
    {
        // Never retry assertion failures — those are real test failures
        // Check by type name to avoid coupling Core to NUnit
        if (ex.GetType().Name.Contains("AssertionException", StringComparison.Ordinal))
        {
            return false;
        }

        // Check if exception type is in the retryable list
        if (options.RetryableExceptions.Count > 0)
        {
            return options.RetryableExceptions.Any(t => t.IsInstanceOfType(ex));
        }

        // Default: retry timeouts and playwright errors
        return ex is TimeoutException
            or PlaywrightException
            or HttpRequestException
            or TestTimeoutException;
    }

    /// <summary>
    /// Calculates delay between retries using the configured backoff strategy.
    /// </summary>
    private static TimeSpan CalculateDelay(int attempt, RetryOptions options)
    {
        return options.BackoffStrategy switch
        {
            BackoffStrategy.Fixed => options.DelayBetweenRetries,
            BackoffStrategy.Linear => options.DelayBetweenRetries * attempt,
            BackoffStrategy.Exponential => options.DelayBetweenRetries * (int)Math.Pow(2, attempt - 1),
            _ => options.DelayBetweenRetries
        };
    }
}

/// <summary>
/// Configuration options for retry behavior.
/// </summary>
public record RetryOptions
{
    /// <summary>
    /// Maximum number of attempts (including the first try).
    /// </summary>
    public int MaxAttempts { get; init; } = 3;

    /// <summary>
    /// Base delay between retry attempts.
    /// </summary>
    public TimeSpan DelayBetweenRetries { get; init; } = TimeSpan.FromMilliseconds(500);

    /// <summary>
    /// Backoff strategy for increasing delays between retries.
    /// </summary>
    public BackoffStrategy BackoffStrategy { get; init; } = BackoffStrategy.Exponential;

    /// <summary>
    /// Specific exception types that should trigger a retry.
    /// If empty, uses default retryable exceptions.
    /// </summary>
    public List<Type> RetryableExceptions { get; init; } = [];

    /// <summary>
    /// Default retry options: 3 attempts, 500ms base delay, exponential backoff.
    /// </summary>
    public static RetryOptions Default => new();

    /// <summary>
    /// Aggressive retry: 5 attempts, 200ms base delay, exponential backoff.
    /// </summary>
    public static RetryOptions Aggressive => new()
    {
        MaxAttempts = 5,
        DelayBetweenRetries = TimeSpan.FromMilliseconds(200),
        BackoffStrategy = BackoffStrategy.Exponential
    };

    /// <summary>
    /// Conservative retry: 2 attempts, 1s delay, fixed backoff.
    /// </summary>
    public static RetryOptions Conservative => new()
    {
        MaxAttempts = 2,
        DelayBetweenRetries = TimeSpan.FromSeconds(1),
        BackoffStrategy = BackoffStrategy.Fixed
    };
}

/// <summary>
/// Strategy for increasing delay between retry attempts.
/// </summary>
public enum BackoffStrategy
{
    /// <summary>
    /// Same delay every time.
    /// </summary>
    Fixed,

    /// <summary>
    /// Delay increases linearly (delay * attempt).
    /// </summary>
    Linear,

    /// <summary>
    /// Delay doubles each attempt (delay * 2^attempt).
    /// </summary>
    Exponential
}
