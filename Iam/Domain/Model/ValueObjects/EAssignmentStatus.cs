namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>Lifecycle of the accepted link between a psychologist and a student.</summary>
public enum EAssignmentStatus
{
    /// <summary>Current support relationship: enables messages and sessions.</summary>
    Active,

    /// <summary>Finished by the student or the psychologist. Kept for history.</summary>
    Ended
}
