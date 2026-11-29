using VocaFy.NextPath.Platform.Tasks.Application.QueryServices;
using VocaFy.NextPath.Platform.Tasks.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Tasks.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Tasks.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Tasks.Domain.Repositories;
using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;

namespace VocaFy.NextPath.Platform.Tasks.Application.Internal.QueryServices;

public class StudentTaskQueryService(IStudentTaskRepository studentTaskRepository,
    IIamContextFacade iamContextFacade) : IStudentTaskQueryService
{
    public async Task<IEnumerable<StudentTask>> Handle(GetTasksOfLinkedStudentsQuery query,
        CancellationToken cancellationToken)
    {
        var studentIds = await iamContextFacade.FetchLinkedStudentIdsByPsychologistUserId(
            query.PsychologistUserId, cancellationToken);
        return await studentTaskRepository.FindByStudentIdsAsync(
            studentIds.Select(id => new StudentId(id)).ToList(), cancellationToken);
    }

    public async Task<IEnumerable<StudentTask>> Handle(GetStudentTasksByStudentIdQuery query,
        CancellationToken cancellationToken)
    {
        return await studentTaskRepository.FindByStudentIdAsync(query.StudentId, cancellationToken);
    }

    public async Task<StudentTask?> Handle(GetStudentTaskByIdQuery query, CancellationToken cancellationToken)
    {
        return await studentTaskRepository.FindByStudentTaskIdAsNoTrackingAsync(query.StudentTaskId,
            cancellationToken);
    }
}
