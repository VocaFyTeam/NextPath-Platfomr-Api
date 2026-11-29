using System.Text.Json;

namespace VocaFy.NextPath.Platform.Counseling.Interfaces.Rest.Resources;

public record CreateMessageResource(Guid ConversationId, string? SenderRole, string? Text, DateTime? SentAt,
    bool? Read, JsonElement? Attachment);
