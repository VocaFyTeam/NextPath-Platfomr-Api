namespace VocaFy.NextPath.Platform.Tasks.Interfaces.Rest.Resources;

public record VocationalProgressResource(
    Guid StudentId,
    int Percentage,
    int CompletedTests,
    int TotalTests,
    int CompletedTasks,
    int TotalTasks,
    int Favorites);
