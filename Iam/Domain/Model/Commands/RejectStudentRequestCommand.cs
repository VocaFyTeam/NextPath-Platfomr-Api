namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;

public record RejectStudentRequestCommand(Guid RequestId, Guid RequesterUserId);
