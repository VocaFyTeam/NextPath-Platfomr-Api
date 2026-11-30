using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;

public record AssessmentRequester(Guid? PsychologistId, Guid? StudentId);

public class ExternalIamService(IIamContextFacade iamContextFacade)
{
    public async Task<AssessmentRequester> ResolveAsync(Guid? userId, CancellationToken cancellationToken)
    {
        if (userId is null) return new AssessmentRequester(null, null);
        var psychologistId = await iamContextFacade.FetchPsychologistIdByUserId(userId.Value, cancellationToken);
        if (psychologistId != Guid.Empty) return new AssessmentRequester(psychologistId, null);
        var studentId = await iamContextFacade.FetchStudentIdByUserId(userId.Value, cancellationToken);
        return new AssessmentRequester(null, studentId == Guid.Empty ? null : studentId);
    }

    public async Task<IReadOnlyList<Guid>> FetchLinkedStudentIdsByPsychologistUserId(Guid psychologistUserId,
        CancellationToken cancellationToken) =>
        await iamContextFacade.FetchLinkedStudentIdsByPsychologistUserId(psychologistUserId, cancellationToken);

    public async Task<bool> HasActiveAssignment(Guid psychologistId, Guid studentId,
        CancellationToken cancellationToken) =>
        await iamContextFacade.HasActiveAssignment(psychologistId, studentId, cancellationToken);
}
