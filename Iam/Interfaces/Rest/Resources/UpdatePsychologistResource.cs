namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <param name="Description">Public presentation shown to students (optional; null keeps the current one).</param>
/// <param name="AvailabilityNote">Published availability (optional; null keeps the current one).</param>
public record UpdatePsychologistResource(
    string ProfessionalLicense,
    string Specialty,
    string? Description = null,
    string? AvailabilityNote = null);
