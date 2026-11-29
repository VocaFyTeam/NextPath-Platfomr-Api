namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;

/// <summary>Capacity indicator of the psychologist panel ("8 de 10 estudiantes").</summary>
public record PsychologistCapacityView(
    Guid PsychologistId,
    int MaxStudents,
    int ActiveStudents,
    int PendingRequests,
    bool IsAcceptingRequests)
{
    public int AvailableSlots => Math.Max(0, MaxStudents - ActiveStudents);
    public bool IsAvailable => IsAcceptingRequests && ActiveStudents < MaxStudents;
}
