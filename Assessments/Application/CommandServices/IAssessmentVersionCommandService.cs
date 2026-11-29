using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Application.Model;

namespace VocaFy.NextPath.Platform.Assessments.Application.CommandServices;

public interface IAssessmentVersionCommandService
{
    Task<Result<AssessmentQuestionSet>> Handle(StartAssessmentCommand command, CancellationToken cancellationToken);
}
