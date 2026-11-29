namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>Full profile, only for its owner (it includes the private linking code).</summary>
public record PsychologistResource(
    Guid Id,
    Guid UserId,
    string ProfessionalLicense,
    string Specialty,
    string UniqueLinkingCode,
    string Description,
    string AvailabilityNote,
    int MaxStudents,
    bool IsAcceptingRequests);
