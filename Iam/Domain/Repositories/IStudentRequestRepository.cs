using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Iam.Domain.Repositories;

public interface IStudentRequestRepository : IBaseRepository<StudentRequest>
{
    Task<StudentRequest?> FindPendingByStudentIdAsync(StudentId studentId, CancellationToken cancellationToken);

    /// <summary>Most recent request of the student to that psychologist (any status), or null.</summary>
    Task<StudentRequest?> FindLatestAsync(StudentId studentId, PsychologistId psychologistId,
        CancellationToken cancellationToken);

    Task<int> CountPendingByPsychologistIdAsync(PsychologistId psychologistId, CancellationToken cancellationToken);

    /// <summary>Requests (newest first) filtered by student and/or psychologist and optionally by status.</summary>
    Task<IReadOnlyList<StudentRequestView>> FindViewsAsync(StudentId? studentId, PsychologistId? psychologistId,
        EStudentRequestStatus? status, CancellationToken cancellationToken);

    Task<StudentRequestView?> FindViewByIdAsync(StudentRequestId id, CancellationToken cancellationToken);
}
