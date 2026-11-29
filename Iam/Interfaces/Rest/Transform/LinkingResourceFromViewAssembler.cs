using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>Maps the linking read models to REST resources and parses the status filters.</summary>
public static class LinkingResourceFromViewAssembler
{
    public static StudentRequestResource ToResourceFromView(StudentRequestView view)
    {
        ArgumentNullException.ThrowIfNull(view);
        return new StudentRequestResource(view.Id, view.StudentId, view.PsychologistId, ToApiStatus(view.Status),
            view.Message, view.RequestedAt, view.RespondedAt, ToStudent(view.Student),
            ToPsychologist(view.Psychologist));
    }

    public static AssignmentResource ToResourceFromView(AssignmentView view)
    {
        ArgumentNullException.ThrowIfNull(view);
        return new AssignmentResource(view.Id, view.StudentId, view.PsychologistId, view.OriginRequestId,
            ToApiStatus(view.Status), view.StartedAt, view.EndedAt, view.EndedBy?.ToString().ToLowerInvariant(),
            view.EndReason, ToStudent(view.Student), ToPsychologist(view.Psychologist));
    }

    public static string ToApiStatus(EStudentRequestStatus status) => status.ToString().ToUpperInvariant();

    public static string ToApiStatus(EAssignmentStatus status) => status.ToString().ToUpperInvariant();

    /// <returns>false when the value is not empty and is not a known status.</returns>
    public static bool TryParseStatus(string? value, out EStudentRequestStatus? status)
    {
        status = null;
        if (string.IsNullOrWhiteSpace(value)) return true;
        if (!Enum.TryParse<EStudentRequestStatus>(value.Trim(), true, out var parsed) || !Enum.IsDefined(parsed))
            return false;
        status = parsed;
        return true;
    }

    /// <returns>false when the value is not empty and is not a known status.</returns>
    public static bool TryParseStatus(string? value, out EAssignmentStatus? status)
    {
        status = null;
        if (string.IsNullOrWhiteSpace(value)) return true;
        if (!Enum.TryParse<EAssignmentStatus>(value.Trim(), true, out var parsed) || !Enum.IsDefined(parsed))
            return false;
        status = parsed;
        return true;
    }

    private static LinkedStudentResource ToStudent(LinkPartyView party) =>
        new(party.ProfileId, party.UserId, party.FirstName, party.LastName, party.FullName, party.Email,
            party.Detail1, party.Detail2);

    private static LinkedPsychologistResource ToPsychologist(LinkPartyView party) =>
        new(party.ProfileId, party.UserId, party.FirstName, party.LastName, party.FullName, party.Detail1,
            party.Detail2);
}
