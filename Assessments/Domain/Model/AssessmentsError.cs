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
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
