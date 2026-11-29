namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>Lifecycle of a support request sent by a student to a psychologist.</summary>
public enum EStudentRequestStatus
{
    /// <summary>Sent and waiting for the psychologist's decision.</summary>
    Pending,

    /// <summary>Accepted by the psychologist; it created an active assignment.</summary>
    Accepted,

    /// <summary>Rejected by the psychologist.</summary>
    Rejected,

    /// <summary>Withdrawn by the student before the psychologist answered.</summary>
    Cancelled
}
