namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <param name="Status">ACTIVE or ENDED.</param>
/// <param name="EndedBy">student or psychologist (null while active).</param>
public record AssignmentResource(
    Guid Id,
    Guid StudentId,
    Guid PsychologistId,
    Guid? OriginRequestId,
    string Status,
    DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt,
    string? EndedBy,
    string EndReason,
    LinkedStudentResource Student,
    LinkedPsychologistResource Psychologist);
