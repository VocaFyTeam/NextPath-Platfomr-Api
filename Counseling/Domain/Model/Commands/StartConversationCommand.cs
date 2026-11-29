namespace VocaFy.NextPath.Platform.Counseling.Domain.Model.Commands;

public record StartConversationCommand(Guid UserId, Guid StudentId, string? StudentName, string? StudentAvatarUrl,
    Guid PsychologistId, string? PsychologistName, string? AvatarUrl);
