using VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;

public class Message : AggregateRoot
{
    public const int MaxTextLength = 4000;
    public const string StudentRole = "student";
    public const string PsychologistRole = "psychologist";

    protected Message()
    {
        SenderRole = string.Empty;
        Text = string.Empty;
    }

    public Message(ConversationId conversationId, string senderRole, string? text, string? attachmentJson) : this()
    {
        Id = MessageId.New();
        ConversationId = conversationId;
        SenderRole = senderRole;
        Text = (text ?? string.Empty).Trim();
        AttachmentJson = attachmentJson;
        SentAt = DateTime.UtcNow;
    }

    public MessageId Id { get; private set; }
    public ConversationId ConversationId { get; private set; }
    public string SenderRole { get; private set; }
    public string Text { get; private set; }
    public string? AttachmentJson { get; private set; }
    public DateTime SentAt { get; private set; }
    public bool Read { get; private set; }

    public static bool IsValidContent(string? text, string? attachmentJson) =>
        (!string.IsNullOrWhiteSpace(text) || !string.IsNullOrWhiteSpace(attachmentJson)) &&
        (text?.Length ?? 0) <= MaxTextLength;
}
