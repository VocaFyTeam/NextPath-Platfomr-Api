namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;

/// <summary>The psychologist explicitly accepts a pending request; capacity is checked again.</summary>
public record AcceptStudentRequestCommand(Guid RequestId, Guid RequesterUserId);
