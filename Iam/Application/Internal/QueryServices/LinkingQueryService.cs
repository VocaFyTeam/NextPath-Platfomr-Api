using VocaFy.NextPath.Platform.Iam.Application.QueryServices;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Iam.Application.Internal.QueryServices;

public class LinkingQueryService(
    IStudentRepository studentRepository,
    IPsychologistRepository psychologistRepository,
    IStudentRequestRepository studentRequestRepository,
    IPsychologistStudentAssignmentRepository assignmentRepository)
    : ILinkingQueryService
{
    public async Task<IReadOnlyList<StudentRequestView>> Handle(GetStudentRequestsQuery query,
        CancellationToken cancellationToken)
    {
        var (studentId, psychologistId) = await ResolveRequesterAsync(query.RequesterUserId, cancellationToken);
        if (studentId is null && psychologistId is null) return [];
        return await studentRequestRepository.FindViewsAsync(studentId, psychologistId, query.Status,
            cancellationToken);
    }

    public async Task<StudentRequestView?> Handle(GetStudentRequestByIdQuery query,
        CancellationToken cancellationToken)
    {
        var view = await studentRequestRepository.FindViewByIdAsync(query.Id, cancellationToken);
        if (view is null) return null;
        return IsParty(query.RequesterUserId, view.Student, view.Psychologist) ? view : null;
    }

    public async Task<IReadOnlyList<AssignmentView>> Handle(GetAssignmentsQuery query,
        CancellationToken cancellationToken)
    {
        var (studentId, psychologistId) = await ResolveRequesterAsync(query.RequesterUserId, cancellationToken);
        if (studentId is null && psychologistId is null) return [];
        return await assignmentRepository.FindViewsAsync(studentId, psychologistId, query.Status, cancellationToken);
    }

    public async Task<AssignmentView?> Handle(GetAssignmentByIdQuery query, CancellationToken cancellationToken)
    {
        var view = await assignmentRepository.FindViewByIdAsync(query.Id, cancellationToken);
        if (view is null) return null;
        return IsParty(query.RequesterUserId, view.Student, view.Psychologist) ? view : null;
    }

    public async Task<IReadOnlyList<PsychologistProfileView>> Handle(GetPsychologistProfilesQuery query,
        CancellationToken cancellationToken)
    {
        var activeStudents = await assignmentRepository.CountActiveGroupedByPsychologistAsync(cancellationToken);
        var profiles = await psychologistRepository.FindProfilesAsync(activeStudents, cancellationToken);
        return query.OnlyAvailable ? profiles.Where(profile => profile.IsAvailable).ToList() : profiles;
    }

    public async Task<PsychologistCapacityView?> Handle(GetPsychologistCapacityQuery query,
        CancellationToken cancellationToken)
    {
        var psychologist = await psychologistRepository.FindByIdAsNoTrackingAsync(query.PsychologistId,
            cancellationToken);
        if (psychologist is null) return null;

        var activeStudents = await assignmentRepository.CountActiveByPsychologistIdAsync(psychologist.Id,
            cancellationToken);
        var pendingRequests = await studentRequestRepository.CountPendingByPsychologistIdAsync(psychologist.Id,
            cancellationToken);
        return new PsychologistCapacityView(psychologist.Id.Value, psychologist.MaxStudents, activeStudents,
            pendingRequests, psychologist.IsAcceptingRequests);
    }

    public async Task<IReadOnlyList<Guid>> FetchActivePsychologistIdsByStudentId(Guid studentId,
        CancellationToken cancellationToken) =>
        (await assignmentRepository.FindViewsAsync(new StudentId(studentId), null, EAssignmentStatus.Active,
            cancellationToken))
        .Select(assignment => assignment.PsychologistId)
        .Distinct()
        .ToList();

    public async Task<bool> HasActiveAssignment(Guid psychologistId, Guid studentId,
        CancellationToken cancellationToken) =>
        await assignmentRepository.ExistsActiveAsync(new PsychologistId(psychologistId), new StudentId(studentId),
            cancellationToken);

    private static bool IsParty(Guid userId, LinkPartyView student, LinkPartyView psychologist) =>
        student.UserId == userId || psychologist.UserId == userId;

    private async Task<(StudentId? studentId, PsychologistId? psychologistId)> ResolveRequesterAsync(Guid userId,
        CancellationToken cancellationToken)
    {
        var student = await studentRepository.FindByUserIdAsync(new UserId(userId), cancellationToken);
        if (student is not null) return (student.Id, null);
        var psychologist = await psychologistRepository.FindByUserIdAsync(new UserId(userId), cancellationToken);
        return psychologist is not null ? (null, psychologist.Id) : (null, null);
    }
}
