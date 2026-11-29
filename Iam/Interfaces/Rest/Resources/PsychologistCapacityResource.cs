namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>Capacity indicator of the psychologist panel: ActiveStudents of MaxStudents.</summary>
public record PsychologistCapacityResource(
    Guid PsychologistId,
    int MaxStudents,
    int ActiveStudents,
    int AvailableSlots,
    int PendingRequests,
    bool IsAcceptingRequests,
    bool IsAvailable);
