using VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Counseling.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VocaFy.NextPath.Platform.Counseling.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class ConversationRepository(AppDbContext context)
    : BaseRepository<Conversation>(context), IConversationRepository
{
    public async Task<Conversation?> FindByIdAsNoTrackingAsync(ConversationId id,
        CancellationToken cancellationToken) =>
        await Context.Set<Conversation>().AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<Conversation?> FindByParticipantsAsync(StudentId studentId, PsychologistId psychologistId,
        CancellationToken cancellationToken) =>
        await Context.Set<Conversation>().AsNoTracking()
            .FirstOrDefaultAsync(c => c.StudentId == studentId && c.PsychologistId == psychologistId,
                cancellationToken);

    public async Task<IEnumerable<Conversation>> FindAllAsync(StudentId? studentId, PsychologistId? psychologistId,
        CancellationToken cancellationToken)
    {
        var query = Context.Set<Conversation>().AsNoTracking();
        if (studentId is not null)
        {
            var student = studentId.Value;
            query = query.Where(c => c.StudentId == student);
        }

        if (psychologistId is not null)
        {
            var psychologist = psychologistId.Value;
            query = query.Where(c => c.PsychologistId == psychologist);
        }

        return await query.OrderBy(c => c.StartedAt).ToListAsync(cancellationToken);
    }
}
