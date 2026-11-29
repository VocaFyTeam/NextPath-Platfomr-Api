using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;

namespace VocaFy.NextPath.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
public static class ModelBuilderExtensions
{
    public static void ApplyIamConfiguration(this ModelBuilder builder)
    {
        var userIdConverter = new StronglyTypedIdConverter<UserId, Guid>(id => id.Value, value => new UserId(value));

        // users
        builder.Entity<User>(user =>
        {
            user.HasKey(u => u.Id);
            user.Property(u => u.Id).HasColumnName("user_id").HasConversion(userIdConverter).ValueGeneratedNever();
            user.Property(u => u.Email).IsRequired().HasMaxLength(255);
            user.HasIndex(u => u.Email).IsUnique();
            user.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
            user.Property(u => u.Role).HasConversion<string>().IsRequired().HasMaxLength(20);
            user.Property(u => u.IsSessionActive).IsRequired();
            user.Property(u => u.CreatedAt).IsRequired();
            user.Property(u => u.FirstName).IsRequired().HasMaxLength(User.MaxNameLength);
            user.Property(u => u.LastName).IsRequired().HasMaxLength(User.MaxNameLength);
        });

        builder.Entity<Student>(student =>
        {
            student.HasKey(s => s.Id);
            student.Property(s => s.Id).HasColumnName("student_id")
                .HasConversion(new StronglyTypedIdConverter<StudentId, Guid>(id => id.Value, v => new StudentId(v)))
                .ValueGeneratedNever();
            student.Property(s => s.UserId).HasConversion(userIdConverter).IsRequired();
            student.HasIndex(s => s.UserId).IsUnique();
            student.HasOne<User>().WithOne().HasForeignKey<Student>(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
            student.Property(s => s.SchoolOrUniversity).IsRequired().HasMaxLength(255);
            student.Property(s => s.CurrentCycle).IsRequired().HasMaxLength(50);
            student.Property(s => s.LinkedPsychologistCode).HasMaxLength(50);
        });

        builder.Entity<Psychologist>(psychologist =>
        {
            psychologist.HasKey(p => p.Id);
            psychologist.Property(p => p.Id).HasColumnName("psychologist_id")
                .HasConversion(new StronglyTypedIdConverter<PsychologistId, Guid>(id => id.Value,
                    v => new PsychologistId(v)))
                .ValueGeneratedNever();
            psychologist.Property(p => p.UserId).HasConversion(userIdConverter).IsRequired();
            psychologist.HasIndex(p => p.UserId).IsUnique();
            psychologist.HasOne<User>().WithOne().HasForeignKey<Psychologist>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            psychologist.Property(p => p.ProfessionalLicense).IsRequired().HasMaxLength(100);
            psychologist.Property(p => p.Specialty).IsRequired().HasMaxLength(100);
            psychologist.Property(p => p.UniqueLinkingCode).IsRequired().HasMaxLength(50);
            psychologist.HasIndex(p => p.UniqueLinkingCode).IsUnique();
            psychologist.Property(p => p.Description).IsRequired().HasMaxLength(Psychologist.MaxDescriptionLength);
            psychologist.Property(p => p.AvailabilityNote).IsRequired()
                .HasMaxLength(Psychologist.MaxAvailabilityNoteLength);
            psychologist.Property(p => p.MaxStudents).IsRequired();
            psychologist.Property(p => p.IsAcceptingRequests).IsRequired();
            psychologist.Property(p => p.LinkVersion).IsRequired().IsConcurrencyToken();
        });

        var studentIdConverter =
            new StronglyTypedIdConverter<StudentId, Guid>(id => id.Value, value => new StudentId(value));
        var psychologistIdConverter =
            new StronglyTypedIdConverter<PsychologistId, Guid>(id => id.Value, value => new PsychologistId(value));

        // Support requests (history is never deleted). Constraint/index names are explicit because the
        // generated ones would exceed MySQL's 64-character limit.
        builder.Entity<StudentRequest>(request =>
        {
            request.HasKey(r => r.Id);
            request.Property(r => r.Id).HasColumnName("student_request_id")
                .HasConversion(new StronglyTypedIdConverter<StudentRequestId, Guid>(id => id.Value,
                    v => new StudentRequestId(v)))
                .ValueGeneratedNever();
            request.Property(r => r.StudentId).HasConversion(studentIdConverter).IsRequired();
            request.Property(r => r.PsychologistId).HasConversion(psychologistIdConverter).IsRequired();
            request.HasOne<Student>().WithMany().HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_student_requests_student");
            request.HasOne<Psychologist>().WithMany().HasForeignKey(r => r.PsychologistId)
                .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_student_requests_psychologist");
            request.Property(r => r.Message).IsRequired().HasMaxLength(StudentRequest.MaxMessageLength);
            request.Property(r => r.Status).HasConversion<string>().IsRequired().HasMaxLength(20);
            request.Property(r => r.RequestedAt).IsRequired();
            request.Property(r => r.RespondedAt);
            request.Property(r => r.PendingStudentKey);
            request.HasIndex(r => r.PendingStudentKey).IsUnique()
                .HasDatabaseName("ux_student_requests_pending_student");
            request.HasIndex(r => new { r.PsychologistId, r.Status })
                .HasDatabaseName("ix_student_requests_psychologist_status");
            request.HasIndex(r => r.StudentId).HasDatabaseName("ix_student_requests_student");
            request.Ignore(r => r.IsPending);
        });

        // Accepted links (active or ended).
        builder.Entity<PsychologistStudentAssignment>(assignment =>
        {
            assignment.HasKey(a => a.Id);
            assignment.Property(a => a.Id).HasColumnName("assignment_id")
                .HasConversion(new StronglyTypedIdConverter<PsychologistStudentAssignmentId, Guid>(id => id.Value,
                    v => new PsychologistStudentAssignmentId(v)))
                .ValueGeneratedNever();
            assignment.Property(a => a.StudentId).HasConversion(studentIdConverter).IsRequired();
            assignment.Property(a => a.PsychologistId).HasConversion(psychologistIdConverter).IsRequired();
            assignment.HasOne<Student>().WithMany().HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_assignments_student");
            assignment.HasOne<Psychologist>().WithMany().HasForeignKey(a => a.PsychologistId)
                .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_assignments_psychologist");
            assignment.Property(a => a.OriginRequestId);
            assignment.Property(a => a.Status).HasConversion<string>().IsRequired().HasMaxLength(20);
            assignment.Property(a => a.StartedAt).IsRequired();
            assignment.Property(a => a.EndedAt);
            assignment.Property(a => a.EndedBy).HasConversion<string>().HasMaxLength(20);
            assignment.Property(a => a.EndReason).IsRequired().HasMaxLength(PsychologistStudentAssignment.MaxEndReasonLength);
            assignment.Property(a => a.ActiveStudentKey);
            assignment.HasIndex(a => a.ActiveStudentKey).IsUnique()
                .HasDatabaseName("ux_assignments_active_student");
            assignment.HasIndex(a => new { a.PsychologistId, a.Status })
                .HasDatabaseName("ix_assignments_psychologist_status");
            assignment.HasIndex(a => a.StudentId).HasDatabaseName("ix_assignments_student");
            assignment.Ignore(a => a.IsActive);
        });

        builder.Entity<PasswordResetToken>(token =>
        {
            token.HasKey(t => t.Id);
            token.Property(t => t.Id).HasColumnName("token_id")
                .HasConversion(new StronglyTypedIdConverter<PasswordResetTokenId, Guid>(id => id.Value,
                    v => new PasswordResetTokenId(v)))
                .ValueGeneratedNever();
            token.Property(t => t.UserId).HasConversion(userIdConverter).IsRequired();
            token.HasOne<User>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
            token.Property(t => t.Token).IsRequired().HasMaxLength(255);
            token.HasIndex(t => t.Token).IsUnique();
            token.Property(t => t.ExpirationDate).IsRequired();
            token.Property(t => t.IsUsed).IsRequired();
        });
    }
}
