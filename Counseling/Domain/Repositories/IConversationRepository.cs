using VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Counseling.Domain.Repositories;

public interface IConversationRepository : IBaseRepository<Conversation>
{
    Task<Conversation?> FindByIdAsNoTrackingAsync(ConversationId id, CancellationToken cancellationToken);

    Task<Conversation?> FindByParticipantsAsync(StudentId studentId, PsychologistId psychologistId,
        CancellationToken cancellationToken);

    Task<IEnumerable<Conversation>> FindAllAsync(StudentId? studentId, PsychologistId? psychologistId,
        CancellationToken cancellationToken);
}
