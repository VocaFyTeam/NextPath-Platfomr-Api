namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <param name="Status">PENDING, ACCEPTED, REJECTED or CANCELLED.</param>
public record StudentRequestResource(
    Guid Id,
    Guid StudentId,
    Guid PsychologistId,
    string Status,
    string Message,
    DateTimeOffset RequestedAt,
    DateTimeOffset? RespondedAt,
    LinkedStudentResource Student,
    LinkedPsychologistResource Psychologist);

/// <summary>Answer of the acceptance: the accepted request and the active assignment it created.</summary>
public record AcceptedStudentRequestResource(StudentRequestResource Request, AssignmentResource Assignment);
