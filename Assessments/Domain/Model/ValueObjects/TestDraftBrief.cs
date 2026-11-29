namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

public record DraftChatMessage(string Role, string Text);

public record TestDraftBrief(
    string Objective,
    string? InterestArea,
    int QuestionCount,
    string? Characteristics,
    IReadOnlyList<DraftChatMessage> Conversation,
    TestDraftContent? CurrentDraft);
