namespace VocaFy.NextPath.Platform.Monitoring.Interfaces.Rest.Resources;

/// <param name="GroupId">Moves the student to this group (owned by the psychologist). Omitted = unchanged.</param>
/// <param name="RemoveFromGroup">true takes the student out of their group. Cannot be combined with GroupId.</param>
public record UpdateStudentProfileResource(string? Observation, IEnumerable<string>? Flags, int? GroupId,
    bool? RemoveFromGroup = null);
