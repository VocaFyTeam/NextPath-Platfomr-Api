using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VocaFy.NextPath.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class PsychologistRepository(AppDbContext context)
    : BaseRepository<Psychologist>(context), IPsychologistRepository
{
    public async Task<Psychologist?> FindByIdAsNoTrackingAsync(PsychologistId id,
        CancellationToken cancellationToken) =>
        await Context.Set<Psychologist>().AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Psychologist?> FindByUserIdAsync(UserId userId, CancellationToken cancellationToken) =>
        await Context.Set<Psychologist>().AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public async Task<bool> ExistsByIdAsync(PsychologistId id, CancellationToken cancellationToken) =>
        await Context.Set<Psychologist>().AnyAsync(p => p.Id == id, cancellationToken);

    public async Task<bool> ExistsByUniqueLinkingCodeAsync(string linkingCode, CancellationToken cancellationToken) =>
        await Context.Set<Psychologist>().AnyAsync(p => p.UniqueLinkingCode == linkingCode, cancellationToken);

    public async Task<Psychologist?> FindByUniqueLinkingCodeAsync(string linkingCode,
        CancellationToken cancellationToken) =>
        await Context.Set<Psychologist>().AsNoTracking()
            .FirstOrDefaultAsync(p => p.UniqueLinkingCode == linkingCode, cancellationToken);

    public async Task<Psychologist?> FindTrackedByUserIdAsync(UserId userId, CancellationToken cancellationToken) =>
        await Context.Set<Psychologist>().FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<PsychologistProfileView>> FindProfilesAsync(
        IReadOnlyDictionary<Guid, int> activeStudents, CancellationToken cancellationToken)
    {
        var rows = await (from p in Context.Set<Psychologist>().AsNoTracking()
                join u in Context.Set<User>().AsNoTracking() on p.UserId equals u.Id
                select new { Psychologist = p, User = u })
            .ToListAsync(cancellationToken);

        return rows
            .Select(row => new PsychologistProfileView(row.Psychologist.Id.Value, row.User.Id.Value,
                row.User.FirstName, row.User.LastName, row.Psychologist.ProfessionalLicense,
                row.Psychologist.Specialty, row.Psychologist.Description, row.Psychologist.AvailabilityNote,
                row.Psychologist.MaxStudents, row.Psychologist.IsAcceptingRequests,
                activeStudents.GetValueOrDefault(row.Psychologist.Id.Value)))
            .OrderBy(view => view.LastName).ThenBy(view => view.FirstName)
            .ToList();
    }
}
