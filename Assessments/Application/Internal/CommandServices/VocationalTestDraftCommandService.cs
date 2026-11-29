using Microsoft.Extensions.Logging;
using VocaFy.NextPath.Platform.Assessments.Application.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Errors;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Application.Model;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.CommandServices;

public class VocationalTestDraftCommandService(
    IVocationalTestRepository vocationalTestRepository,
    IVocationalTestDraftGenerator draftGenerator,
    ExternalIamService externalIamService,
    IUnitOfWork unitOfWork,
    ILogger<VocationalTestDraftCommandService> logger) : IVocationalTestDraftCommandService
{
    private const int MaxGenerationAttempts = 2;

    public async Task<Result<TestDraftGeneration>> Handle(GenerateTestDraftCommand command,
        CancellationToken cancellationToken)
    {
        var brief = command.Brief;
        if (string.IsNullOrWhiteSpace(brief.Objective) ||
            brief.QuestionCount is < TestDraftContent.MinQuestions or > TestDraftContent.MaxQuestions)
            return Result<TestDraftGeneration>.Failure(
                AssessmentsErrors.InvalidTestDraft(
                    $"Send the objective and between {TestDraftContent.MinQuestions} and {TestDraftContent.MaxQuestions} questions."),
                AssessmentsError.InvalidTestDraft);

        var requester = await externalIamService.ResolveAsync(command.UserId, cancellationToken);
        if (requester.PsychologistId is null)
            return Result<TestDraftGeneration>.Failure(AssessmentsErrors.PsychologistRoleRequired,
                AssessmentsError.PsychologistRoleRequired);

        VocationalTest? draft = null;
        if (command.DraftId is not null)
        {
            var owned = await FindEditableDraftAsync(command.DraftId.Value, requester.PsychologistId.Value,
                cancellationToken);
            if (owned.IsFailure) return Result<TestDraftGeneration>.Failure(owned.DomainError, owned.Error!);
            draft = owned.Value!;
            brief = brief with { CurrentDraft = ToContent(draft) };
        }

        var generation = await GenerateValidDraftAsync(brief, cancellationToken);
        if (generation.IsFailure)
            return Result<TestDraftGeneration>.Failure(generation.DomainError, generation.Error!);
        var generated = generation.Value!;

        if (draft is null)
        {
            draft = VocationalTest.CreateDraft(requester.PsychologistId.Value, generated.Content);
            await vocationalTestRepository.AddAsync(draft, cancellationToken);
        }
        else
        {
            vocationalTestRepository.RemoveQuestions(draft.Questions.ToList());
            draft.ReviseDraft(generated.Content);
        }

        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<TestDraftGeneration>.Success(new TestDraftGeneration(draft, generated.AssistantMessage));
    }

    public async Task<Result<VocationalTest>> Handle(UpdateTestDraftCommand command,
        CancellationToken cancellationToken)
    {
        if (command.Content.Validate() is { } problem)
            return Result<VocationalTest>.Failure(AssessmentsErrors.InvalidTestDraft(problem),
                AssessmentsError.InvalidTestDraft);

        var requester = await externalIamService.ResolveAsync(command.UserId, cancellationToken);
        if (requester.PsychologistId is null)
            return Result<VocationalTest>.Failure(AssessmentsErrors.PsychologistRoleRequired,
                AssessmentsError.PsychologistRoleRequired);

        var owned = await FindEditableDraftAsync(command.TestId, requester.PsychologistId.Value, cancellationToken);
        if (owned.IsFailure) return owned;

        var draft = owned.Value!;
        vocationalTestRepository.RemoveQuestions(draft.Questions.ToList());
        draft.ReviseDraft(command.Content);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<VocationalTest>.Success(draft);
    }

    public async Task<Result<VocationalTest>> Handle(PublishVocationalTestCommand command,
        CancellationToken cancellationToken)
    {
        var requester = await externalIamService.ResolveAsync(command.UserId, cancellationToken);
        if (requester.PsychologistId is null)
            return Result<VocationalTest>.Failure(AssessmentsErrors.PsychologistRoleRequired,
                AssessmentsError.PsychologistRoleRequired);

        var test = await vocationalTestRepository.FindWithQuestionsByIdAsync(command.TestId, cancellationToken);
        if (test is null)
            return Result<VocationalTest>.Failure(AssessmentsErrors.VocationalTestNotFound,
                AssessmentsError.VocationalTestNotFound);
        if (!test.IsAuthoredBy(requester.PsychologistId.Value))
            return Result<VocationalTest>.Failure(AssessmentsErrors.NotTestAuthor, AssessmentsError.NotTestAuthor);
        if (test.Questions.Count < TestDraftContent.MinQuestions)
            return Result<VocationalTest>.Failure(
                AssessmentsErrors.InvalidTestDraft($"A test needs at least {TestDraftContent.MinQuestions} questions."),
                AssessmentsError.InvalidTestDraft);

        foreach (var studentId in command.StudentIds.Distinct())
            if (!await externalIamService.HasActiveAssignment(requester.PsychologistId.Value, studentId,
                    cancellationToken))
                return Result<VocationalTest>.Failure(AssessmentsErrors.StudentNotLinked(studentId),
                    AssessmentsError.StudentNotLinked);

        test.Publish(command.StudentIds);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<VocationalTest>.Success(test);
    }

    public async Task<Result> Handle(DeleteTestDraftCommand command, CancellationToken cancellationToken)
    {
        var requester = await externalIamService.ResolveAsync(command.UserId, cancellationToken);
        if (requester.PsychologistId is null)
            return Result.Failure(AssessmentsErrors.PsychologistRoleRequired, AssessmentsError.PsychologistRoleRequired);

        var owned = await FindEditableDraftAsync(command.TestId, requester.PsychologistId.Value, cancellationToken);
        if (owned.IsFailure) return Result.Failure(owned.DomainError, owned.Error!);

        vocationalTestRepository.Remove(owned.Value!);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result.Success();
    }

    private async Task<Result<GeneratedTestDraft>> GenerateValidDraftAsync(TestDraftBrief brief,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxGenerationAttempts; attempt++)
        {
            try
            {
                var generated = await draftGenerator.GenerateAsync(brief, cancellationToken);
                if (generated.Content.Validate() is not { } problem)
                    return Result<GeneratedTestDraft>.Success(generated);
                logger.LogWarning("AI test draft rejected (attempt {Attempt}/{Attempts}): {Problem}", attempt,
                    MaxGenerationAttempts, problem);
            }
            catch (QuestionGeneratorUnavailableException exception) when (exception.Message == "gemini-not-configured")
            {
                logger.LogError("AI test draft generation is not configured: set Gemini:ApiKey on the server");
                return Result<GeneratedTestDraft>.Failure(AssessmentsErrors.TestGeneratorNotConfigured,
                    AssessmentsError.TestGeneratorNotConfigured);
            }
            catch (QuestionGeneratorUnavailableException exception)
                when (exception.Message.StartsWith("gemini-invalid", StringComparison.Ordinal))
            {
                logger.LogWarning("AI test draft response could not be read (attempt {Attempt}/{Attempts}): {Reason}",
                    attempt, MaxGenerationAttempts, exception.Message);
            }
            catch (QuestionGeneratorUnavailableException exception)
            {
                logger.LogError("AI provider unavailable for test drafts: {Reason}", exception.Message);
                return Result<GeneratedTestDraft>.Failure(AssessmentsErrors.TestGeneratorUnavailable,
                    AssessmentsError.TestGeneratorUnavailable);
            }
        }

        return Result<GeneratedTestDraft>.Failure(AssessmentsErrors.TestGeneratorInvalidResponse,
            AssessmentsError.TestGeneratorInvalidResponse);
    }

    private async Task<Result<VocationalTest>> FindEditableDraftAsync(Guid testId, Guid psychologistId,
        CancellationToken cancellationToken)
    {
        var test = await vocationalTestRepository.FindWithQuestionsByIdAsync(testId, cancellationToken);
        if (test is null)
            return Result<VocationalTest>.Failure(AssessmentsErrors.VocationalTestNotFound,
                AssessmentsError.VocationalTestNotFound);
        if (!test.IsAuthoredBy(psychologistId))
            return Result<VocationalTest>.Failure(AssessmentsErrors.NotTestAuthor, AssessmentsError.NotTestAuthor);
        return test.IsDraft
            ? Result<VocationalTest>.Success(test)
            : Result<VocationalTest>.Failure(AssessmentsErrors.TestIsNotDraft, AssessmentsError.TestIsNotDraft);
    }

    private static TestDraftContent ToContent(VocationalTest test) =>
        new(test.Title, test.Description, test.Instructions, test.DurationMinutes, test.ResultsGuide,
            test.OrderedQuestions.Select(question => new TestQuestionData(question.Order, question.Type,
                question.Text, question.Area, question.Placeholder,
                question.Options.Select(option => new QuestionOptionData(option.Code, option.Text, option.Area))))
                .ToList());
}
