namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>Public profile shown in "Buscar psicólogo" (no linking code, no email).</summary>
public record PsychologistProfileResource(
    Guid Id,
    Guid UserId,
    string FirstName,
    string LastName,
    string FullName,
    string ProfessionalLicense,
    string Specialty,
    string Description,
    string AvailabilityNote,
    int MaxStudents,
    int ActiveStudents,
    int AvailableSlots,
    bool IsAcceptingRequests,
    bool IsAvailable);
