namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <param name="PsychologistId">Psychologist profile id (from GET /api/v1/psychologists).</param>
/// <param name="Message">Optional note for the psychologist (max 500 characters).</param>
public record CreateStudentRequestResource(Guid PsychologistId, string? Message);
