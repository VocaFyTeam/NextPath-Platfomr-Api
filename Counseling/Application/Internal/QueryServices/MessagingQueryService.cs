using VocaFy.NextPath.Platform.Counseling.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Counseling.Application.QueryServices;
using VocaFy.NextPath.Platform.Counseling.Domain.Model;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Counseling.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Application.Model;

namespace VocaFy.NextPath.Platform.Counseling.Application.Internal.QueryServices;

public class MessagingQueryService(
    IConversationRepository conversationRepository,
    IMessageRepository messageRepository,
    ExternalIamService iamService) : IMessagingQueryService
{
    public async Task<Result<IEnumerable<Conversation>>> Handle(GetConversationsQuery query,
        CancellationToken cancellationToken)
    {
        var participant = await MessagingParticipant.ResolveAsync(iamService, query.UserId, cancellationToken);
        if (!participant.IsKnown)
            return Result<IEnumerable<Conversation>>.Failure(CounselingError.NotConversationParticipant,
                "Only students and psychologists have conversations.");

        var studentId = participant.StudentId ?? (query.StudentId is null ? null : new StudentId(query.StudentId.Value));
        var psychologistId = participant.PsychologistId ??
                             (query.PsychologistId is null ? null : new PsychologistId(query.PsychologistId.Value));
        if ((participant.StudentId is not null && query.StudentId is not null &&
             query.StudentId != participant.StudentId.Value.Value) ||
            (participant.PsychologistId is not null && query.PsychologistId is not null &&
             query.PsychologistId != participant.PsychologistId.Value.Value))
            return Result<IEnumerable<Conversation>>.Success([]);

        return Result<IEnumerable<Conversation>>.Success(
            await conversationRepository.FindAllAsync(studentId, psychologistId, cancellationToken));
    }

    public async Task<Result<IEnumerable<Message>>> Handle(GetMessagesByConversationIdQuery query,
        CancellationToken cancellationToken)
    {
        var conversation = await conversationRepository.FindByIdAsNoTrackingAsync(
            new ConversationId(query.ConversationId), cancellationToken);
        if (conversation is null)
            return Result<IEnumerable<Message>>.Failure(CounselingError.ConversationNotFound,
                "The conversation was not found.");

        var participant = await MessagingParticipant.ResolveAsync(iamService, query.UserId, cancellationToken);
        if (!conversation.HasParticipant(participant.PsychologistId, participant.StudentId))
            return Result<IEnumerable<Message>>.Failure(CounselingError.NotConversationParticipant,
                "You do not participate in this conversation.");

        return Result<IEnumerable<Message>>.Success(
            await messageRepository.FindByConversationIdAsync(conversation.Id, cancellationToken));
    }
}
