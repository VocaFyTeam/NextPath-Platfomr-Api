namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;

/// <summary>Frozen question set of an attempt and how it was produced (source "generated" or "catalog").</summary>
public record AssessmentVersionResource(
    Guid Id,
    Guid TestId,
    string TestVersion,
    string Source,
    string BlueprintCode,
    string BlueprintVersion,
    string PromptVersion,
    string ModelId,
    DateTime GeneratedAt,
    IEnumerable<TestQuestionResource> Questions);
