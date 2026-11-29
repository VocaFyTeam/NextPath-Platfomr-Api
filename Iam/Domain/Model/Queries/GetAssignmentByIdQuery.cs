using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;

public record GetAssignmentByIdQuery(PsychologistStudentAssignmentId Id, Guid RequesterUserId);
