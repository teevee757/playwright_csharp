// StoryReportGenerator.cs - Generates visual reports of test story execution

using PlaywrightTestFramework.Core.Orchestration.Models;

namespace PlaywrightTestFramework.Core.Orchestration;

/// <summary>
/// Generates visual reports showing test story flow, dependencies, and execution results.
/// Outputs Mermaid diagrams, HTML reports, and JSON summaries.
/// </summary>
public class StoryReportGenerator(ILogger<StoryReportGenerator> logger)
{
    /// <summary>
    /// Execution result for a single step.
    /// </summary>
    public record StepResult
    {
        public required string StoryId { get; init; }
        public required string StepId { get; init; }
        public required StepStatus Status { get; init; }
        public TimeSpan Duration { get; init; }
        public string? ErrorMessage { get; init; }
        public string? ScreenshotPath { get; init; }
    }

    public enum StepStatus
    {
        NotRun,
        Running,
        Passed,
        Failed,
        Skipped
    }

    /// <summary>
    /// Generates a Mermaid flowchart diagram showing the story flow and dependencies.
    /// This can be embedded in markdown reports, GitLab/GitHub PRs, etc.
    /// </summary>
    /// <param name="manifest">The orchestration manifest.</param>
    /// <param name="suiteId">Optional suite to scope the diagram to.</param>
    /// <returns>Mermaid diagram as a string.</returns>
    public string GenerateMermaidDiagram(TestOrchestrationManifest manifest, string? suiteId = null)
    {
        var stories = suiteId is not null
            ? manifest.Stories.Where(s =>
                manifest.Suites.FirstOrDefault(su => su.Id == suiteId)?.Stories.Contains(s.Id) == true).ToList()
            : manifest.Stories;

        var lines = new List<string>
        {
            "```mermaid",
            "flowchart TD"
        };

        // Add story nodes and their steps
        foreach (var story in stories)
        {
            lines.Add($"    subgraph {SanitizeId(story.Id)}[\"{story.Name}\"]");
            lines.Add($"        direction TB");

            for (var i = 0; i < story.Steps.Count; i++)
            {
                var step = story.Steps[i];
                var nodeId = $"{SanitizeId(story.Id)}_{SanitizeId(step.Id)}";
                var dataLabel = step.DataRequirements.Count > 0
                    ? $"<br/>📦 {string.Join(", ", step.DataRequirements)}"
                    : "";
                lines.Add($"        {nodeId}[\"{step.Name}{dataLabel}\"]");

                // Connect to previous step (sequential within story)
                if (i > 0 && step.DependsOn.Count == 0)
                {
                    var prevId = $"{SanitizeId(story.Id)}_{SanitizeId(story.Steps[i - 1].Id)}";
                    lines.Add($"        {prevId} --> {nodeId}");
                }

                // Explicit step dependencies
                foreach (var dep in step.DependsOn)
                {
                    var depId = $"{SanitizeId(story.Id)}_{SanitizeId(dep)}";
                    lines.Add($"        {depId} --> {nodeId}");
                }
            }

            lines.Add($"    end");
        }

        // Add inter-story dependencies
        foreach (var story in stories)
        {
            foreach (var dep in story.DependsOn)
            {
                var depStory = stories.FirstOrDefault(s => s.Id == dep);
                if (depStory is not null && depStory.Steps.Count > 0)
                {
                    var lastStepOfDep = $"{SanitizeId(dep)}_{SanitizeId(depStory.Steps[^1].Id)}";
                    var firstStepOfStory = $"{SanitizeId(story.Id)}_{SanitizeId(story.Steps[0].Id)}";
                    lines.Add($"    {lastStepOfDep} -.->|depends on| {firstStepOfStory}");
                }
            }
        }

        lines.Add("```");

        var diagram = string.Join(Environment.NewLine, lines);
        logger.LogInformation("Generated Mermaid diagram with {StoryCount} stories", stories.Count);
        return diagram;
    }

