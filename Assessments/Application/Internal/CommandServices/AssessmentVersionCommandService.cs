using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VocaFy.NextPath.Platform.Assessments.Application.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.QuestionGeneration;
using VocaFy.NextPath.Platform.Assessments.Domain.Model;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Errors;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Application.Model;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.CommandServices;

/// <summary>
///     Coordinates the start of an attempt: reuses an open version, or asks the generator for the complete
///     question set once, validates it (one corrective retry), freezes it as an <see cref="AssessmentVersion" />
///     and falls back to the approved catalog when generation is disabled, over quota or fails.
/// </summary>
public class AssessmentVersionCommandService(
    IVocationalTestRepository vocationalTestRepository,
    IAssessmentVersionRepository assessmentVersionRepository,
    IQuestionGenerator questionGenerator,
    IUnitOfWork unitOfWork,
    IOptions<QuestionGenerationOptions> options,
    ILogger<AssessmentVersionCommandService> logger) : IAssessmentVersionCommandService
{
    private const int MaxApprovedExamples = 3;
    private readonly AssessmentBlueprint _blueprint = AssessmentBlueprint.Default;
    private readonly QuestionGenerationOptions _options = options.Value;

    public async Task<Result<AssessmentQuestionSet>> Handle(StartAssessmentCommand command,
        CancellationToken cancellationToken)
    {
        var test = await vocationalTestRepository.FindWithQuestionsByIdAsync(command.VocationalTestId,
            cancellationToken);
        if (test is null || !test.IsVisibleTo(null, command.StudentId))
            return Result<AssessmentQuestionSet>.Failure(AssessmentsErrors.VocationalTestNotFound,
                AssessmentsError.VocationalTestNotFound);

        // A generated set is immutable and reused until the attempt is completed: no new call per visit.
        var open = await assessmentVersionRepository.FindLatestOpenAsync(command.StudentId, test.Id.Value,
            cancellationToken);
        if (open is { IsGenerated: true })
            return Result<AssessmentQuestionSet>.Success(AssessmentQuestionSet.Of(open, test));

        var (version, fallbackReason) = await TryGenerateAsync(test, command.StudentId, cancellationToken);
        if (version is null)
        {
            if (open is not null) return Result<AssessmentQuestionSet>.Success(AssessmentQuestionSet.Of(open, test));
            version = AssessmentVersion.FromCatalog(test, command.StudentId, fallbackReason!);
        }

        await assessmentVersionRepository.AddAsync(version, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<AssessmentQuestionSet>.Success(AssessmentQuestionSet.Of(version, test));
    }

    private async Task<(AssessmentVersion? Version, string? FallbackReason)> TryGenerateAsync(VocationalTest test, Guid studentId,
        CancellationToken cancellationToken)
    {
        if (await GetIneligibilityReasonAsync(test, studentId, cancellationToken) is { } reason)
            return Fallback(test, reason);

        var request = new QuestionGenerationRequest(_blueprint, test.Title, ApprovedExamplesOf(test), []);
        var attempts = 1 + Math.Max(0, _options.MaxValidationRetries);
        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            var stopwatch = Stopwatch.StartNew();
            QuestionGenerationResponse response;
            try
            {
                response = await questionGenerator.GenerateAsync(request, cancellationToken);
            }
            catch (QuestionGeneratorUnavailableException exception)
            {
                return Fallback(test, $"generator-unavailable: {exception.Message}");
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Unexpected question generator failure for test {TestId}", test.Id.Value);
                return Fallback(test, "generator-error");
            }

            var validation = GeneratedQuestionSetValidator.Validate(response.Json, _blueprint);
            logger.LogInformation(
                "Question generation attempt {Attempt}/{Attempts} for test {TestId}: model {Model}, prompt {Prompt}, blueprint {Blueprint}, valid {Valid}, errors {ErrorCount}, {ElapsedMs} ms",
                attempt, attempts, test.Id.Value, response.ModelId, response.PromptVersion, _blueprint.Version,
                validation.IsValid, validation.Errors.Count, stopwatch.ElapsedMilliseconds);

            if (validation.IsValid)
                return (AssessmentVersion.FromGeneratedQuestions(test, studentId, _blueprint,
                    response.PromptVersion, response.ModelId, ShuffleOptions(validation.Questions)), null);

            // Problems are logged as metadata only: never the prompt or student data.
            foreach (var error in validation.Errors.Take(10))
                logger.LogWarning("Generated question set rejected for test {TestId}: {ValidationError}",
                    test.Id.Value, error);
            request = request with { PreviousErrors = validation.Errors.Take(15).ToList() };
        }

        return Fallback(test, "validation-failed");
    }

    private async Task<string?> GetIneligibilityReasonAsync(VocationalTest test, Guid studentId,
        CancellationToken cancellationToken)
    {
        if (test.AuthorPsychologistId is not null) return "psychologist-approved-test";
        if (!_options.Enabled) return "generation-disabled";
        if (!_options.EligibleTestTypes.Contains(test.Type)) return "test-type-not-eligible";
        var generatedToday = await assessmentVersionRepository.CountGeneratedByStudentSinceAsync(studentId,
            DateTime.UtcNow.AddDays(-1), cancellationToken);
        return generatedToday >= _options.MaxGenerationsPerStudentPerDay ? "student-quota-exceeded" : null;
    }

    private (AssessmentVersion? Version, string? FallbackReason) Fallback(VocationalTest test, string reason)
    {
        var level = reason is "generation-disabled" or "test-type-not-eligible" or "psychologist-approved-test" ? LogLevel.Debug : LogLevel.Warning;
        logger.Log(level, "Using approved catalog questions for test {TestId}: {Reason}", test.Id.Value, reason);
        return (null, reason);
    }

    private static List<ReferenceQuestion> ApprovedExamplesOf(VocationalTest test) =>
        test.OrderedQuestions
            .Where(question => !question.IsOpen && question.Options.Count > 1)
            .Take(MaxApprovedExamples)
            .Select(question => new ReferenceQuestion(question.Text,
                question.Options.Select(option => option.Text).ToList()))
            .ToList();

    /// <summary>Random option order avoids the same affinity dimension always being in the same position.</summary>
    private static IEnumerable<GeneratedQuestionData> ShuffleOptions(IEnumerable<GeneratedQuestionData> questions) =>
        questions.Select(question =>
        {
            var shuffled = question.Options.ToArray();
            Random.Shared.Shuffle(shuffled);
            return question with
            {
                Options = shuffled.Select((option, index) => option with { Code = $"o{index + 1}" }).ToList()
            };
        });
}
