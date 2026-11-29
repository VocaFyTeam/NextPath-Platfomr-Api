namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;

/// <summary>Either participant ends an active assignment. The reason is optional.</summary>
public record EndAssignmentCommand(Guid AssignmentId, Guid RequesterUserId, string? Reason);
