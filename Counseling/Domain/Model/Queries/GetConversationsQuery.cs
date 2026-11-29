namespace VocaFy.NextPath.Platform.Counseling.Domain.Model.Queries;

public record GetConversationsQuery(Guid UserId, Guid? StudentId, Guid? PsychologistId);
