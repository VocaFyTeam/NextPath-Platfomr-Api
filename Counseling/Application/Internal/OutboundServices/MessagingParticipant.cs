using VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Counseling.Application.Internal.OutboundServices;

public record MessagingParticipant(PsychologistId? PsychologistId, StudentId? StudentId)
{
    public bool IsKnown => PsychologistId is not null || StudentId is not null;

    public bool HasParticipantIds(PsychologistId psychologistId, StudentId studentId) =>
        PsychologistId == psychologistId || StudentId == studentId;

    public string Role => PsychologistId is not null ? Message.PsychologistRole : Message.StudentRole;

    public static async Task<MessagingParticipant> ResolveAsync(ExternalIamService iamService, Guid userId,
        CancellationToken cancellationToken) =>
        new(await iamService.FetchPsychologistIdByUserId(userId, cancellationToken),
            await iamService.FetchStudentIdByUserId(userId, cancellationToken));
}
