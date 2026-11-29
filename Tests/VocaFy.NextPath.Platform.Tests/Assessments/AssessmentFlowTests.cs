using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.QuestionGeneration;
using VocaFy.NextPath.Platform.Assessments.Domain.Model;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using static VocaFy.NextPath.Platform.Tests.Assessments.TestData;

namespace VocaFy.NextPath.Platform.Tests.Assessments;

/// <summary>
///     End-to-end application flow over the real EF Core model (SQLite in memory): start attempt, generate,
///     validate, retry, fallback, persist the version, answer it and score it with the NextPath rules.
/// </summary>
public sealed class AssessmentFlowTests : IDisposable
{
    private readonly Database _database = new();
    private readonly FakeQuestionGenerator _generator = new();
    private readonly QuestionGenerationOptions _options = new() { Enabled = true, MaxGenerationsPerStudentPerDay = 3 };
    private readonly Guid _studentId = Guid.NewGuid();

    public void Dispose() => _database.Dispose();

    private async Task<AssessmentQuestionSet> StartAsync(Guid testId, Guid? studentId = null)
    {
        await using var context = _database.NewContext();
        var service = new AssessmentVersionCommandService(new VocationalTestRepository(context),
            new AssessmentVersionRepository(context), _generator, new UnitOfWork(context), Options.Create(_options),
            NullLogger<AssessmentVersionCommandService>.Instance);
        var result = await service.Handle(new StartAssessmentCommand(studentId ?? _studentId, testId), default);
        Assert.True(result.IsSuccess, result.Message);
        return result.Value!;
    }

    private async Task<(bool Success, AssessmentsError? Error, TestResult? Value)> SubmitAsync(
        SubmitTestResultCommand command)
    {
        await using var context = _database.NewContext();
        var service = new TestResultCommandService(new TestResultRepository(context),
            new VocationalTestRepository(context), new AssessmentVersionRepository(context), new UnitOfWork(context));
        var result = await service.Handle(command, default);
        return (result.IsSuccess, result.Error as AssessmentsError?, result.Value);
    }

    private AppDbContext Context() => _database.NewContext();

    [Fact]
    public async Task Generated_set_is_validated_persisted_and_traceable()
    {
        var test = await _database.SeedTestAsync();
        _generator.Enqueue(Response(ValidJson()));

        var set = await StartAsync(test.Id.Value);

        Assert.Equal(EQuestionSource.Generated, set.Version.Source);
        Assert.Equal(Blueprint.TotalQuestions, set.Questions.Count);
        Assert.All(set.Questions, q => Assert.Equal(new[] { "o1", "o2", "o3", "o4", "o5" }, q.Options.Select(o => o.Code)));

        await using var context = Context();
        var stored = await context.Set<AssessmentVersion>().Include(v => v.Questions).SingleAsync();
        Assert.Equal(_studentId, stored.StudentId);
        Assert.Equal(test.Id, stored.VocationalTestId);
        Assert.Equal("2.0", stored.TestVersion);
        Assert.Equal(Blueprint.Code, stored.BlueprintCode);
        Assert.Equal(Blueprint.Version, stored.BlueprintVersion);
        Assert.Equal("prompt-test-v1", stored.PromptVersion);
        Assert.Equal("gemini-test-model", stored.ModelId);
        Assert.Equal(Blueprint.TotalQuestions, stored.Questions.Count);
        Assert.All(stored.Questions, q =>
        {
            Assert.Null(q.VocationalTestId);
            Assert.NotNull(q.BlueprintDimension);
            Assert.Equal(5, q.Options.Count);
        });

        // The catalog of the test is untouched by generated questions.
        var catalog = await new VocationalTestRepository(context).FindWithQuestionsByIdAsNoTrackingAsync(test.Id.Value, default);
        Assert.Equal(2, catalog!.Questions.Count);

        // Only blueprint/catalog data reaches the provider, never the student id.
        var request = Assert.Single(_generator.Requests);
        Assert.Equal(test.Title, request.TestTitle);
        Assert.Equal(2, request.ApprovedExamples.Count);
        Assert.DoesNotContain(_studentId.ToString(), System.Text.Json.JsonSerializer.Serialize(request));
    }

