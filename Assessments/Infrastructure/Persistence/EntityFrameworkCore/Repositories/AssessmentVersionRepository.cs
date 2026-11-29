using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VocaFy.NextPath.Platform.Assessments.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class AssessmentVersionRepository(AppDbContext context)
    : BaseRepository<AssessmentVersion>(context), IAssessmentVersionRepository
{
    public async Task<AssessmentVersion?> FindWithQuestionsByIdAsNoTrackingAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var versionId = new AssessmentVersionId(id);
        return await Context.Set<AssessmentVersion>()
            .AsNoTracking()
            .AsSplitQuery()
            .Include(version => version.Questions)
            .FirstOrDefaultAsync(version => version.Id == versionId, cancellationToken);
    }

    public async Task<AssessmentVersion?> FindLatestOpenAsync(Guid studentId, Guid vocationalTestId,
        CancellationToken cancellationToken)
    {
        var testId = new VocationalTestId(vocationalTestId);
        var completedVersionIds = Context.Set<TestResult>()
            .Where(result => result.StudentId == studentId && result.Status == ETestResultStatus.Completed &&
                             result.AssessmentVersionId != null)
            .Select(result => result.AssessmentVersionId);

        return await Context.Set<AssessmentVersion>()
            .AsNoTracking()
            .AsSplitQuery()
            .Include(version => version.Questions)
            .Where(version => version.StudentId == studentId && version.VocationalTestId == testId)
            .Where(version => !completedVersionIds.Contains((AssessmentVersionId?)version.Id))
            .OrderByDescending(version => version.GeneratedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CountGeneratedByStudentSinceAsync(Guid studentId, DateTime sinceUtc,
        CancellationToken cancellationToken)
    {
        return await Context.Set<AssessmentVersion>()
            .CountAsync(version => version.StudentId == studentId && version.Source == EQuestionSource.Generated &&
                                   version.GeneratedAt >= sinceUtc, cancellationToken);
    }
}
