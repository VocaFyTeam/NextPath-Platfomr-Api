using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;

/// <summary>Students get the requests they sent; psychologists the ones they received.</summary>
public record GetStudentRequestsQuery(Guid RequesterUserId, EStudentRequestStatus? Status);
