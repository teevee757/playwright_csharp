// OrchestrationHooks.cs - Reqnroll hooks that integrate YAML orchestration with test execution

using Microsoft.Extensions.Logging.Abstractions;
using PlaywrightTestFramework.Core.Orchestration;
using PlaywrightTestFramework.Core.Orchestration.Models;
using System.Collections.Concurrent;

namespace PlaywrightTestFramework.Tests.BDD.Hooks;

/// <summary>
/// Reqnroll hooks that load the orchestration manifest and enforce execution order,
/// dependencies, data seeding, and auth context for each scenario.
/// </summary>
[Binding]
public class OrchestrationHooks
{
    private static TestOrchestrationManifest? _manifest;
    private static ExecutionPlanner.ExecutionPlan? _plan;
    private static readonly ConcurrentDictionary<string, StoryReportGenerator.StepResult> _results = new();
    private static readonly ConcurrentDictionary<string, bool> _storyStatus = new();
    private static string _activeSuite = "regression";

    /// <summary>
    /// Loads the orchestration manifest and resolves the execution plan once before all tests.
    /// </summary>
    [BeforeTestRun]
    public static void LoadOrchestrationManifest()
    {
        var logger = NullLogger<ManifestLoader>.Instance;
        var plannerLogger = NullLogger<ExecutionPlanner>.Instance;

        var loader = new ManifestLoader(logger);
        var planner = new ExecutionPlanner(plannerLogger);

        // Determine which suite to run from environment variable
        _activeSuite = Environment.GetEnvironmentVariable("TEST_SUITE") ?? "regression";

        // Load manifests from the orchestration directory
        var orchestrationDir = FindOrchestrationDirectory();

        if (orchestrationDir is not null && Directory.Exists(orchestrationDir))
        {
            _manifest = loader.LoadFromDirectory(orchestrationDir);
            _plan = planner.PlanForSuite(_manifest, _activeSuite);
        }
    }

    /// <summary>
    /// Before each scenario, check if it's part of the orchestration plan.
    /// If so, validate dependencies and set up data/auth context.
    /// </summary>
    [BeforeScenario]
    public void BeforeScenario(ScenarioContext scenarioContext, FeatureContext featureContext)
    {
        if (_manifest is null || _plan is null)
            return;

        var scenarioRef = BuildScenarioRef(featureContext, scenarioContext);
        var (story, step) = FindStepByScenario(scenarioRef);

        if (story is null || step is null)
            return;

        // Store orchestration context for use in step definitions
        scenarioContext.Set(story, "OrchestrationStory");
        scenarioContext.Set(step, "OrchestrationStep");

        // Check if story dependencies have passed
        foreach (var dep in story.DependsOn)
        {
            if (_storyStatus.TryGetValue(dep, out var passed) && !passed)
            {
                Assert.Ignore($"Skipped: dependency story '{dep}' failed");
            }

            if (!_storyStatus.ContainsKey(dep))
            {
                Assert.Ignore($"Skipped: dependency story '{dep}' has not run yet");
            }
        }

        // Check step-level dependencies within the story
        foreach (var depStepId in step.DependsOn)
        {
            var resultKey = $"{story.Id}/{depStepId}";
            if (_results.TryGetValue(resultKey, out var depResult) &&
                depResult.Status == StoryReportGenerator.StepStatus.Failed)
            {
                if (story.OnFailure == "stop-story")
                {
                    Assert.Ignore($"Skipped: prior step '{depStepId}' failed in story '{story.Id}'");
                }
            }
        }
    }

    /// <summary>
    /// After each scenario, record the result for dependency tracking and reporting.
    /// </summary>
    [AfterScenario]
    public void AfterScenario(ScenarioContext scenarioContext, FeatureContext featureContext)
    {
        if (_manifest is null)
            return;

        var scenarioRef = BuildScenarioRef(featureContext, scenarioContext);
        var (story, step) = FindStepByScenario(scenarioRef);

        if (story is null || step is null)
            return;

        var status = scenarioContext.TestError is null
            ? StoryReportGenerator.StepStatus.Passed
            : StoryReportGenerator.StepStatus.Failed;

        var result = new StoryReportGenerator.StepResult
        {
            StoryId = story.Id,
            StepId = step.Id,
            Status = status,
            Duration = TimeSpan.Zero, // NUnit tracks this separately
            ErrorMessage = scenarioContext.TestError?.Message,
            ScreenshotPath = null
        };

        _results.TryAdd($"{story.Id}/{step.Id}", result);

        // Update story status — mark failed if any step fails
        if (status == StoryReportGenerator.StepStatus.Failed)
        {
            _storyStatus[story.Id] = false;
        }
        else
        {
            // Mark as passed only if not already marked as failed
            _storyStatus.TryAdd(story.Id, true);
        }
    }

    /// <summary>
    /// After all tests, generate the orchestration report.
    /// </summary>
    [AfterTestRun]
    public static void GenerateOrchestrationReport()
    {
        if (_manifest is null)
            return;

        var reportLogger = NullLogger<StoryReportGenerator>.Instance;
        var generator = new StoryReportGenerator(reportLogger);

        // Generate markdown report
        var markdown = generator.GenerateMarkdownSummary(_manifest, _results.Values);
        var reportDir = Path.Combine("TestResults", "orchestration");
        Directory.CreateDirectory(reportDir);
        File.WriteAllText(Path.Combine(reportDir, "story-report.md"), markdown);

        // Generate JSON report
        var json = generator.GenerateJsonReport(_manifest, _results.Values);
        File.WriteAllText(Path.Combine(reportDir, "story-report.json"), json);
    }

    /// <summary>
    /// Builds a scenario reference string matching the YAML format:
    /// "Features/Path/File.feature::Scenario Name"
    /// </summary>
    private static string BuildScenarioRef(FeatureContext featureContext, ScenarioContext scenarioContext)
    {
        var featureFile = featureContext.FeatureInfo.FolderPath is not null
            ? Path.Combine(featureContext.FeatureInfo.FolderPath, $"{featureContext.FeatureInfo.Title}.feature")
            : $"{featureContext.FeatureInfo.Title}.feature";

        return $"{featureFile}::{scenarioContext.ScenarioInfo.Title}";
    }

    /// <summary>
    /// Finds the story and step that correspond to a given scenario reference.
    /// </summary>
    private static (TestStoryDefinition? Story, TestStepDefinition? Step) FindStepByScenario(string scenarioRef)
    {
        if (_manifest is null)
            return (null, null);

        foreach (var story in _manifest.Stories)
        {
            foreach (var step in story.Steps)
            {
                if (step.Scenario is not null &&
                    scenarioRef.Contains(step.Scenario, StringComparison.OrdinalIgnoreCase))
                {
                    return (story, step);
                }
            }
        }

        return (null, null);
    }

    /// <summary>
    /// Finds the orchestration config directory by walking up from the test output directory.
    /// </summary>
    private static string? FindOrchestrationDirectory()
    {
        var dir = Directory.GetCurrentDirectory();

        // Walk up looking for config/orchestration
        for (var i = 0; i < 6; i++)
        {
            var candidate = Path.Combine(dir, "config", "orchestration");
            if (Directory.Exists(candidate))
                return candidate;

            var parent = Directory.GetParent(dir);
            if (parent is null)
                break;
            dir = parent.FullName;
        }

        return null;
    }
}
