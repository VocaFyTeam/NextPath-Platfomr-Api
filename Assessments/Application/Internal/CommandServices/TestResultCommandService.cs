using VocaFy.NextPath.Platform.Assessments.Application.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Errors;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Domain.Repositories;
using VocaFy.NextPath.Platform.Assessments.Domain.Services;
using VocaFy.NextPath.Platform.Shared.Application.Model;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.CommandServices;

public class TestResultCommandService(
    ITestResultRepository testResultRepository,
    IVocationalTestRepository vocationalTestRepository,
    IAssessmentVersionRepository assessmentVersionRepository,
    IUnitOfWork unitOfWork) : ITestResultCommandService
{
    public async Task<Result<TestResult>> Handle(SubmitTestResultCommand command,
        CancellationToken cancellationToken)
    {
        var vocationalTest =
            await vocationalTestRepository.FindWithQuestionsByIdAsync(command.VocationalTestId, cancellationToken);
        if (vocationalTest is null)
            return Result<TestResult>.Failure(AssessmentsErrors.VocationalTestNotFound,
                AssessmentsError.VocationalTestNotFound);

        var version = await FindVersionAsync(command.AssessmentVersionId, cancellationToken);
        if (version.Error is { } versionError) return versionError;
        if (version.Value is { } found && !found.BelongsTo(command.StudentId, command.VocationalTestId))
            return Mismatch();

        var questions = QuestionsOf(vocationalTest, version.Value);
        if (!ContainsAllQuestions(questions, command.Answers.Keys))
            return Result<TestResult>.Failure(AssessmentsErrors.InvalidAnswers, AssessmentsError.InvalidAnswers);

        var testResult = new TestResult(command.StudentId, vocationalTest, version.Value);
        ApplyAnswers(testResult, questions, command.Status, command.Answers, command.CareerMatches);

        await testResultRepository.AddAsync(testResult, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<TestResult>.Success(testResult);
    }

    public async Task<Result<TestResult>> Handle(UpdateTestResultCommand command,
        CancellationToken cancellationToken)
    {
        var testResult = await testResultRepository.FindByResultIdAsync(command.TestResultId, cancellationToken);
        if (testResult is null)
            return Result<TestResult>.Failure(AssessmentsErrors.TestResultNotFound,
                AssessmentsError.TestResultNotFound);

        if (testResult.IsCompleted)
            return Result<TestResult>.Failure(AssessmentsErrors.TestResultAlreadyCompleted,
                AssessmentsError.TestResultAlreadyCompleted);

        var vocationalTest = await vocationalTestRepository.FindWithQuestionsByIdAsync(
            testResult.VocationalTestId.Value, cancellationToken);
        if (vocationalTest is null)
            return Result<TestResult>.Failure(AssessmentsErrors.VocationalTestNotFound,
                AssessmentsError.VocationalTestNotFound);

        var versionId = command.AssessmentVersionId ?? testResult.AssessmentVersionId?.Value;
        var version = await FindVersionAsync(versionId, cancellationToken);
        if (version.Error is { } versionError) return versionError;
        if (version.Value is { } found)
        {
            if (!found.BelongsTo(testResult.StudentId, vocationalTest.Id.Value)) return Mismatch();
            if (testResult.AssessmentVersionId != found.Id) testResult.UseAssessmentVersion(found);
        }

        var questions = QuestionsOf(vocationalTest, version.Value);
        if (!ContainsAllQuestions(questions, command.Answers.Keys))
            return Result<TestResult>.Failure(AssessmentsErrors.InvalidAnswers, AssessmentsError.InvalidAnswers);

        ApplyAnswers(testResult, questions, command.Status, command.Answers, command.CareerMatches);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<TestResult>.Success(testResult);
    }

    private async Task<(AssessmentVersion? Value, Result<TestResult>? Error)> FindVersionAsync(Guid? versionId,
        CancellationToken cancellationToken)
    {
        if (versionId is null) return (null, null);
        var version = await assessmentVersionRepository.FindWithQuestionsByIdAsNoTrackingAsync(versionId.Value,
            cancellationToken);
        return version is null
            ? (null, Result<TestResult>.Failure(AssessmentsErrors.AssessmentVersionNotFound,
                AssessmentsError.AssessmentVersionNotFound))
            : (version, null);
    }

    private static Result<TestResult> Mismatch() =>
        Result<TestResult>.Failure(AssessmentsErrors.AssessmentVersionMismatch,
            AssessmentsError.AssessmentVersionMismatch);

    /// <summary>Attempts without a version (legacy) are scored with the catalog questions of the test.</summary>
    private static List<TestQuestion> QuestionsOf(VocationalTest test, AssessmentVersion? version) =>
        (version?.QuestionsOf(test) ?? test.Questions).ToList();

    /// <summary>Business rule: every answered question must belong to the question set of the attempt.</summary>
    private static bool ContainsAllQuestions(IEnumerable<TestQuestion> questions, IEnumerable<Guid> questionIds)
    {
        var ids = questions.Select(question => question.Id.Value).ToHashSet();
        return questionIds.All(ids.Contains);
    }

    private static void ApplyAnswers(TestResult testResult, IEnumerable<TestQuestion> questions,
        ETestResultStatus status, IReadOnlyDictionary<Guid, string> answers, IEnumerable<CareerMatch> careerMatches)
    {
        if (status == ETestResultStatus.Completed)
        {
            var scores = AffinityAnalyzer.Analyze(questions, answers);
            testResult.Complete(answers, scores, careerMatches);
        }
        else
        {
            testResult.SaveProgress(answers);
        }
    }
}
