namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;

/// <param name="Description">Public presentation; null keeps the current one.</param>
/// <param name="AvailabilityNote">Published availability; null keeps the current one.</param>
public record UpdatePsychologistCommand(
    Guid PsychologistId,
    Guid RequesterUserId,
    string ProfessionalLicense,
    string Specialty,
    string? Description = null,
    string? AvailabilityNote = null);
