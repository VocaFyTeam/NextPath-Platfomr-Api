using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;

public record UpdateTestResultCommand(
    Guid TestResultId,
    ETestResultStatus Status,
    IReadOnlyDictionary<Guid, string> Answers,
    IEnumerable<CareerMatch> CareerMatches,
    Guid? AssessmentVersionId = null);
