using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;

public class StudentRequest : AggregateRoot
{
    public const int MaxMessageLength = 500;

    public StudentRequest()
    {
        Message = string.Empty;
    }

    public StudentRequest(StudentId studentId, PsychologistId psychologistId, string? message) : this()
    {
        var trimmed = (message ?? string.Empty).Trim();
        if (trimmed.Length > MaxMessageLength)
            throw new ArgumentException($"The message cannot exceed {MaxMessageLength} characters.");

        Id = StudentRequestId.New();
        StudentId = studentId;
        PsychologistId = psychologistId;
        Message = trimmed;
        Status = EStudentRequestStatus.Pending;
        RequestedAt = DateTimeOffset.UtcNow;
        PendingStudentKey = studentId.Value;
    }

    public StudentRequestId Id { get; private set; }
    public StudentId StudentId { get; private set; }
    public PsychologistId PsychologistId { get; private set; }

    /// <summary>Optional note from the student to the psychologist.</summary>
    public string Message { get; private set; }

    public EStudentRequestStatus Status { get; private set; }
    public DateTimeOffset RequestedAt { get; private set; }

    /// <summary>When the psychologist accepted/rejected it or the student cancelled it.</summary>
    public DateTimeOffset? RespondedAt { get; private set; }

    /// <summary>Key used to enforce one pending request per student.</summary>
    public Guid? PendingStudentKey { get; private set; }

    public bool IsPending => Status == EStudentRequestStatus.Pending;

    public bool IsAddressedTo(PsychologistId psychologistId) => PsychologistId == psychologistId;

    public bool IsSentBy(StudentId studentId) => StudentId == studentId;

    public void Accept() => Resolve(EStudentRequestStatus.Accepted);

    public void Reject() => Resolve(EStudentRequestStatus.Rejected);

    public void Cancel() => Resolve(EStudentRequestStatus.Cancelled);

    private void Resolve(EStudentRequestStatus status)
    {
        if (!IsPending) throw new InvalidOperationException("Only pending requests can be resolved.");
        Status = status;
        RespondedAt = DateTimeOffset.UtcNow;
        PendingStudentKey = null;
    }
}