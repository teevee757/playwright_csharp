// TestDataLoader.cs - Loads test data from multiple file formats

using System.Globalization;
using System.Text.Json;
using System.Xml.Serialization;
using CsvHelper;
using CsvHelper.Configuration;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using Microsoft.Extensions.Logging;

namespace PlaywrightTestFramework.Data.Loaders;

/// <summary>
/// Loads test data from JSON, CSV, YAML, and XML files.
/// Supports transformation and mapping to typed objects.
/// </summary>
public class TestDataLoader(ILogger<TestDataLoader> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static readonly IDeserializer YamlDeserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    /// <summary>
    /// Loads data from a file, auto-detecting format by extension.
    /// </summary>
    /// <typeparam name="T">Target type to deserialize into.</typeparam>
    /// <param name="filePath">Path to the data file.</param>
    /// <returns>Deserialized data.</returns>
    public async Task<List<T>> LoadAsync<T>(string filePath) where T : class
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Test data file not found: {filePath}");
        }

        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        logger.LogInformation("Loading test data from {Path} (format: {Format})", filePath, extension);

        return extension switch
        {
            ".json" => await LoadJsonAsync<T>(filePath),
            ".csv" => await LoadCsvAsync<T>(filePath),
            ".yaml" or ".yml" => await LoadYamlAsync<T>(filePath),
            ".xml" => await LoadXmlAsync<T>(filePath),
            _ => throw new NotSupportedException($"Unsupported data file format: {extension}")
        };
    }

    /// <summary>
    /// Loads a single object from a file (for config-style data files).
    /// </summary>
    /// <typeparam name="T">Target type.</typeparam>
    /// <param name="filePath">Path to the data file.</param>
    /// <returns>Deserialized object.</returns>
    public async Task<T> LoadSingleAsync<T>(string filePath) where T : class
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Test data file not found: {filePath}");
        }

        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        logger.LogInformation("Loading single object from {Path}", filePath);

        return extension switch
        {
            ".json" => await LoadJsonSingleAsync<T>(filePath),
            ".yaml" or ".yml" => await LoadYamlSingleAsync<T>(filePath),
            ".xml" => await LoadXmlSingleAsync<T>(filePath),
            _ => throw new NotSupportedException($"Unsupported format for single object: {extension}")
        };
    }

    /// <summary>
    /// Loads and transforms data using a mapping function.
    /// </summary>
    /// <typeparam name="TSource">Source type from file.</typeparam>
    /// <typeparam name="TTarget">Target type after transformation.</typeparam>
    /// <param name="filePath">Path to the data file.</param>
    /// <param name="transform">Transformation function.</param>
    /// <returns>Transformed data.</returns>
    public async Task<List<TTarget>> LoadAndTransformAsync<TSource, TTarget>(
        string filePath,
        Func<TSource, TTarget> transform) where TSource : class where TTarget : class
    {
        var sourceData = await LoadAsync<TSource>(filePath);
        return sourceData.Select(transform).ToList();
    }

    private async Task<List<T>> LoadJsonAsync<T>(string filePath) where T : class
    {
        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? [];
    }

    private async Task<T> LoadJsonSingleAsync<T>(string filePath) where T : class
    {
        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<T>(json, JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize {filePath}");
    }

    private async Task<List<T>> LoadCsvAsync<T>(string filePath) where T : class
    {
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null
        });

        var records = new List<T>();
        await foreach (var record in csv.GetRecordsAsync<T>())
        {
            records.Add(record);
        }

        logger.LogDebug("Loaded {Count} records from CSV: {Path}", records.Count, filePath);
        return records;
    }

    private async Task<List<T>> LoadYamlAsync<T>(string filePath) where T : class
    {
        var yaml = await File.ReadAllTextAsync(filePath);
        return YamlDeserializer.Deserialize<List<T>>(yaml) ?? [];
    }

    private async Task<T> LoadYamlSingleAsync<T>(string filePath) where T : class
    {
        var yaml = await File.ReadAllTextAsync(filePath);
        return YamlDeserializer.Deserialize<T>(yaml)
            ?? throw new InvalidOperationException($"Failed to deserialize YAML: {filePath}");
    }

    private async Task<List<T>> LoadXmlAsync<T>(string filePath) where T : class
    {
        var xml = await File.ReadAllTextAsync(filePath);
        var serializer = new XmlSerializer(typeof(List<T>));
        using var reader = new StringReader(xml);
        return (List<T>?)serializer.Deserialize(reader) ?? [];
    }

    private async Task<T> LoadXmlSingleAsync<T>(string filePath) where T : class
    {
        var xml = await File.ReadAllTextAsync(filePath);
        var serializer = new XmlSerializer(typeof(T));
        using var reader = new StringReader(xml);
        return (T?)serializer.Deserialize(reader)
            ?? throw new InvalidOperationException($"Failed to deserialize XML: {filePath}");
    }
}
