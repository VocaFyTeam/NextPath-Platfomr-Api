namespace VocaFy.NextPath.Platform.Monitoring.Application.Internal.OutboundServices.ACL;

/// <summary>
///     What Monitoring needs from IAM. Ids are the student_id / psychologist_id UUIDs.
/// </summary>
public interface IExternalIamService
{
    Task<bool> ExistsStudentByIdAsync(Guid studentId, CancellationToken cancellationToken);

    Task<bool> ExistsPsychologistByIdAsync(Guid psychologistId, CancellationToken cancellationToken);

    /// <summary>True while the psychologist and the student have an ACTIVE link (accepted request).</summary>
    Task<bool> HasActiveAssignmentAsync(Guid psychologistId, Guid studentId, CancellationToken cancellationToken);

    /// <summary>Students with an ACTIVE assignment (accepted link request) to the psychologist of that IAM user.</summary>
    Task<IReadOnlyList<Guid>> FetchLinkedStudentIdsByPsychologistUserIdAsync(Guid psychologistUserId,
        CancellationToken cancellationToken);
}
