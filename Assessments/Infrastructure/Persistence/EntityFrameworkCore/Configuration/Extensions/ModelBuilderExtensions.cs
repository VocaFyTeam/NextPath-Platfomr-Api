using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;


namespace VocaFy.NextPath.Platform.Assessments.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyAssessmentsConfiguration(this ModelBuilder builder)
    {
        
        builder.Entity<VocationalTest>().HasKey(t => t.Id);
        builder.Entity<VocationalTest>().Property(t => t.Id)
            .HasConversion(new StronglyTypedIdConverter<VocationalTestId, Guid>(id => id.Value,
                value => new VocationalTestId(value)))
            .IsRequired()
            .ValueGeneratedNever();
        builder.Entity<VocationalTest>().Property(t => t.Title).IsRequired().HasMaxLength(100);
        builder.Entity<VocationalTest>().Property(t => t.ShortName).IsRequired().HasMaxLength(60);
        builder.Entity<VocationalTest>().Property(t => t.Headline).IsRequired().HasMaxLength(120);
        builder.Entity<VocationalTest>().Property(t => t.Description).IsRequired().HasMaxLength(500);
        builder.Entity<VocationalTest>().Property(t => t.Instructions).IsRequired().HasMaxLength(500);
        builder.Entity<VocationalTest>().Property(t => t.Type).HasConversion<string>().HasMaxLength(10);
        builder.Entity<VocationalTest>().Property(t => t.Version).IsRequired().HasMaxLength(10);
        builder.Entity<VocationalTest>().Property(t => t.Status).HasConversion<string>().HasMaxLength(12);
        builder.Entity<VocationalTest>().Property(t => t.ResultsGuide).HasColumnType("text");
        builder.Entity<VocationalTest>().HasIndex(t => t.AuthorPsychologistId);
        builder.Entity<VocationalTest>().Ignore(t => t.IsDraft);
        builder.Entity<VocationalTest>().OwnsMany(t => t.Assignments, assignment =>
        {
            assignment.ToTable("vocational_test_assignments");
            assignment.WithOwner().HasForeignKey("VocationalTestId").HasConstraintName("fk_test_assignments_test");
            assignment.Property<VocationalTestId>("VocationalTestId")
                .HasConversion(new StronglyTypedIdConverter<VocationalTestId, Guid>(id => id.Value,
                    value => new VocationalTestId(value)));
            assignment.Property<int>("Id");
            assignment.HasKey("Id");
            assignment.HasIndex("VocationalTestId", nameof(TestAssignment.StudentId)).IsUnique()
                .HasDatabaseName("ux_test_assignments_test_student");
            assignment.HasIndex(a => a.StudentId).HasDatabaseName("ix_test_assignments_student");
        });
        builder.Entity<VocationalTest>()
            .HasMany(t => t.Questions)
            .WithOne()
            .HasForeignKey(q => q.VocationalTestId)
            .OnDelete(DeleteBehavior.Cascade);

        
        builder.Entity<TestQuestion>().HasKey(q => q.Id);
        builder.Entity<TestQuestion>().Property(q => q.Id)
            .HasConversion(new StronglyTypedIdConverter<TestQuestionId, Guid>(id => id.Value,
                value => new TestQuestionId(value)))
            .IsRequired()
            .ValueGeneratedNever();
        
        builder.Entity<TestQuestion>().Property(q => q.VocationalTestId)
            .HasConversion(new StronglyTypedIdConverter<VocationalTestId, Guid>(id => id.Value,
                value => new VocationalTestId(value)));
        builder.Entity<TestQuestion>().Property(q => q.AssessmentVersionId)
            .HasConversion(new StronglyTypedIdConverter<AssessmentVersionId, Guid>(id => id.Value,
                value => new AssessmentVersionId(value)));
        builder.Entity<TestQuestion>().Property(q => q.BlueprintDimension).HasMaxLength(40);
        builder.Entity<TestQuestion>().Property(q => q.Indicator).HasMaxLength(80);
        builder.Entity<TestQuestion>().Property(q => q.Type).HasConversion<string>().HasMaxLength(10);
        builder.Entity<TestQuestion>().Property(q => q.Text).IsRequired().HasMaxLength(500);
        builder.Entity<TestQuestion>().Property(q => q.Area).HasConversion<string>().HasMaxLength(20);
        builder.Entity<TestQuestion>().Property(q => q.Placeholder).HasMaxLength(200);
        builder.Entity<TestQuestion>().OwnsMany(q => q.Options, o =>
        {
            o.WithOwner().HasForeignKey("TestQuestionId");
            o.Property<int>("Id");
            o.HasKey("Id");
            o.Property(p => p.Code).IsRequired().HasMaxLength(10);
            o.Property(p => p.Text).IsRequired().HasMaxLength(240);
            o.Property(p => p.Area).HasConversion<string>().HasMaxLength(20);
        });

        
        builder.Entity<AssessmentVersion>().HasKey(v => v.Id);
        builder.Entity<AssessmentVersion>().Property(v => v.Id)
            .HasConversion(new StronglyTypedIdConverter<AssessmentVersionId, Guid>(id => id.Value,
                value => new AssessmentVersionId(value)))
            .IsRequired()
            .ValueGeneratedNever();
        builder.Entity<AssessmentVersion>().Property(v => v.VocationalTestId)
            .HasConversion(new StronglyTypedIdConverter<VocationalTestId, Guid>(id => id.Value,
                value => new VocationalTestId(value)))
            .IsRequired();
        builder.Entity<AssessmentVersion>().HasOne<VocationalTest>().WithMany().HasForeignKey(v => v.VocationalTestId);
        builder.Entity<AssessmentVersion>().Property(v => v.StudentId).IsRequired();
        builder.Entity<AssessmentVersion>().Property(v => v.TestVersion).IsRequired().HasMaxLength(10);
        builder.Entity<AssessmentVersion>().Property(v => v.Source).HasConversion<string>().HasMaxLength(15);
        builder.Entity<AssessmentVersion>().Property(v => v.BlueprintCode).IsRequired().HasMaxLength(30);
        builder.Entity<AssessmentVersion>().Property(v => v.BlueprintVersion).IsRequired().HasMaxLength(30);
        builder.Entity<AssessmentVersion>().Property(v => v.PromptVersion).IsRequired().HasMaxLength(30);
        builder.Entity<AssessmentVersion>().Property(v => v.ModelId).IsRequired().HasMaxLength(60);
        builder.Entity<AssessmentVersion>().Property(v => v.FallbackReason).HasMaxLength(200);
        builder.Entity<AssessmentVersion>().Property(v => v.GeneratedAt).IsRequired();
        builder.Entity<AssessmentVersion>().HasIndex(v => new { v.StudentId, v.VocationalTestId, v.GeneratedAt })
            .HasDatabaseName("ix_assessment_versions_student_test_generated");
        builder.Entity<AssessmentVersion>()
            .HasMany(v => v.Questions)
            .WithOne()
            .HasForeignKey(q => q.AssessmentVersionId)
            .OnDelete(DeleteBehavior.Cascade);

        
        builder.Entity<TestResult>().HasKey(r => r.Id);
        builder.Entity<TestResult>().Property(r => r.Id)
            .HasConversion(new StronglyTypedIdConverter<TestResultId, Guid>(id => id.Value,
                value => new TestResultId(value)))
            .IsRequired()
            .ValueGeneratedNever();
        builder.Entity<TestResult>().Property(r => r.StudentId).IsRequired();
        builder.Entity<TestResult>().Property(r => r.VocationalTestId)
            .HasConversion(new StronglyTypedIdConverter<VocationalTestId, Guid>(id => id.Value,
                value => new VocationalTestId(value)))
            .IsRequired();
        builder.Entity<TestResult>().HasOne<VocationalTest>().WithMany().HasForeignKey(r => r.VocationalTestId);
        builder.Entity<TestResult>().Property(r => r.AssessmentVersionId)
            .HasConversion(new StronglyTypedIdConverter<AssessmentVersionId, Guid>(id => id.Value,
                value => new AssessmentVersionId(value)));
        builder.Entity<TestResult>().HasOne<AssessmentVersion>().WithMany().HasForeignKey(r => r.AssessmentVersionId);
        builder.Entity<TestResult>().Property(r => r.Version).IsRequired().HasMaxLength(10);
        builder.Entity<TestResult>().Property(r => r.Status).HasConversion<string>().HasMaxLength(15);
        builder.Entity<TestResult>().Property(r => r.Summary).HasMaxLength(120);

        builder.Entity<TestResult>().OwnsOne(r => r.Scores, s =>
        {
            s.WithOwner().HasForeignKey("Id");
            s.Property(p => p.Artistic).HasColumnName("ScoreArtistic");
            s.Property(p => p.Social).HasColumnName("ScoreSocial");
            s.Property(p => p.Investigative).HasColumnName("ScoreInvestigative");
            s.Property(p => p.Enterprising).HasColumnName("ScoreEnterprising");
            s.Property(p => p.Conventional).HasColumnName("ScoreConventional");
        });

        builder.Entity<TestResult>().OwnsMany(r => r.CareerMatches, c =>
        {
            c.WithOwner().HasForeignKey("TestResultId");
            c.Property<int>("Id");
            c.HasKey("Id");
            c.Property(p => p.CareerId).IsRequired();
            c.Property(p => p.Compatibility).IsRequired();
        });

        builder.Entity<TestResult>().OwnsMany(r => r.Answers, a =>
        {
            a.WithOwner().HasForeignKey("TestResultId");
            a.Property<int>("Id");
            a.HasKey("Id");
            a.Property(p => p.QuestionId).IsRequired();
            a.Property(p => p.Value).IsRequired().HasMaxLength(2000);
        });
    }
}
