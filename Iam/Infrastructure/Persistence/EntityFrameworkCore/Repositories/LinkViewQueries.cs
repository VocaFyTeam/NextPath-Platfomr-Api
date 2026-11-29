using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace VocaFy.NextPath.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Shared joins used to build request and assignment views.</summary>
internal static class LinkViewQueries
{
    public sealed class Row<T>
    {
        public T Item { get; set; } = default!;
        public Student Student { get; set; } = default!;
        public User StudentUser { get; set; } = default!;
        public Psychologist Psychologist { get; set; } = default!;
        public User PsychologistUser { get; set; } = default!;
    }

    public static IQueryable<Row<StudentRequest>> JoinParties(AppDbContext context,
        IQueryable<StudentRequest> requests) =>
        from r in requests
        join s in context.Set<Student>() on r.StudentId equals s.Id
        join su in context.Set<User>() on s.UserId equals su.Id
        join p in context.Set<Psychologist>() on r.PsychologistId equals p.Id
        join pu in context.Set<User>() on p.UserId equals pu.Id
        select new Row<StudentRequest>
            { Item = r, Student = s, StudentUser = su, Psychologist = p, PsychologistUser = pu };

    public static IQueryable<Row<PsychologistStudentAssignment>> JoinParties(AppDbContext context,
        IQueryable<PsychologistStudentAssignment> assignments) =>
        from a in assignments
        join s in context.Set<Student>() on a.StudentId equals s.Id
        join su in context.Set<User>() on s.UserId equals su.Id
        join p in context.Set<Psychologist>() on a.PsychologistId equals p.Id
        join pu in context.Set<User>() on p.UserId equals pu.Id
        select new Row<PsychologistStudentAssignment>
            { Item = a, Student = s, StudentUser = su, Psychologist = p, PsychologistUser = pu };

    public static LinkPartyView ToStudentParty<T>(Row<T> row) =>
        new(row.Student.Id.Value, row.StudentUser.Id.Value, row.StudentUser.FirstName, row.StudentUser.LastName,
            row.StudentUser.Email, row.Student.SchoolOrUniversity, row.Student.CurrentCycle);

    public static LinkPartyView ToPsychologistParty<T>(Row<T> row) =>
        new(row.Psychologist.Id.Value, row.PsychologistUser.Id.Value, row.PsychologistUser.FirstName,
            row.PsychologistUser.LastName, row.PsychologistUser.Email, row.Psychologist.Specialty,
            row.Psychologist.AvailabilityNote);
}
