using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Iam.Domain.Repositories;

public interface IPsychologistStudentAssignmentRepository : IBaseRepository<PsychologistStudentAssignment>
{
    Task<PsychologistStudentAssignment?> FindActiveByStudentIdAsync(StudentId studentId,
        CancellationToken cancellationToken);

    Task<int> CountActiveByPsychologistIdAsync(PsychologistId psychologistId, CancellationToken cancellationToken);

    /// <summary>Active students per psychologist (psychologists without active students are not in the map).</summary>
    Task<IReadOnlyDictionary<Guid, int>> CountActiveGroupedByPsychologistAsync(CancellationToken cancellationToken);

    Task<bool> ExistsActiveAsync(PsychologistId psychologistId, StudentId studentId,
        CancellationToken cancellationToken);

    /// <summary>Assignments (newest first) filtered by student and/or psychologist and optionally by status.</summary>
    Task<IReadOnlyList<AssignmentView>> FindViewsAsync(StudentId? studentId, PsychologistId? psychologistId,
        EAssignmentStatus? status, CancellationToken cancellationToken);

    Task<AssignmentView?> FindViewByIdAsync(PsychologistStudentAssignmentId id, CancellationToken cancellationToken);
}
