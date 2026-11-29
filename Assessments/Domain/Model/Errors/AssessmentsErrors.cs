using VocaFy.NextPath.Platform.Shared.Domain.Model.Errors;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Errors;

public static class AssessmentsErrors
{
    public static readonly Error VocationalTestNotFound =
        Error.NotFound("Assessments.VocationalTestNotFound", "The specified vocational test was not found.");

    public static readonly Error TestResultNotFound =
        Error.NotFound("Assessments.TestResultNotFound", "The specified test result was not found.");

    public static readonly Error InvalidAnswers =
        Error.Validation("Assessments.InvalidAnswers", "Some answers do not belong to the vocational test.");

    public static readonly Error TestResultAlreadyCompleted =
        Error.Conflict("Assessments.TestResultAlreadyCompleted", "A completed test result cannot be modified.");

    public static readonly Error AssessmentVersionNotFound =
        Error.NotFound("Assessments.AssessmentVersionNotFound", "The specified assessment version was not found.");

    public static readonly Error AssessmentVersionMismatch =
        Error.Validation("Assessments.AssessmentVersionMismatch",
            "The assessment version does not belong to this student and vocational test.");

    public static readonly Error PsychologistRoleRequired =
        Error.Forbidden("Assessments.PsychologistRoleRequired", "Only psychologists can create tests with AI.");

    public static readonly Error NotTestAuthor =
        Error.Forbidden("Assessments.NotTestAuthor", "Only the psychologist who created the test can change it.");

    public static readonly Error TestIsNotDraft =
        Error.Conflict("Assessments.TestIsNotDraft", "Only drafts can be edited or deleted.");

    public static readonly Error TestGeneratorUnavailable =
        Error.Unexpected("Assessments.TestGeneratorUnavailable",
            "The AI provider (Gemini) is not responding right now. Try again in a few minutes.");

    public static readonly Error TestGeneratorNotConfigured =
        Error.Unexpected("Assessments.TestGeneratorNotConfigured",
            "The AI assistant is not configured on the server. Ask the administrator to set the Gemini API key.");

    public static readonly Error TestGeneratorInvalidResponse =
        Error.Unexpected("Assessments.TestGeneratorInvalidResponse",
            "The AI returned an incomplete test. Try again or adjust the request (for example, fewer questions).");

    public static Error InvalidTestDraft(string detail) => Error.Validation("Assessments.InvalidTestDraft", detail);

    public static Error StudentNotLinked(Guid studentId) =>
        Error.Forbidden("Assessments.StudentNotLinked",
            $"The student {studentId} has no active assignment with you.");

    public static Error DuplicateVocationalTestTitle(string title) =>
        Error.Conflict("Assessments.DuplicateVocationalTestTitle",
            $"A vocational test with the title '{title}' already exists.");
}
