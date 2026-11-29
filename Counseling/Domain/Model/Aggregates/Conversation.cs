using VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;

public class Conversation : AggregateRoot
{
    public const int MaxNameLength = 150;
    public const int MaxUrlLength = 500;

    protected Conversation()
    {
        StudentName = string.Empty;
        PsychologistName = string.Empty;
    }

    public Conversation(StudentId studentId, string studentName, string? studentAvatarUrl,
        PsychologistId psychologistId, string psychologistName, string? avatarUrl) : this()
    {
        Id = ConversationId.New();
        StudentId = studentId;
        StudentName = studentName.Trim();
        StudentAvatarUrl = studentAvatarUrl;
        PsychologistId = psychologistId;
        PsychologistName = psychologistName.Trim();
        AvatarUrl = avatarUrl;
        StartedAt = DateTime.UtcNow;
    }

    public ConversationId Id { get; private set; }
    public StudentId StudentId { get; private set; }
    public string StudentName { get; private set; }
    public string? StudentAvatarUrl { get; private set; }
    public PsychologistId PsychologistId { get; private set; }
    public string PsychologistName { get; private set; }
    public string? AvatarUrl { get; private set; }
    public DateTime StartedAt { get; private set; }

    public bool HasParticipant(PsychologistId? psychologistId, StudentId? studentId) =>
        (psychologistId is not null && PsychologistId == psychologistId.Value) ||
        (studentId is not null && StudentId == studentId.Value);
}