    [Fact]
    public async Task Invalid_draft_is_retried_once_with_the_detected_errors()
    {
        var test = await _database.SeedTestAsync();
        _generator.Enqueue(Response("{\"questions\": []}"));
        _generator.Enqueue(Response(ValidJson()));

        var set = await StartAsync(test.Id.Value);

        Assert.Equal(EQuestionSource.Generated, set.Version.Source);
        Assert.Equal(2, _generator.Requests.Count);
        Assert.Empty(_generator.Requests[0].PreviousErrors);
        Assert.NotEmpty(_generator.Requests[1].PreviousErrors);
    }

    [Fact]
    public async Task Two_invalid_drafts_are_not_published_and_the_catalog_is_used()
    {
        var test = await _database.SeedTestAsync();
        _generator.Enqueue(Response("not json"));
        _generator.Enqueue(Response(Json(ValidQuestions().Take(3))));

        var set = await StartAsync(test.Id.Value);

        Assert.Equal(2, _generator.Requests.Count);
        Assert.Equal(EQuestionSource.Catalog, set.Version.Source);
        Assert.Equal("validation-failed", set.Version.FallbackReason);
        Assert.Equal(test.Questions.Select(q => q.Id), set.Questions.Select(q => q.Id));
        await using var context = Context();
        Assert.Equal(2, await context.Set<VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities.TestQuestion>().CountAsync());
    }

    [Fact]
    public async Task Unavailable_provider_falls_back_to_the_approved_catalog()
    {
        var test = await _database.SeedTestAsync();
        _generator.Enqueue(new QuestionGeneratorUnavailableException("gemini-http-503"));

        var set = await StartAsync(test.Id.Value);

        Assert.Equal(EQuestionSource.Catalog, set.Version.Source);
        Assert.Equal("generator-unavailable: gemini-http-503", set.Version.FallbackReason);
        Assert.Equal(2, set.Questions.Count);
    }

    [Fact]
    public async Task Feature_flag_off_and_ineligible_tests_never_call_the_provider()
    {
        var openTest = await _database.SeedTestAsync(ChoiceTestCommand("Test NextPath(IA)", ETestType.Open));
        var openSet = await StartAsync(openTest.Id.Value);

        _options.Enabled = false;
        var choiceTest = await _database.SeedTestAsync();
        var disabledSet = await StartAsync(choiceTest.Id.Value);

        Assert.Empty(_generator.Requests);
        Assert.Equal("test-type-not-eligible", openSet.Version.FallbackReason);
        Assert.Equal("generation-disabled", disabledSet.Version.FallbackReason);
    }

    [Fact]
    public async Task Open_version_is_reused_and_quota_limits_new_generations()
    {
        _options.MaxGenerationsPerStudentPerDay = 1;
        var test = await _database.SeedTestAsync();
        _generator.Enqueue(Response(ValidJson()));

        var first = await StartAsync(test.Id.Value);
        var resumed = await StartAsync(test.Id.Value);
        Assert.Equal(first.Version.Id, resumed.Version.Id);
        Assert.Single(_generator.Requests);

        // Completing the attempt closes the version; the next attempt hits the daily quota.
        var answers = first.Questions.ToDictionary(q => q.Id.Value, q => q.Options.First().Code);
        var submitted = await SubmitAsync(new SubmitTestResultCommand(_studentId, test.Id.Value,
            ETestResultStatus.Completed, answers, [], first.Version.Id.Value));
        Assert.True(submitted.Success);

        var next = await StartAsync(test.Id.Value);
        Assert.NotEqual(first.Version.Id, next.Version.Id);
        Assert.Equal("student-quota-exceeded", next.Version.FallbackReason);
        Assert.Single(_generator.Requests);
    }

