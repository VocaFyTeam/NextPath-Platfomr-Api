namespace VocaFy.NextPath.Platform.Counseling.Interfaces.Rest.Resources;

public record CreateConversationResource(Guid StudentId, string? StudentName, string? StudentAvatarUrl,
    Guid PsychologistId, string? PsychologistName, string? AvatarUrl);
