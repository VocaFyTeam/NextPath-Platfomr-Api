using VocaFy.NextPath.Platform.VocationalResources.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;

namespace VocaFy.NextPath.Platform.VocationalResources.Application.Internal.OutboundServices;

/// <summary>
///     Outbound service: the only class of this context that talks to IAM (through its ACL facade)
///     and translates the answer into this context's value objects.
/// </summary>
public class ExternalIamService(IIamContextFacade iamContextFacade)
{
    /// <returns>The PsychologistId of the user, or null if the user is not a psychologist.</returns>
    public async Task<PsychologistId?> FetchPsychologistIdByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var psychologistId = await iamContextFacade.FetchPsychologistIdByUserId(userId, cancellationToken);
        return psychologistId == Guid.Empty ? null : new PsychologistId(psychologistId);
    }

    public async Task<IReadOnlyList<PsychologistId>> FetchLinkedPsychologistIdsByUserId(Guid userId,
        CancellationToken cancellationToken)
    {
        var studentId = await iamContextFacade.FetchStudentIdByUserId(userId, cancellationToken);
        if (studentId == Guid.Empty) return [];
        return (await iamContextFacade.FetchLinkedPsychologistIdsByStudentId(studentId, cancellationToken))
            .Select(id => new PsychologistId(id))
            .ToList();
    }
}