    /// <summary>
    /// Generates a JSON execution report with results for each step.
    /// </summary>
    /// <param name="manifest">The orchestration manifest.</param>
    /// <param name="results">Step execution results.</param>
    /// <returns>JSON report string.</returns>
    public string GenerateJsonReport(TestOrchestrationManifest manifest, IEnumerable<StepResult> results)
    {
        var resultMap = results.ToDictionary(r => $"{r.StoryId}/{r.StepId}");

        var report = new
        {
            GeneratedAt = DateTime.UtcNow,
            manifest.Version,
            Summary = new
            {
                TotalStories = manifest.Stories.Count,
                TotalSteps = manifest.Stories.Sum(s => s.Steps.Count),
                Passed = resultMap.Values.Count(r => r.Status == StepStatus.Passed),
                Failed = resultMap.Values.Count(r => r.Status == StepStatus.Failed),
                Skipped = resultMap.Values.Count(r => r.Status == StepStatus.Skipped),
                TotalDuration = resultMap.Values.Aggregate(TimeSpan.Zero, (sum, r) => sum + r.Duration)
            },
            Stories = manifest.Stories.Select(story => new
            {
                story.Id,
                story.Name,
                story.Priority,
                story.Tags,
                Status = GetStoryStatus(story, resultMap),
                Duration = story.Steps
                    .Select(s => resultMap.GetValueOrDefault($"{story.Id}/{s.Id}"))
                    .Where(r => r is not null)
                    .Aggregate(TimeSpan.Zero, (sum, r) => sum + r!.Duration),
                Steps = story.Steps.Select(step =>
                {
                    var result = resultMap.GetValueOrDefault($"{story.Id}/{step.Id}");
                    return new
                    {
                        step.Id,
                        step.Name,
                        step.DataRequirements,
                        Status = result?.Status.ToString() ?? "NotRun",
                        Duration = result?.Duration ?? TimeSpan.Zero,
                        Error = result?.ErrorMessage,
                        Screenshot = result?.ScreenshotPath
                    };
                })
            })
        };

        return System.Text.Json.JsonSerializer.Serialize(report, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        });
    }

    /// <summary>
    /// Generates a markdown summary suitable for CI comments (GitHub PR, GitLab MR).
    /// </summary>
    /// <param name="manifest">The orchestration manifest.</param>
    /// <param name="results">Step execution results.</param>
    /// <returns>Markdown report string.</returns>
    public string GenerateMarkdownSummary(TestOrchestrationManifest manifest, IEnumerable<StepResult> results)
    {
        var resultMap = results.ToDictionary(r => $"{r.StoryId}/{r.StepId}");
        var lines = new List<string>
        {
            "## 🎭 Test Story Execution Report",
            "",
            $"| Metric | Value |",
            $"|--------|-------|",
            $"| Stories | {manifest.Stories.Count} |",
            $"| Steps | {manifest.Stories.Sum(s => s.Steps.Count)} |",
            $"| ✅ Passed | {resultMap.Values.Count(r => r.Status == StepStatus.Passed)} |",
            $"| ❌ Failed | {resultMap.Values.Count(r => r.Status == StepStatus.Failed)} |",
            $"| ⏭️ Skipped | {resultMap.Values.Count(r => r.Status == StepStatus.Skipped)} |",
            ""
        };

        foreach (var story in manifest.Stories)
        {
            var storyStatus = GetStoryStatus(story, resultMap);
            var icon = storyStatus switch
            {
                "Passed" => "✅",
                "Failed" => "❌",
                "Skipped" => "⏭️",
                _ => "⬜"
            };

            lines.Add($"### {icon} {story.Name}");
            lines.Add("");
            lines.Add($"Priority: `{story.Priority}` | Tags: {string.Join(", ", story.Tags.Select(t => $"`{t}`"))}");

            if (story.DependsOn.Count > 0)
            {
                lines.Add($"Depends on: {string.Join(", ", story.DependsOn.Select(d => $"`{d}`"))}");
            }

            lines.Add("");
            lines.Add("| Step | Data | Status | Duration |");
            lines.Add("|------|------|--------|----------|");

            foreach (var step in story.Steps)
            {
                var result = resultMap.GetValueOrDefault($"{story.Id}/{step.Id}");
                var stepIcon = result?.Status switch
                {
                    StepStatus.Passed => "✅",
                    StepStatus.Failed => "❌",
                    StepStatus.Skipped => "⏭️",
                    StepStatus.Running => "🔄",
                    _ => "⬜"
                };
                var data = step.DataRequirements.Count > 0
                    ? string.Join(", ", step.DataRequirements)
                    : "-";
                var duration = result?.Duration.TotalSeconds.ToString("F1") + "s" ?? "-";

                lines.Add($"| {stepIcon} {step.Name} | {data} | {result?.Status.ToString() ?? "NotRun"} | {duration} |");
            }

            lines.Add("");
        }

        // Add the Mermaid diagram
        lines.Add("### Flow Diagram");
        lines.Add("");
        lines.Add(GenerateMermaidDiagram(manifest));

        return string.Join(Environment.NewLine, lines);
    }

    private static string GetStoryStatus(TestStoryDefinition story, Dictionary<string, StepResult> resultMap)
    {
        var stepResults = story.Steps
            .Select(s => resultMap.GetValueOrDefault($"{story.Id}/{s.Id}"))
            .ToList();

        if (stepResults.Any(r => r?.Status == StepStatus.Failed))
        {
            return "Failed";
        }

        if (stepResults.All(r => r?.Status == StepStatus.Passed))
        {
            return "Passed";
        }

        if (stepResults.Any(r => r?.Status == StepStatus.Skipped))
        {
            return "Skipped";
        }

        return "NotRun";
    }

    private static string SanitizeId(string id)
    {
        return id.Replace("-", "_").Replace(".", "_").Replace(" ", "_");
    }
}
