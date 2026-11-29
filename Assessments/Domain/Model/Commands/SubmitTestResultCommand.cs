using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;

public record SubmitTestResultCommand(
    Guid StudentId,
    Guid VocationalTestId,
    ETestResultStatus Status,
    IReadOnlyDictionary<Guid, string> Answers,
    IEnumerable<CareerMatch> CareerMatches,
    Guid? AssessmentVersionId = null);
