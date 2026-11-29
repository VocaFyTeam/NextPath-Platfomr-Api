namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;

/// <param name="RequesterUserId">Authenticated user; must be a student.</param>
/// <param name="PsychologistId">Psychologist profile the request is sent to.</param>
/// <param name="Message">Optional note for the psychologist (max 500 characters).</param>
public record SendStudentRequestCommand(Guid RequesterUserId, Guid PsychologistId, string? Message);
