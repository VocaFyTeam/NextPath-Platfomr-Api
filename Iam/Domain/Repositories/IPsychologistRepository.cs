using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Iam.Domain.Repositories;

public interface IPsychologistRepository : IBaseRepository<Psychologist>
{
    Task<Psychologist?> FindByIdAsNoTrackingAsync(PsychologistId id, CancellationToken cancellationToken);
    Task<Psychologist?> FindByUserIdAsync(UserId userId, CancellationToken cancellationToken);
    Task<bool> ExistsByIdAsync(PsychologistId id, CancellationToken cancellationToken);
    Task<bool> ExistsByUniqueLinkingCodeAsync(string linkingCode, CancellationToken cancellationToken);
    Task<Psychologist?> FindByUniqueLinkingCodeAsync(string linkingCode, CancellationToken cancellationToken);

    /// <summary>Tracked psychologist of the user (for commands that change capacity or availability).</summary>
    Task<Psychologist?> FindTrackedByUserIdAsync(UserId userId, CancellationToken cancellationToken);

    /// <summary>Public profiles (psychologist + user name) with their current number of active students.</summary>
    Task<IReadOnlyList<PsychologistProfileView>> FindProfilesAsync(IReadOnlyDictionary<Guid, int> activeStudents,
        CancellationToken cancellationToken);
}
