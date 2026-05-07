// ITestDataBuilder.cs - Interface for test data builders

namespace PlaywrightTestFramework.Data.Builders;

/// <summary>
/// Interface for test data builders that generate test data with fluent API.
/// </summary>
/// <typeparam name="T">The type of object to build.</typeparam>
public interface ITestDataBuilder<T> where T : class
{
    /// <summary>
    /// Builds a single instance of the object.
    /// </summary>
    /// <returns>A new instance of type T.</returns>
    T Build();

    /// <summary>
    /// Builds multiple instances of the object.
    /// </summary>
    /// <param name="count">The number of instances to build.</param>
    /// <returns>A collection of instances of type T.</returns>
    IEnumerable<T> Build(int count);

    /// <summary>
    /// Resets the builder to its default state.
    /// </summary>
    /// <returns>The builder instance for method chaining.</returns>
    ITestDataBuilder<T> Reset();
}
