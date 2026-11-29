using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;

namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Transform;

public static class AssessmentVersionResourceFromEntityAssembler
{
    public static AssessmentVersionResource ToResourceFromEntity(AssessmentQuestionSet questionSet)
    {
        ArgumentNullException.ThrowIfNull(questionSet);
        var version = questionSet.Version;
        var testId = version.VocationalTestId.Value;
        return new AssessmentVersionResource(
            version.Id.Value,
            testId,
            version.TestVersion,
            AssessmentsEnumParser.ToText(version.Source),
            version.BlueprintCode,
            version.BlueprintVersion,
            version.PromptVersion,
            version.ModelId,
            version.GeneratedAt,
            questionSet.Questions.Select(question =>
                TestQuestionResourceFromEntityAssembler.ToResourceFromEntity(question, testId)));
    }
}
