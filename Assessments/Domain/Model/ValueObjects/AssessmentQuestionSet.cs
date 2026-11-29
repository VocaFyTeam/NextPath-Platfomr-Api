using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

public record AssessmentQuestionSet(AssessmentVersion Version, IReadOnlyList<TestQuestion> Questions)
{
    public static AssessmentQuestionSet Of(AssessmentVersion version, VocationalTest test) =>
        new(version, version.QuestionsOf(test).ToList());
}
