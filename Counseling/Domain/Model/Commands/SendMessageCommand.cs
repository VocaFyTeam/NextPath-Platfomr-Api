namespace VocaFy.NextPath.Platform.Counseling.Domain.Model.Commands;

public record SendMessageCommand(Guid UserId, Guid ConversationId, string? Text, string? AttachmentJson);