    [Fact]
    public async Task Attempt_is_linked_to_its_version_and_scored_with_NextPath_rules()
    {
        var test = await _database.SeedTestAsync();
        _generator.Enqueue(Response(ValidJson()));
        var set = await StartAsync(test.Id.Value);

        // Always pick the "social" option: the deterministic analyzer must make Social dominant.
        var answers = set.Questions.ToDictionary(q => q.Id.Value,
            q => q.Options.Single(o => o.Area == EAffinityDimension.Social).Code);
        var result = await SubmitAsync(new SubmitTestResultCommand(_studentId, test.Id.Value,
            ETestResultStatus.Completed, answers, [], set.Version.Id.Value));

        Assert.True(result.Success);
        Assert.Equal(100, result.Value!.Scores.Social);
        Assert.Equal(20, result.Value.Scores.Artistic);
        Assert.StartsWith("S", result.Value.Scores.HollandCode);

        await using var context = Context();
        var stored = await context.Set<TestResult>().SingleAsync();
        Assert.Equal(set.Version.Id, stored.AssessmentVersionId);
        Assert.Equal(Blueprint.TotalQuestions, stored.Answers.Count);
        Assert.True(stored.IsCompleted);

        var query = new AssessmentVersionQueryService(new AssessmentVersionRepository(context),
            new VocationalTestRepository(context));
        var reloaded = await query.Handle(new GetAssessmentVersionByIdQuery(set.Version.Id.Value), default);
        Assert.Equal(set.Questions.Select(q => q.Id), reloaded!.Questions.Select(q => q.Id));
    }

    [Fact]
    public async Task Answers_outside_the_version_or_from_another_student_are_rejected()
    {
        var test = await _database.SeedTestAsync();
        _generator.Enqueue(Response(ValidJson()));
        var set = await StartAsync(test.Id.Value);

        var catalogAnswers = test.Questions.ToDictionary(q => q.Id.Value, _ => "o1");
        var wrongQuestions = await SubmitAsync(new SubmitTestResultCommand(_studentId, test.Id.Value,
            ETestResultStatus.Completed, catalogAnswers, [], set.Version.Id.Value));
        var otherStudent = await SubmitAsync(new SubmitTestResultCommand(Guid.NewGuid(), test.Id.Value,
            ETestResultStatus.Pending, new Dictionary<Guid, string>(), [], set.Version.Id.Value));
        var unknownVersion = await SubmitAsync(new SubmitTestResultCommand(_studentId, test.Id.Value,
            ETestResultStatus.Pending, new Dictionary<Guid, string>(), [], Guid.NewGuid()));

        Assert.Equal(AssessmentsError.InvalidAnswers, wrongQuestions.Error);
        Assert.Equal(AssessmentsError.AssessmentVersionMismatch, otherStudent.Error);
        Assert.Equal(AssessmentsError.AssessmentVersionNotFound, unknownVersion.Error);
    }

    [Fact]
    public async Task Legacy_attempts_without_version_keep_working()
    {
        var test = await _database.SeedTestAsync();
        var answers = test.Questions.ToDictionary(q => q.Id.Value, _ => "o1");

        var result = await SubmitAsync(new SubmitTestResultCommand(_studentId, test.Id.Value,
            ETestResultStatus.Completed, answers, []));

        Assert.True(result.Success);
        Assert.Null(result.Value!.AssessmentVersionId);
    }

    private sealed class FakeQuestionGenerator : IQuestionGenerator
    {
        private readonly Queue<object> _responses = new();
        public List<QuestionGenerationRequest> Requests { get; } = [];

        public void Enqueue(object responseOrException) => _responses.Enqueue(responseOrException);

        public Task<QuestionGenerationResponse> GenerateAsync(QuestionGenerationRequest request,
            CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return _responses.Dequeue() switch
            {
                Exception exception => Task.FromException<QuestionGenerationResponse>(exception),
                QuestionGenerationResponse response => Task.FromResult(response),
                _ => throw new InvalidOperationException()
            };
        }
    }
}
