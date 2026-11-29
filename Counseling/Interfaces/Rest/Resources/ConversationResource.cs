namespace VocaFy.NextPath.Platform.Counseling.Interfaces.Rest.Resources;

public record ConversationResource(Guid Id, Guid StudentId, string StudentName, string? StudentAvatarUrl,
    Guid PsychologistId, string PsychologistName, string? AvatarUrl);
