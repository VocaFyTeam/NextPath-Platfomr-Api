using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Repositories;

public interface IAssessmentVersionRepository : IBaseRepository<AssessmentVersion>
{
    Task<AssessmentVersion?> FindWithQuestionsByIdAsNoTrackingAsync(Guid id, CancellationToken cancellationToken);

    Task<AssessmentVersion?> FindLatestOpenAsync(Guid studentId, Guid vocationalTestId,
        CancellationToken cancellationToken);

    Task<int> CountGeneratedByStudentSinceAsync(Guid studentId, DateTime sinceUtc, CancellationToken cancellationToken);
}
