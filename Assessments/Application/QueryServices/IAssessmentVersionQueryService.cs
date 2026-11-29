using VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Application.QueryServices;

public interface IAssessmentVersionQueryService
{
    Task<AssessmentQuestionSet?> Handle(GetAssessmentVersionByIdQuery query, CancellationToken cancellationToken);
}
