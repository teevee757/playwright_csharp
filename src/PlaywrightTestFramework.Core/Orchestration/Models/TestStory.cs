// TestStory.cs - Models for test orchestration configuration

namespace PlaywrightTestFramework.Core.Orchestration.Models;

/// <summary>
/// Root configuration for test orchestration. Loaded from YAML manifest.
/// </summary>
public record TestOrchestrationManifest
{
    /// <summary>
    /// Version of the manifest schema.
    /// </summary>
    public string Version { get; init; } = "1.0";

    /// <summary>
    /// Test suites defined in this manifest.
    /// </summary>
    public List<TestSuiteDefinition> Suites { get; init; } = [];

    /// <summary>
    /// Test stories (ordered journeys) defined in this manifest.
    /// </summary>
    public List<TestStoryDefinition> Stories { get; init; } = [];

    /// <summary>
    /// Shared test data profiles that can be referenced by stories/steps.
    /// </summary>
    public List<TestDataProfile> DataProfiles { get; init; } = [];
}

/// <summary>
/// A test suite groups related stories and standalone tests.
/// </summary>
public record TestSuiteDefinition
{
    /// <summary>
    /// Unique identifier for the suite.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Human-readable name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Suite type: smoke, regression, integration, e2e.
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// Tags for filtering (e.g. @P0, @checkout, @chromium).
    /// </summary>
    public List<string> Tags { get; init; } = [];

    /// <summary>
    /// Story IDs that belong to this suite.
    /// </summary>
    public List<string> Stories { get; init; } = [];

    /// <summary>
    /// Maximum execution time target for this suite.
    /// </summary>
    public string? MaxDuration { get; init; }

    /// <summary>
    /// Execution strategy: sequential, parallel, or dependency-ordered.
    /// </summary>
    public string ExecutionStrategy { get; init; } = "dependency-ordered";
}

/// <summary>
/// A test story represents an ordered user journey composed of steps.
/// Each step maps to a BDD scenario or test method.
/// </summary>
public record TestStoryDefinition
{
    /// <summary>
    /// Unique identifier for the story.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Human-readable name (e.g. "Complete Purchase Flow").
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Description of what this story validates end-to-end.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Tags for categorization and filtering.
    /// </summary>
    public List<string> Tags { get; init; } = [];

    /// <summary>
    /// Priority level: P0 (critical), P1 (high), P2 (medium), P3 (low).
    /// </summary>
    public string Priority { get; init; } = "P2";

    /// <summary>
    /// Authentication context: which user/session this story runs as.
    /// </summary>
    public AuthContext? Auth { get; init; }

    /// <summary>
    /// Ordered steps in this story. Executed sequentially.
    /// </summary>
    public List<TestStepDefinition> Steps { get; init; } = [];

    /// <summary>
    /// Stories that must complete successfully before this one can run.
    /// </summary>
    public List<string> DependsOn { get; init; } = [];

    /// <summary>
    /// What happens when a step fails: stop-story, skip-remaining, continue.
    /// </summary>
    public string OnFailure { get; init; } = "stop-story";
}

/// <summary>
/// A single step within a test story.
/// </summary>
public record TestStepDefinition
{
    /// <summary>
    /// Step identifier (unique within the story).
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Human-readable step name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Reference to the BDD feature file and scenario.
    /// Format: "Features/Authentication/Login.feature::Successful login with valid credentials"
    /// </summary>
    public string? Scenario { get; init; }

    /// <summary>
    /// Alternative: reference to a test class and method.
    /// Format: "Namespace.ClassName.MethodName"
    /// </summary>
    public string? TestMethod { get; init; }

    /// <summary>
    /// Test data profile IDs required for this step.
    /// </summary>
    public List<string> DataRequirements { get; init; } = [];

    /// <summary>
    /// Step IDs within this story that must complete before this step.
    /// If empty, depends on the previous step in the list (sequential).
    /// </summary>
    public List<string> DependsOn { get; init; } = [];

    /// <summary>
    /// Auth context override for this specific step (if different from story).
    /// </summary>
    public AuthContext? Auth { get; init; }

    /// <summary>
    /// Expected outcome description (for reporting).
    /// </summary>
    public string? ExpectedOutcome { get; init; }

    /// <summary>
    /// Whether this step produces state that subsequent steps depend on.
    /// </summary>
    public bool ProducesState { get; init; } = false;

    /// <summary>
    /// Named outputs this step produces (e.g. "orderId", "confirmationNumber").
    /// </summary>
    public List<string> Outputs { get; init; } = [];
}

/// <summary>
/// Authentication context for a story or step.
/// </summary>
public record AuthContext
{
    /// <summary>
    /// Username to authenticate as.
    /// </summary>
    public required string Username { get; init; }

    /// <summary>
    /// Session name (maps to ContextManager's session parameter).
    /// </summary>
    public string Session { get; init; } = "default";

    /// <summary>
    /// Role for documentation/reporting purposes.
    /// </summary>
    public string? Role { get; init; }
}

/// <summary>
/// Reusable test data profile that steps can reference.
/// </summary>
public record TestDataProfile
{
    /// <summary>
    /// Unique identifier for this data profile.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Human-readable name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Description of what data this profile provides.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Seeding strategy: per-story, per-step, shared, pre-existing.
    /// </summary>
    public string Strategy { get; init; } = "per-story";

    /// <summary>
    /// Data seeder class to invoke (fully qualified name).
    /// </summary>
    public string? SeederClass { get; init; }

    /// <summary>
    /// Data file to load (JSON/YAML path relative to project root).
    /// </summary>
    public string? DataFile { get; init; }

    /// <summary>
    /// Whether to clean up this data after the story/step completes.
    /// </summary>
    public bool Cleanup { get; init; } = true;
}
