namespace VocaFy.NextPath.Platform.Iam.Interfaces.Acl;

public interface IIamContextFacade
{
    Task<Guid> FetchPsychologistIdByUserId(Guid userId, CancellationToken cancellationToken);

    Task<Guid> FetchStudentIdByUserId(Guid userId, CancellationToken cancellationToken);

    Task<bool> ExistsPsychologistById(Guid psychologistId, CancellationToken cancellationToken);

    Task<bool> ExistsStudentById(Guid studentId, CancellationToken cancellationToken);

    Task<string> FetchEmailByUserId(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    ///     True when the psychologist and the student have an ACTIVE assignment (accepted request, not ended).
    ///     Other contexts use it to enable messages and sessions only for linked pairs.
    /// </summary>
    Task<bool> HasActiveAssignment(Guid psychologistId, Guid studentId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> FetchLinkedStudentIdsByPsychologistUserId(Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> FetchLinkedPsychologistIdsByStudentId(Guid studentId,
        CancellationToken cancellationToken);
}
