namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <param name="MaxStudents">1 to 50, not lower than the current active students.</param>
/// <param name="IsAcceptingRequests">false pauses new requests (already received ones can still be answered).</param>
public record UpdatePsychologistCapacityResource(int MaxStudents, bool IsAcceptingRequests);
