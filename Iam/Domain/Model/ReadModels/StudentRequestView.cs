using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;

/// <summary>Request details shown to the student and psychologist.</summary>
public record StudentRequestView(
    Guid Id,
    Guid StudentId,
    Guid PsychologistId,
    EStudentRequestStatus Status,
    string Message,
    DateTimeOffset RequestedAt,
    DateTimeOffset? RespondedAt,
    LinkPartyView Student,
    LinkPartyView Psychologist);
