using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;

namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Transform;

public static class TestDraftAssembler
{
    public static GenerateTestDraftCommand ToCommand(Guid userId, GenerateTestDraftResource resource) =>
        new(userId, resource.DraftId, new TestDraftBrief(resource.Objective ?? string.Empty, resource.InterestArea,
            resource.QuestionCount, resource.Characteristics,
            (resource.Conversation ?? []).TakeLast(20)
            .Select(message => new DraftChatMessage(message.Role ?? "user", message.Text ?? string.Empty))
            .ToList(), null));

    public static UpdateTestDraftCommand ToCommand(Guid userId, Guid testId, UpdateTestDraftResource resource) =>
        new(userId, testId, TestDraftContent.Create(resource.Title, resource.Description, resource.Instructions,
            resource.DurationMinutes, resource.ResultsGuide,
            (resource.Questions ?? []).Select(question => (question.Text,
                (question.Options ?? []).Select(option => (option.Text,
                    AssessmentsEnumParser.ToDimension(option.Area) ?? EAffinityDimension.Social))))));

    public static TestDraftResource ToResource(VocationalTest test, string? assistantMessage = null) =>
        new(VocationalTestResourceFromEntityAssembler.ToResourceFromEntity(test),
            test.OrderedQuestions.Select(question =>
                TestQuestionResourceFromEntityAssembler.ToResourceFromEntity(question, test.Id.Value)),
            assistantMessage);
}
