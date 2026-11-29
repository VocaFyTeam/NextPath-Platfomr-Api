using System.Text.Json;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Counseling.Interfaces.Rest.Resources;

namespace VocaFy.NextPath.Platform.Counseling.Interfaces.Rest.Transform;

public static class MessagingResourceAssembler
{
    public static ConversationResource ToResource(Conversation entity) =>
        new(entity.Id.Value, entity.StudentId.Value, entity.StudentName, entity.StudentAvatarUrl,
            entity.PsychologistId.Value, entity.PsychologistName, entity.AvatarUrl);

    public static MessageResource ToResource(Message entity) =>
        new(entity.Id.Value, entity.ConversationId.Value, entity.SenderRole, entity.Text,
            DateTime.SpecifyKind(entity.SentAt, DateTimeKind.Utc), entity.Read,
            entity.AttachmentJson is null ? null : JsonDocument.Parse(entity.AttachmentJson).RootElement.Clone());

    public static StartConversationCommand ToCommand(Guid userId, CreateConversationResource resource) =>
        new(userId, resource.StudentId, resource.StudentName, resource.StudentAvatarUrl, resource.PsychologistId,
            resource.PsychologistName, resource.AvatarUrl);

    public static SendMessageCommand ToCommand(Guid userId, CreateMessageResource resource) =>
        new(userId, resource.ConversationId, resource.Text,
            resource.Attachment is { ValueKind: JsonValueKind.Object } attachment ? attachment.GetRawText() : null);
}
