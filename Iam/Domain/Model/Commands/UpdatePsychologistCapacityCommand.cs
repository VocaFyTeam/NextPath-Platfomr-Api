namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;

/// <param name="MaxStudents">1 to 50 and not lower than the current active students.</param>
/// <param name="IsAcceptingRequests">false pauses new requests.</param>
public record UpdatePsychologistCapacityCommand(
    Guid PsychologistId,
    Guid RequesterUserId,
    int MaxStudents,
    bool IsAcceptingRequests);
