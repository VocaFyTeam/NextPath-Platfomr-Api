using VocaFy.NextPath.Platform.Assessments.Application.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.QueryServices;

public class AssessmentVersionQueryService(
    IAssessmentVersionRepository assessmentVersionRepository,
    IVocationalTestRepository vocationalTestRepository) : IAssessmentVersionQueryService
{
    public async Task<AssessmentQuestionSet?> Handle(GetAssessmentVersionByIdQuery query,
        CancellationToken cancellationToken)
    {
        var version = await assessmentVersionRepository.FindWithQuestionsByIdAsNoTrackingAsync(
            query.AssessmentVersionId, cancellationToken);
        if (version is null) return null;
        var test = await vocationalTestRepository.FindWithQuestionsByIdAsNoTrackingAsync(
            version.VocationalTestId.Value, cancellationToken);
        return test is null ? null : AssessmentQuestionSet.Of(version, test);
    }
}
