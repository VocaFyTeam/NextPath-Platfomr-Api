namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;

/// <summary>The student withdraws a request that is still pending.</summary>
public record CancelStudentRequestCommand(Guid RequestId, Guid RequesterUserId);
