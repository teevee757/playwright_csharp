// ManifestLoader.cs - Loads and validates test orchestration manifests from YAML

using PlaywrightTestFramework.Core.Orchestration.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PlaywrightTestFramework.Core.Orchestration;

/// <summary>
/// Loads test orchestration manifests from YAML files.
/// Validates the dependency graph and resolves execution order.
/// </summary>
public class ManifestLoader(ILogger<ManifestLoader> logger)
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    /// <summary>
    /// Loads a manifest from a YAML file path.
    /// </summary>
    /// <param name="filePath">Path to the YAML manifest file.</param>
    /// <returns>Parsed and validated manifest.</returns>
    public TestOrchestrationManifest LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Orchestration manifest not found: {filePath}");
        }

        logger.LogInformation("Loading orchestration manifest from {Path}", filePath);

        var yaml = File.ReadAllText(filePath);
        return LoadFromString(yaml);
    }

    /// <summary>
    /// Loads a manifest from a YAML string.
    /// </summary>
    /// <param name="yaml">YAML content.</param>
    /// <returns>Parsed and validated manifest.</returns>
    public TestOrchestrationManifest LoadFromString(string yaml)
    {
        var manifest = Deserializer.Deserialize<TestOrchestrationManifest>(yaml);

        Validate(manifest);

        logger.LogInformation(
            "Loaded manifest: {SuiteCount} suites, {StoryCount} stories, {ProfileCount} data profiles",
            manifest.Suites.Count, manifest.Stories.Count, manifest.DataProfiles.Count);

        return manifest;
    }

    /// <summary>
    /// Loads all manifests from a directory (supports splitting across files).
    /// </summary>
    /// <param name="directory">Directory containing YAML manifest files.</param>
    /// <param name="pattern">File search pattern. Defaults to "*.orchestration.yaml".</param>
    /// <returns>Merged manifest from all files.</returns>
    public TestOrchestrationManifest LoadFromDirectory(string directory, string pattern = "*.orchestration.yaml")
    {
        if (!Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException($"Orchestration directory not found: {directory}");
        }

        var files = Directory.GetFiles(directory, pattern, SearchOption.AllDirectories);

        if (files.Length == 0)
        {
            logger.LogWarning("No orchestration manifests found in {Directory}", directory);
            return new TestOrchestrationManifest();
        }

        logger.LogInformation("Found {Count} manifest files in {Directory}", files.Length, directory);

        var merged = new TestOrchestrationManifest();

        foreach (var file in files.OrderBy(f => f))
        {
            var partial = LoadFromFile(file);
            merged = Merge(merged, partial);
        }

        Validate(merged);
        return merged;
    }

    /// <summary>
    /// Validates the manifest for correctness: no circular dependencies, all references resolve.
    /// </summary>
    private void Validate(TestOrchestrationManifest manifest)
    {
        var storyIds = manifest.Stories.Select(s => s.Id).ToHashSet();
        var profileIds = manifest.DataProfiles.Select(p => p.Id).ToHashSet();

        // Validate story dependencies reference existing stories
        foreach (var story in manifest.Stories)
        {
            foreach (var dep in story.DependsOn)
            {
                if (!storyIds.Contains(dep))
                {
                    throw new InvalidOperationException(
                        $"Story '{story.Id}' depends on unknown story '{dep}'");
                }
            }

            // Validate step data requirements reference existing profiles
            foreach (var step in story.Steps)
            {
                foreach (var dataReq in step.DataRequirements)
                {
                    if (!profileIds.Contains(dataReq))
                    {
                        throw new InvalidOperationException(
                            $"Step '{step.Id}' in story '{story.Id}' requires unknown data profile '{dataReq}'");
                    }
                }
            }

            // Validate step internal dependencies
            var stepIds = story.Steps.Select(s => s.Id).ToHashSet();
            foreach (var step in story.Steps)
            {
                foreach (var dep in step.DependsOn)
                {
                    if (!stepIds.Contains(dep))
                    {
                        throw new InvalidOperationException(
                            $"Step '{step.Id}' in story '{story.Id}' depends on unknown step '{dep}'");
                    }
                }
            }
        }

        // Validate suite story references
        foreach (var suite in manifest.Suites)
        {
            foreach (var storyRef in suite.Stories)
            {
                if (!storyIds.Contains(storyRef))
                {
                    throw new InvalidOperationException(
                        $"Suite '{suite.Id}' references unknown story '{storyRef}'");
                }
            }
        }

        // Check for circular dependencies between stories
        DetectCircularDependencies(manifest.Stories);
    }

    /// <summary>
    /// Detects circular dependencies in the story graph using topological sort.
    /// </summary>
    private void DetectCircularDependencies(List<TestStoryDefinition> stories)
    {
        var visited = new HashSet<string>();
        var inStack = new HashSet<string>();
        var storyMap = stories.ToDictionary(s => s.Id);

        foreach (var story in stories)
        {
            if (!visited.Contains(story.Id))
            {
                if (HasCycle(story.Id, storyMap, visited, inStack))
                {
                    throw new InvalidOperationException(
                        $"Circular dependency detected involving story '{story.Id}'");
                }
            }
        }
    }

    private static bool HasCycle(
        string storyId,
        Dictionary<string, TestStoryDefinition> storyMap,
        HashSet<string> visited,
        HashSet<string> inStack)
    {
        visited.Add(storyId);
        inStack.Add(storyId);

        if (storyMap.TryGetValue(storyId, out var story))
        {
            foreach (var dep in story.DependsOn)
            {
                if (!visited.Contains(dep))
                {
                    if (HasCycle(dep, storyMap, visited, inStack))
                        return true;
                }
                else if (inStack.Contains(dep))
                {
                    return true;
                }
            }
        }

        inStack.Remove(storyId);
        return false;
    }

    /// <summary>
    /// Merges two manifests together (for multi-file support).
    /// </summary>
    private static TestOrchestrationManifest Merge(TestOrchestrationManifest a, TestOrchestrationManifest b)
    {
        return new TestOrchestrationManifest
        {
            Version = b.Version,
            Suites = [.. a.Suites, .. b.Suites],
            Stories = [.. a.Stories, .. b.Stories],
            DataProfiles = [.. a.DataProfiles, .. b.DataProfiles]
        };
    }
}
