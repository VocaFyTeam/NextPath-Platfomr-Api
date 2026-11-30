using VocaFy.NextPath.Platform.Monitoring.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Monitoring.Domain.Model.Commands;

/// <summary>
///     Aligns the historical profiles with the ACTIVE links (accepted requests) of a psychologist.
///     PsychologistUserId is the IAM user id used to read the links; PsychologistId is the profile owner id.
/// </summary>
public record SyncLinkedStudentProfilesCommand(PsychologistId PsychologistId, Guid PsychologistUserId)
{
    public SyncLinkedStudentProfilesCommand(Guid psychologistId, Guid psychologistUserId)
        : this(new PsychologistId(psychologistId), psychologistUserId)
    {
    }
}
