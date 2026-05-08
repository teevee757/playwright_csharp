// TagRegistry.cs - Manages tag definitions, inheritance, and discovery

namespace PlaywrightTestFramework.Core.Filtering;

/// <summary>
/// Registry of known tags with categories, inheritance rules, and discovery.
/// Supports priority tags (P0-P3), environment tags, browser tags, and custom tags.
/// </summary>
public class TagRegistry
{
    private readonly Dictionary<string, TagDefinition> _tags = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, List<string>> _inheritance = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// A tag definition with metadata.
    /// </summary>
    public record TagDefinition
    {
        public required string Name { get; init; }
        public required string Category { get; init; }
        public string? Description { get; init; }
        public List<string> InheritsFrom { get; init; } = [];
    }

    /// <summary>
    /// Tag categories.
    /// </summary>
    public static class Categories
    {
        public const string Priority = "priority";
        public const string Environment = "environment";
        public const string Browser = "browser";
        public const string Suite = "suite";
        public const string Feature = "feature";
        public const string Custom = "custom";
    }

    /// <summary>
    /// Creates a registry pre-loaded with standard tags.
    /// </summary>
    public static TagRegistry CreateDefault()
    {
        var registry = new TagRegistry();

        // Priority tags
        registry.Register(new TagDefinition { Name = "P0", Category = Categories.Priority, Description = "Critical - must pass" });
        registry.Register(new TagDefinition { Name = "P1", Category = Categories.Priority, Description = "High priority" });
        registry.Register(new TagDefinition { Name = "P2", Category = Categories.Priority, Description = "Medium priority" });
        registry.Register(new TagDefinition { Name = "P3", Category = Categories.Priority, Description = "Low priority" });

        // Environment tags
        registry.Register(new TagDefinition { Name = "dev", Category = Categories.Environment, Description = "Development environment" });
        registry.Register(new TagDefinition { Name = "staging", Category = Categories.Environment, Description = "Staging environment" });
        registry.Register(new TagDefinition { Name = "production", Category = Categories.Environment, Description = "Production environment" });

        // Browser tags
        registry.Register(new TagDefinition { Name = "chromium", Category = Categories.Browser, Description = "Chromium browser" });
        registry.Register(new TagDefinition { Name = "firefox", Category = Categories.Browser, Description = "Firefox browser" });
        registry.Register(new TagDefinition { Name = "webkit", Category = Categories.Browser, Description = "WebKit browser" });

        // Suite tags
        registry.Register(new TagDefinition { Name = "smoke", Category = Categories.Suite, Description = "Smoke tests" });
        registry.Register(new TagDefinition { Name = "regression", Category = Categories.Suite, Description = "Regression tests" });
        registry.Register(new TagDefinition { Name = "e2e", Category = Categories.Suite, Description = "End-to-end tests" });
        registry.Register(new TagDefinition { Name = "integration", Category = Categories.Suite, Description = "Integration tests" });

        // Tag inheritance: smoke inherits P0 (all smoke tests are critical)
        registry.AddInheritance("smoke", "P0");

        return registry;
    }

    /// <summary>
    /// Registers a tag definition.
    /// </summary>
    public void Register(TagDefinition tag)
    {
        _tags[tag.Name] = tag;
    }

    /// <summary>
    /// Adds an inheritance rule: child tag inherits parent tag.
    /// Tests tagged with child are also considered tagged with parent.
    /// </summary>
    public void AddInheritance(string childTag, string parentTag)
    {
        if (!_inheritance.TryGetValue(childTag, out var parents))
        {
            parents = [];
            _inheritance[childTag] = parents;
        }

        if (!parents.Contains(parentTag, StringComparer.OrdinalIgnoreCase))
        {
            parents.Add(parentTag);
        }
    }

    /// <summary>
    /// Resolves a set of tags including inherited tags.
    /// </summary>
    /// <param name="tags">The explicit tags.</param>
    /// <returns>All tags including inherited ones.</returns>
    public HashSet<string> ResolveWithInheritance(IEnumerable<string> tags)
    {
        var resolved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var tag in tags)
        {
            resolved.Add(tag);
            ResolveParents(tag, resolved);
        }

        return resolved;
    }

    /// <summary>
    /// Gets all registered tags in a specific category.
    /// </summary>
    public IEnumerable<TagDefinition> GetByCategory(string category) =>
        _tags.Values.Where(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Gets all registered tags.
    /// </summary>
    public IEnumerable<TagDefinition> GetAll() => _tags.Values;

    /// <summary>
    /// Checks if a tag is registered.
    /// </summary>
    public bool IsRegistered(string tag) => _tags.ContainsKey(tag);

    private void ResolveParents(string tag, HashSet<string> resolved)
    {
        if (!_inheritance.TryGetValue(tag, out var parents))
            return;

        foreach (var parent in parents)
        {
            if (resolved.Add(parent))
            {
                ResolveParents(parent, resolved);
            }
        }
    }
}
