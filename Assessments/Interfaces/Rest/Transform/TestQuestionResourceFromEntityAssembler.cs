using VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;

namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Transform;

public static class TestQuestionResourceFromEntityAssembler
{
    public static TestQuestionResource ToResourceFromEntity(TestQuestion entity) =>
        ToResourceFromEntity(entity, entity.VocationalTestId?.Value ?? Guid.Empty);

    /// <summary>Generated questions have no catalog owner, so the test id comes from their version.</summary>
    public static TestQuestionResource ToResourceFromEntity(TestQuestion entity, Guid testId)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new TestQuestionResource(
            entity.Id.Value,
            testId,
            entity.Order,
            AssessmentsEnumParser.ToText(entity.Type),
            entity.Text,
            entity.Area is null ? null : AssessmentsEnumParser.ToText(entity.Area.Value),
            entity.Placeholder,
            entity.Options.Select(option => new QuestionOptionResource(
                option.Code, option.Text, AssessmentsEnumParser.ToText(option.Area))));
    }
}
