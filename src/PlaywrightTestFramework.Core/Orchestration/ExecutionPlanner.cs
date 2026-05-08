// ExecutionPlanner.cs - Resolves execution order from the orchestration manifest

using PlaywrightTestFramework.Core.Orchestration.Models;

namespace PlaywrightTestFramework.Core.Orchestration;

/// <summary>
/// Resolves the dependency graph and produces an ordered execution plan.
/// This plan is what the test runner (NUnit/Reqnroll) uses to determine test order.
/// </summary>
public class ExecutionPlanner(ILogger<ExecutionPlanner> logger)
{
    /// <summary>
    /// Represents a resolved execution plan ready for the test runner.
    /// </summary>
    public record ExecutionPlan
    {
        /// <summary>
        /// Ordered list of execution groups. Groups run sequentially;
        /// stories within a group can run in parallel if they have no dependencies on each other.
        /// </summary>
        public List<ExecutionGroup> Groups { get; init; } = [];

        /// <summary>
        /// Total number of stories in the plan.
        /// </summary>
        public int TotalStories => Groups.Sum(g => g.Stories.Count);

        /// <summary>
        /// Total number of steps across all stories.
        /// </summary>
        public int TotalSteps => Groups.Sum(g => g.Stories.Sum(s => s.Steps.Count));
    }

    /// <summary>
    /// A group of stories that can execute in the same wave.
    /// Stories within a group have all their dependencies satisfied by previous groups.
    /// </summary>
    public record ExecutionGroup
    {
        /// <summary>
        /// Execution order (0-based).
        /// </summary>
        public int Order { get; init; }

        /// <summary>
        /// Stories in this group (can run in parallel).
        /// </summary>
        public List<TestStoryDefinition> Stories { get; init; } = [];

        /// <summary>
        /// Whether stories in this group can run in parallel.
        /// </summary>
        public bool Parallelizable { get; init; } = true;
    }

    /// <summary>
    /// Creates an execution plan for a specific suite.
    /// </summary>
    /// <param name="manifest">The full orchestration manifest.</param>
    /// <param name="suiteId">The suite to plan execution for.</param>
    /// <returns>An ordered execution plan.</returns>
    public ExecutionPlan PlanForSuite(TestOrchestrationManifest manifest, string suiteId)
    {
        var suite = manifest.Suites.FirstOrDefault(s => s.Id == suiteId)
            ?? throw new InvalidOperationException($"Suite '{suiteId}' not found in manifest");

        var stories = manifest.Stories
            .Where(s => suite.Stories.Contains(s.Id))
            .ToList();

        logger.LogInformation(
            "Planning execution for suite '{SuiteId}' with {Count} stories, strategy: {Strategy}",
            suiteId, stories.Count, suite.ExecutionStrategy);

        return suite.ExecutionStrategy switch
        {
            "sequential" => PlanSequential(stories),
            "parallel" => PlanParallel(stories),
            _ => PlanDependencyOrdered(stories)
        };
    }

    /// <summary>
    /// Creates an execution plan for specific stories (by ID or tag filter).
    /// </summary>
    /// <param name="manifest">The full orchestration manifest.</param>
    /// <param name="tags">Tags to filter stories by. Null means all stories.</param>
    /// <returns>An ordered execution plan.</returns>
    public ExecutionPlan PlanByTags(TestOrchestrationManifest manifest, IEnumerable<string>? tags = null)
    {
        var stories = manifest.Stories;

        if (tags is not null)
        {
            var tagSet = tags.ToHashSet(StringComparer.OrdinalIgnoreCase);
            stories = stories
                .Where(s => s.Tags.Any(t => tagSet.Contains(t)))
                .ToList();
        }

        logger.LogInformation("Planning execution for {Count} stories by dependency order", stories.Count);

        return PlanDependencyOrdered(stories);
    }

    /// <summary>
    /// Resolves stories into dependency-ordered execution groups using topological sort.
    /// </summary>
    private ExecutionPlan PlanDependencyOrdered(List<TestStoryDefinition> stories)
    {
        var storyMap = stories.ToDictionary(s => s.Id);
        var inDegree = stories.ToDictionary(s => s.Id, _ => 0);

        // Calculate in-degrees (only for dependencies within this set)
        foreach (var story in stories)
        {
            foreach (var dep in story.DependsOn.Where(d => storyMap.ContainsKey(d)))
            {
                inDegree[story.Id]++;
            }
        }

        var groups = new List<ExecutionGroup>();
        var resolved = new HashSet<string>();
        var order = 0;

        while (resolved.Count < stories.Count)
        {
            // Find all stories whose dependencies are satisfied
            var ready = stories
                .Where(s => !resolved.Contains(s.Id))
                .Where(s => s.DependsOn
                    .Where(d => storyMap.ContainsKey(d))
                    .All(d => resolved.Contains(d)))
                .ToList();

            if (ready.Count == 0)
            {
                // Remaining stories have unresolvable dependencies (outside this set)
                var remaining = stories.Where(s => !resolved.Contains(s.Id)).ToList();
                logger.LogWarning(
                    "Cannot resolve dependencies for {Count} stories, adding as final group",
                    remaining.Count);
                groups.Add(new ExecutionGroup
                {
                    Order = order,
                    Stories = remaining,
                    Parallelizable = false
                });
                break;
            }

            groups.Add(new ExecutionGroup
            {
                Order = order++,
                Stories = ready,
                Parallelizable = ready.Count > 1
            });

            foreach (var story in ready)
            {
                resolved.Add(story.Id);
            }
        }

        var plan = new ExecutionPlan { Groups = groups };

        logger.LogInformation(
            "Execution plan: {GroupCount} groups, {StoryCount} stories, {StepCount} total steps",
            plan.Groups.Count, plan.TotalStories, plan.TotalSteps);

        return plan;
    }

    /// <summary>
    /// Plans all stories sequentially (one at a time, in list order).
    /// </summary>
    private static ExecutionPlan PlanSequential(List<TestStoryDefinition> stories)
    {
        return new ExecutionPlan
        {
            Groups = stories.Select((s, i) => new ExecutionGroup
            {
                Order = i,
                Stories = [s],
                Parallelizable = false
            }).ToList()
        };
    }

    /// <summary>
    /// Plans all stories in parallel (single group, all at once).
    /// </summary>
    private static ExecutionPlan PlanParallel(List<TestStoryDefinition> stories)
    {
        return new ExecutionPlan
        {
            Groups =
            [
                new ExecutionGroup
                {
                    Order = 0,
                    Stories = stories,
                    Parallelizable = true
                }
            ]
        };
    }
}
