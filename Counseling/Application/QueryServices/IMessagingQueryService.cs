using VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Shared.Application.Model;

namespace VocaFy.NextPath.Platform.Counseling.Application.QueryServices;

public interface IMessagingQueryService
{
    Task<Result<IEnumerable<Conversation>>> Handle(GetConversationsQuery query, CancellationToken cancellationToken);

    Task<Result<IEnumerable<Message>>> Handle(GetMessagesByConversationIdQuery query,
        CancellationToken cancellationToken);
}
