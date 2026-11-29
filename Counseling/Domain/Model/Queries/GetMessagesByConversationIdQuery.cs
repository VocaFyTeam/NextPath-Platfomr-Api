namespace VocaFy.NextPath.Platform.Counseling.Domain.Model.Queries;

public record GetMessagesByConversationIdQuery(Guid UserId, Guid ConversationId);
