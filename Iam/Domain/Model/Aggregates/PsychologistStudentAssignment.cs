using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;

public class PsychologistStudentAssignment : AggregateRoot
{
    public const int MaxEndReasonLength = 500;

    public PsychologistStudentAssignment()
    {
        EndReason = string.Empty;
    }

    public PsychologistStudentAssignment(
        StudentId studentId,
        PsychologistId psychologistId,
        Guid? originRequestId) : this()
    {
        Id = PsychologistStudentAssignmentId.New();
        StudentId = studentId;
        PsychologistId = psychologistId;
        OriginRequestId = originRequestId;
        Status = EAssignmentStatus.Active;
        StartedAt = DateTimeOffset.UtcNow;
        ActiveStudentKey = studentId.Value;
    }

    public PsychologistStudentAssignmentId Id { get; private set; }
    public StudentId StudentId { get; private set; }
    public PsychologistId PsychologistId { get; private set; }

    /// <summary>Request that created the assignment (null for links migrated from the old linking code).</summary>
    public Guid? OriginRequestId { get; private set; }

    public EAssignmentStatus Status { get; private set; }
    public DateTimeOffset StartedAt { get; private set; }
    public DateTimeOffset? EndedAt { get; private set; }

    /// <summary>Who ended it: Student or Psychologist (null while active).</summary>
    public EUserRole? EndedBy { get; private set; }

    public string EndReason { get; private set; }

    /// <summary>Key used to enforce one active assignment per student.</summary>
    public Guid? ActiveStudentKey { get; private set; }

    public bool IsActive => Status == EAssignmentStatus.Active;

    public bool Involves(StudentId studentId) => StudentId == studentId;

    public bool Involves(PsychologistId psychologistId) => PsychologistId == psychologistId;

    public void End(EUserRole endedBy, string? reason)
    {
        if (!IsActive) throw new InvalidOperationException("The assignment has already ended.");
        var trimmed = (reason ?? string.Empty).Trim();
        if (trimmed.Length > MaxEndReasonLength)
            throw new ArgumentException($"The reason cannot exceed {MaxEndReasonLength} characters.");

        Status = EAssignmentStatus.Ended;
        EndedAt = DateTimeOffset.UtcNow;
        EndedBy = endedBy;
        EndReason = trimmed;
        ActiveStudentKey = null;
    }
}