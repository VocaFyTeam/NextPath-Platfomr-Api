using VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Shared.Application.Model;

namespace VocaFy.NextPath.Platform.Counseling.Application.CommandServices;

public interface IMessagingCommandService
{
    Task<Result<Conversation>> Handle(StartConversationCommand command, CancellationToken cancellationToken);

    Task<Result<Message>> Handle(SendMessageCommand command, CancellationToken cancellationToken);
}
