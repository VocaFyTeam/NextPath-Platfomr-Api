using VocaFy.NextPath.Platform.Shared.Domain.Model.Errors;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Errors;

public static class IamErrors
{
    public static readonly Error UserNotFound =
        Error.NotFound("Iam.UserNotFound", "The specified user was not found.");

    public static readonly Error StudentNotFound =
        Error.NotFound("Iam.StudentNotFound", "The specified student was not found.");

    public static readonly Error PsychologistNotFound =
        Error.NotFound("Iam.PsychologistNotFound", "The specified psychologist was not found.");

    public static readonly Error EmailAlreadyTaken =
        Error.Conflict("Iam.EmailAlreadyTaken", "The email is already registered.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Iam.InvalidCredentials", "Invalid email or password.");

    public static readonly Error InvalidRole =
        Error.Validation("Iam.InvalidRole", "The role must be 'student' or 'psychologist'.");

    public static readonly Error WeakPassword =
        Error.Validation("Iam.WeakPassword", "Password must be 12 to 72 UTF-8 bytes and contain a letter and a number.");

    public static readonly Error MissingStudentData =
        Error.Validation("Iam.MissingStudentData", "Students must send schoolOrUniversity and currentCycle.");

    public static readonly Error MissingPsychologistData =
        Error.Validation("Iam.MissingPsychologistData", "Psychologists must send professionalLicense and specialty.");

    public static readonly Error InvalidLinkingCode =
        Error.Validation("Iam.InvalidLinkingCode", "No psychologist has the given linking code.");

    public static readonly Error InvalidOrExpiredResetToken =
        Error.Validation("Iam.InvalidOrExpiredResetToken", "The reset token is invalid, used or expired.");

    public static readonly Error ProfileOwnershipRequired =
        Error.Forbidden("Iam.ProfileOwnershipRequired", "You can only modify your own profile.");

    public static readonly Error StudentProfileRequired =
        Error.Forbidden("Iam.StudentProfileRequired", "Only students with a student profile can do this.");

    public static readonly Error PsychologistProfileRequired =
        Error.Forbidden("Iam.PsychologistProfileRequired", "Only psychologists with a psychologist profile can do this.");

    public static readonly Error StudentRequestNotFound =
        Error.NotFound("Iam.StudentRequestNotFound", "The specified support request was not found.");

    public static readonly Error AssignmentNotFound =
        Error.NotFound("Iam.AssignmentNotFound", "The specified assignment was not found.");

    public static readonly Error PendingRequestAlreadyExists =
        Error.Conflict("Iam.PendingRequestAlreadyExists", "You already have a pending request. Wait for the answer or cancel it before sending another one.");

    public static readonly Error StudentAlreadyLinked =
        Error.Conflict("Iam.StudentAlreadyLinked", "The student already has an active assignment with a psychologist.");

    public static readonly Error PsychologistNotAcceptingRequests =
        Error.Conflict("Iam.PsychologistNotAcceptingRequests", "The psychologist has paused new requests.");

    public static readonly Error PsychologistAtCapacity =
        Error.Conflict("Iam.PsychologistAtCapacity", "The psychologist has no free slots.");

    public static readonly Error RequestNotPending =
        Error.Conflict("Iam.RequestNotPending", "Only pending requests can be accepted, rejected or cancelled.");

    public static readonly Error RequestPreviouslyRejected =
        Error.Conflict("Iam.RequestPreviouslyRejected", "This psychologist already rejected your request. Choose a different psychologist.");

    public static readonly Error NotRequestParticipant =
        Error.Forbidden("Iam.NotRequestParticipant", "You can only manage your own requests.");

    public static readonly Error NotAssignmentParticipant =
        Error.Forbidden("Iam.NotAssignmentParticipant", "You can only manage your own assignments.");

    public static readonly Error AssignmentNotActive =
        Error.Conflict("Iam.AssignmentNotActive", "The assignment has already ended.");

    public static readonly Error InvalidCapacity =
        Error.Validation("Iam.InvalidCapacity", "The capacity must be between 1 and 50 students.");

    public static readonly Error CapacityBelowActiveStudents =
        Error.Conflict("Iam.CapacityBelowActiveStudents", "The capacity cannot be lower than your current number of active students.");

    public static readonly Error ConcurrentLinkChange =
        Error.Conflict("Iam.ConcurrentLinkChange", "The data changed while processing the operation (e.g. another request was accepted at the same time). Reload and try again.");

    public static Error InvalidLinkData(string detail) =>
        Error.Validation("Iam.InvalidLinkData", detail);

    public static readonly Error LinkChangeRequiresRequest =
        Error.Conflict("Iam.LinkChangeRequiresRequest", "The linked psychologist cannot be changed from the profile. Send a support request instead.");

    public static readonly Error InvalidLinkStatus =
        Error.Validation("Iam.InvalidLinkStatus", "Unknown status filter.");
}
