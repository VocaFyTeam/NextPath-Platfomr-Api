using VocaFy.NextPath.Platform.Counseling.Application.CommandServices;
using VocaFy.NextPath.Platform.Counseling.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Counseling.Domain.Model;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Counseling.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Application.Model;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Counseling.Application.Internal.CommandServices;

public class MessagingCommandService(
    IConversationRepository conversationRepository,
    IMessageRepository messageRepository,
    ExternalIamService iamService,
    IUnitOfWork unitOfWork) : IMessagingCommandService
{
    public async Task<Result<Conversation>> Handle(StartConversationCommand command,
        CancellationToken cancellationToken)
    {
        var participant = await MessagingParticipant.ResolveAsync(iamService, command.UserId, cancellationToken);
        if (!participant.IsKnown)
            return Result<Conversation>.Failure(CounselingError.NotConversationParticipant,
                "Only students and psychologists can start conversations.");

        var studentId = new StudentId(command.StudentId);
        var psychologistId = new PsychologistId(command.PsychologistId);
        if (!participant.HasParticipantIds(psychologistId, studentId))
            return Result<Conversation>.Failure(CounselingError.NotConversationParticipant,
                "You can only start conversations in which you participate.");

        var existing = await conversationRepository.FindByParticipantsAsync(studentId, psychologistId,
            cancellationToken);
        if (existing is not null) return Result<Conversation>.Success(existing);

        if (!await iamService.HasActiveAssignment(psychologistId, studentId, cancellationToken))
            return Result<Conversation>.Failure(CounselingError.StudentNotLinked,
                "Messages are only enabled for a student and psychologist with an active assignment.");

        if (string.IsNullOrWhiteSpace(command.StudentName) || string.IsNullOrWhiteSpace(command.PsychologistName))
            return Result<Conversation>.Failure(CounselingError.InvalidMessage,
                "studentName and psychologistName are required.");

        var conversation = new Conversation(studentId, Truncate(command.StudentName, Conversation.MaxNameLength),
            Truncate(command.StudentAvatarUrl, Conversation.MaxUrlLength), psychologistId,
            Truncate(command.PsychologistName, Conversation.MaxNameLength),
            Truncate(command.AvatarUrl, Conversation.MaxUrlLength));
        await conversationRepository.AddAsync(conversation, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Conversation>.Success(conversation);
    }

    public async Task<Result<Message>> Handle(SendMessageCommand command, CancellationToken cancellationToken)
    {
        if (!Message.IsValidContent(command.Text, command.AttachmentJson))
            return Result<Message>.Failure(CounselingError.InvalidMessage,
                $"The message needs text (max {Message.MaxTextLength} characters) or an attachment.");

        var conversation = await conversationRepository.FindByIdAsNoTrackingAsync(
            new ConversationId(command.ConversationId), cancellationToken);
        if (conversation is null)
            return Result<Message>.Failure(CounselingError.ConversationNotFound, "The conversation was not found.");

        var participant = await MessagingParticipant.ResolveAsync(iamService, command.UserId, cancellationToken);
        if (!conversation.HasParticipant(participant.PsychologistId, participant.StudentId))
            return Result<Message>.Failure(CounselingError.NotConversationParticipant,
                "You do not participate in this conversation.");

        if (!await iamService.HasActiveAssignment(conversation.PsychologistId, conversation.StudentId,
                cancellationToken))
            return Result<Message>.Failure(CounselingError.StudentNotLinked,
                "The assignment between the student and the psychologist is no longer active.");

        var message = new Message(conversation.Id, participant.Role, command.Text, command.AttachmentJson);
        await messageRepository.AddAsync(message, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Message>.Success(message);
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is null ? null : value.Trim().Length <= maxLength ? value.Trim() : value.Trim()[..maxLength];
}
