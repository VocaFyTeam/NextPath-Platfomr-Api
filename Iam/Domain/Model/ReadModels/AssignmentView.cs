using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;

/// <summary>Read model of a psychologist-student assignment (active or ended).</summary>
public record AssignmentView(
    Guid Id,
    Guid StudentId,
    Guid PsychologistId,
    Guid? OriginRequestId,
    EAssignmentStatus Status,
    DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt,
    EUserRole? EndedBy,
    string EndReason,
    LinkPartyView Student,
    LinkPartyView Psychologist);
