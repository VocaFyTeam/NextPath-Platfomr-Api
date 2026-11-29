namespace VocaFy.NextPath.Platform.Assessments.Domain.Model;

public enum AssessmentsError
{
    None,
    VocationalTestNotFound,
    TestResultNotFound,
    DuplicateVocationalTestTitle,
    InvalidAnswers,
    TestResultAlreadyCompleted,
    AssessmentVersionNotFound,
    AssessmentVersionMismatch,
    PsychologistRoleRequired,
    NotTestAuthor,
    TestIsNotDraft,
    InvalidTestDraft,
    StudentNotLinked,
    TestGeneratorUnavailable,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
