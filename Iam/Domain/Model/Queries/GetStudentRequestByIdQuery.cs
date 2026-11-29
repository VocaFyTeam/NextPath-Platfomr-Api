using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;

/// <summary>Only the student who sent it or the psychologist who received it can read it.</summary>
public record GetStudentRequestByIdQuery(StudentRequestId Id, Guid RequesterUserId);
