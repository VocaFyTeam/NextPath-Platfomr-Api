namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;

/// <summary>Public profile of a psychologist plus its current load (for the student directory).</summary>
public record PsychologistProfileView(
    Guid PsychologistId,
    Guid UserId,
    string FirstName,
    string LastName,
    string ProfessionalLicense,
    string Specialty,
    string Description,
    string AvailabilityNote,
    int MaxStudents,
    bool IsAcceptingRequests,
    int ActiveStudents)
{
    public string FullName => $"{FirstName} {LastName}".Trim();
    public int AvailableSlots => Math.Max(0, MaxStudents - ActiveStudents);
    public bool IsAvailable => IsAcceptingRequests && ActiveStudents < MaxStudents;
}
