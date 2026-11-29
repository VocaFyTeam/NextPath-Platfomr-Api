using VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;

namespace VocaFy.NextPath.Platform.Iam.Application.QueryServices;

/// <summary>Read side of the linking flow. Results are already filtered to what the requester may see.</summary>
public interface ILinkingQueryService
{
    Task<IReadOnlyList<StudentRequestView>> Handle(GetStudentRequestsQuery query, CancellationToken cancellationToken);

    /// <returns>The request, or null when it does not exist or the requester is not one of its parties.</returns>
    Task<StudentRequestView?> Handle(GetStudentRequestByIdQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<AssignmentView>> Handle(GetAssignmentsQuery query, CancellationToken cancellationToken);

    /// <returns>The assignment, or null when it does not exist or the requester is not one of its parties.</returns>
    Task<AssignmentView?> Handle(GetAssignmentByIdQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<PsychologistProfileView>> Handle(GetPsychologistProfilesQuery query,
        CancellationToken cancellationToken);

    Task<PsychologistCapacityView?> Handle(GetPsychologistCapacityQuery query, CancellationToken cancellationToken);

    /// <summary>Used by other bounded contexts (Counseling) through the IAM facade.</summary>
    Task<IReadOnlyList<Guid>> FetchActivePsychologistIdsByStudentId(Guid studentId,
        CancellationToken cancellationToken);

    Task<bool> HasActiveAssignment(Guid psychologistId, Guid studentId, CancellationToken cancellationToken);
}
