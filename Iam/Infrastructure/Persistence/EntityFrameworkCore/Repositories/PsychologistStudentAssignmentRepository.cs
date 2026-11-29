using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VocaFy.NextPath.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class PsychologistStudentAssignmentRepository(AppDbContext context)
    : BaseRepository<PsychologistStudentAssignment>(context), IPsychologistStudentAssignmentRepository
{
    public async Task<PsychologistStudentAssignment?> FindActiveByStudentIdAsync(StudentId studentId,
        CancellationToken cancellationToken) =>
        await Context.Set<PsychologistStudentAssignment>()
            .FirstOrDefaultAsync(a => a.StudentId == studentId && a.Status == EAssignmentStatus.Active,
                cancellationToken);

    public async Task<int> CountActiveByPsychologistIdAsync(PsychologistId psychologistId,
        CancellationToken cancellationToken) =>
        await Context.Set<PsychologistStudentAssignment>()
            .CountAsync(a => a.PsychologistId == psychologistId && a.Status == EAssignmentStatus.Active,
                cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountActiveGroupedByPsychologistAsync(
        CancellationToken cancellationToken)
    {
        // Small table per psychologist: load the ids of the active rows and count in memory
        // (avoids provider-specific GROUP BY translation over converted keys).
        var activePsychologistIds = await Context.Set<PsychologistStudentAssignment>().AsNoTracking()
            .Where(a => a.Status == EAssignmentStatus.Active)
            .Select(a => a.PsychologistId)
            .ToListAsync(cancellationToken);
        return activePsychologistIds.GroupBy(id => id.Value).ToDictionary(g => g.Key, g => g.Count());
    }

    public async Task<bool> ExistsActiveAsync(PsychologistId psychologistId, StudentId studentId,
        CancellationToken cancellationToken) =>
        await Context.Set<PsychologistStudentAssignment>()
            .AnyAsync(a => a.PsychologistId == psychologistId && a.StudentId == studentId &&
                           a.Status == EAssignmentStatus.Active, cancellationToken);

    public async Task<IReadOnlyList<AssignmentView>> FindViewsAsync(StudentId? studentId,
        PsychologistId? psychologistId, EAssignmentStatus? status, CancellationToken cancellationToken)
    {
        var assignments = Context.Set<PsychologistStudentAssignment>().AsNoTracking();
        if (studentId is { } sid) assignments = assignments.Where(a => a.StudentId == sid);
        if (psychologistId is { } pid) assignments = assignments.Where(a => a.PsychologistId == pid);
        if (status is { } st) assignments = assignments.Where(a => a.Status == st);

        var rows = await LinkViewQueries.JoinParties(Context, assignments)
            .ToListAsync(cancellationToken);
        return rows.Select(ToView).OrderByDescending(v => v.StartedAt).ToList();
    }

    public async Task<AssignmentView?> FindViewByIdAsync(PsychologistStudentAssignmentId id,
        CancellationToken cancellationToken)
    {
        var assignments = Context.Set<PsychologistStudentAssignment>().AsNoTracking().Where(a => a.Id == id);
        var row = await LinkViewQueries.JoinParties(Context, assignments)
            .FirstOrDefaultAsync(cancellationToken);
        return row is null ? null : ToView(row);
    }

    private static AssignmentView ToView(LinkViewQueries.Row<PsychologistStudentAssignment> row) =>
        new(row.Item.Id.Value, row.Item.StudentId.Value, row.Item.PsychologistId.Value, row.Item.OriginRequestId,
            row.Item.Status, row.Item.StartedAt, row.Item.EndedAt, row.Item.EndedBy, row.Item.EndReason,
            LinkViewQueries.ToStudentParty(row), LinkViewQueries.ToPsychologistParty(row));
}
