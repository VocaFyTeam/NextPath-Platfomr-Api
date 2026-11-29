using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;

/// <summary>Students get their assignments (history included); psychologists their students.</summary>
public record GetAssignmentsQuery(Guid RequesterUserId, EAssignmentStatus? Status);
