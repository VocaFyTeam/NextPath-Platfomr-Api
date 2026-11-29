namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <param name="Reason">Optional reason (max 500 characters).</param>
public record EndAssignmentResource(string? Reason);
