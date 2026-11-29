namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;

public record DraftChatMessageResource(string Role, string Text);

public record GenerateTestDraftResource(
    Guid? DraftId,
    string Objective,
    string? InterestArea,
    int QuestionCount,
    string? Characteristics,
    IEnumerable<DraftChatMessageResource>? Conversation);

public record DraftOptionResource(string Text, string Area);

public record DraftQuestionResource(string Text, IEnumerable<DraftOptionResource>? Options);

public record UpdateTestDraftResource(
    string Title,
    string? Description,
    string? Instructions,
    int DurationMinutes,
    string? ResultsGuide,
    IEnumerable<DraftQuestionResource>? Questions);

public record PublishVocationalTestResource(IEnumerable<Guid>? StudentIds);

public record TestDraftResource(
    VocationalTestResource Test,
    IEnumerable<TestQuestionResource> Questions,
    string? AssistantMessage = null);
