using VocaFy.NextPath.Platform.Monitoring.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Monitoring.Domain.Model.Commands;

public record UpdateHistoricalProfileCommand(
    HistoricalProfileId HistoricalProfileId,
    PsychologistId PsychologistId,
    string? Observation,
    IReadOnlyCollection<EStudentFlag>? Flags,
    StudentGroupId? GroupId,
    bool RemoveFromGroup = false)
{
    public UpdateHistoricalProfileCommand(int historicalProfileId, Guid psychologistId, string? observation,
        IReadOnlyCollection<EStudentFlag>? flags, int? groupId, bool removeFromGroup = false)
        : this(new HistoricalProfileId(historicalProfileId), new PsychologistId(psychologistId), observation, flags,
            groupId.HasValue ? new StudentGroupId(groupId.Value) : null, removeFromGroup)
    {
    }
}
