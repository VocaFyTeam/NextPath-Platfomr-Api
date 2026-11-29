using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VocaFy.NextPath.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class StudentRequestRepository(AppDbContext context)
    : BaseRepository<StudentRequest>(context), IStudentRequestRepository
{
    public async Task<StudentRequest?> FindPendingByStudentIdAsync(StudentId studentId,
        CancellationToken cancellationToken) =>
        await Context.Set<StudentRequest>()
            .FirstOrDefaultAsync(r => r.StudentId == studentId && r.Status == EStudentRequestStatus.Pending,
                cancellationToken);

    public async Task<StudentRequest?> FindLatestAsync(StudentId studentId, PsychologistId psychologistId,
        CancellationToken cancellationToken) =>
        await Context.Set<StudentRequest>().AsNoTracking()
            .Where(r => r.StudentId == studentId && r.PsychologistId == psychologistId)
            .OrderByDescending(r => r.RequestedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<int> CountPendingByPsychologistIdAsync(PsychologistId psychologistId,
        CancellationToken cancellationToken) =>
        await Context.Set<StudentRequest>()
            .CountAsync(r => r.PsychologistId == psychologistId && r.Status == EStudentRequestStatus.Pending,
                cancellationToken);

    public async Task<IReadOnlyList<StudentRequestView>> FindViewsAsync(StudentId? studentId,
        PsychologistId? psychologistId, EStudentRequestStatus? status, CancellationToken cancellationToken)
    {
        var requests = Context.Set<StudentRequest>().AsNoTracking();
        if (studentId is { } sid) requests = requests.Where(r => r.StudentId == sid);
        if (psychologistId is { } pid) requests = requests.Where(r => r.PsychologistId == pid);
        if (status is { } st) requests = requests.Where(r => r.Status == st);

        var rows = await LinkViewQueries.JoinParties(Context, requests)
            .ToListAsync(cancellationToken);
        return rows.Select(ToView).OrderByDescending(v => v.RequestedAt).ToList();
    }

    public async Task<StudentRequestView?> FindViewByIdAsync(StudentRequestId id,
        CancellationToken cancellationToken)
    {
        var requests = Context.Set<StudentRequest>().AsNoTracking().Where(r => r.Id == id);
        var row = await LinkViewQueries.JoinParties(Context, requests)
            .FirstOrDefaultAsync(cancellationToken);
        return row is null ? null : ToView(row);
    }

    private static StudentRequestView ToView(LinkViewQueries.Row<StudentRequest> row) =>
        new(row.Item.Id.Value, row.Item.StudentId.Value, row.Item.PsychologistId.Value, row.Item.Status,
            row.Item.Message, row.Item.RequestedAt, row.Item.RespondedAt,
            LinkViewQueries.ToStudentParty(row), LinkViewQueries.ToPsychologistParty(row));
}
