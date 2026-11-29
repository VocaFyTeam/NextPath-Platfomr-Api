using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.AI.Gemini;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using static VocaFy.NextPath.Platform.Tests.Assessments.TestData;

namespace VocaFy.NextPath.Platform.Tests.Assessments;

public class GeminiTestDraftLiveIntegrationTests
{
    [GeminiLiveFact]
    public Task Real_Gemini_call_returns_a_valid_test_draft() => AssertValidDraftAsync(10);

    [GeminiLiveFact]
    public Task Real_Gemini_call_returns_a_valid_draft_with_the_maximum_questions() =>
        AssertValidDraftAsync(TestDraftContent.MaxQuestions);

    [GeminiLiveFact]
    public async Task Real_Gemini_draft_is_generated_and_persisted_as_draft()
    {
        using var database = new Database();
        var psychologistUser = Guid.NewGuid();
        var psychologistId = Guid.NewGuid();
        await using (var context = database.NewContext())
        {
            var service = new VocationalTestDraftCommandService(new VocationalTestRepository(context),
                NewGenerator(), new ExternalIamService(new PsychologistOnlyIam(psychologistUser, psychologistId)),
                new UnitOfWork(context), NullLogger<VocationalTestDraftCommandService>.Instance);
            var result = await service.Handle(new GenerateTestDraftCommand(psychologistUser, null,
                new TestDraftBrief("Explorar intereses tecnologicos", "Tecnologia", 5, null, [], null)), default);
            Assert.True(result.IsSuccess, result.Message);
        }

        await using (var context = database.NewContext())
        {
            var stored = Assert.Single(await new VocationalTestRepository(context).ListOrderedAsNoTrackingAsync(default));
            Assert.True(stored.IsDraft);
            Assert.Equal(psychologistId, stored.AuthorPsychologistId);
            var withQuestions = await new VocationalTestRepository(context)
                .FindWithQuestionsByIdAsNoTrackingAsync(stored.Id.Value, default);
            Assert.Equal(5, withQuestions!.Questions.Count);
        }
    }

    private static GeminiTestDraftGenerator NewGenerator()
    {
        var options = new GeminiOptions { ApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")! };
        var client = new HttpClient
        {
            BaseAddress = new Uri(options.BaseUrl),
            Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds + 5)
        };
        return new GeminiTestDraftGenerator(new GeminiQuestionGenerator(client, Options.Create(options),
            NullLogger<GeminiQuestionGenerator>.Instance));
    }

    private static async Task AssertValidDraftAsync(int questionCount)
    {
        var options = new GeminiOptions { ApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")! };
        var client = new HttpClient
        {
            BaseAddress = new Uri(options.BaseUrl),
            Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds + 5)
        };
        var generator = new GeminiTestDraftGenerator(new GeminiQuestionGenerator(client, Options.Create(options),
            NullLogger<GeminiQuestionGenerator>.Instance));
        var brief = new TestDraftBrief("Identificar intereses en carreras de salud", "Ciencias de la salud", questionCount,
            "Lenguaje sencillo para estudiantes de 5to de secundaria", [], null);

        var draft = await generator.GenerateAsync(brief, default);

        Assert.Null(draft.Content.Validate());
        Assert.Equal(questionCount, draft.Content.Questions.Count);
    }

    private sealed class PsychologistOnlyIam(Guid userId, Guid psychologistId) : IIamContextFacade
    {
        public Task<Guid> FetchPsychologistIdByUserId(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(id == userId ? psychologistId : Guid.Empty);

        public Task<Guid> FetchStudentIdByUserId(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Guid.Empty);

        public Task<bool> ExistsPsychologistById(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(id == psychologistId);

        public Task<bool> ExistsStudentById(Guid id, CancellationToken cancellationToken) => Task.FromResult(false);

        public Task<string> FetchEmailByUserId(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(string.Empty);

        public Task<bool> HasActiveAssignment(Guid psychologist, Guid student, CancellationToken cancellationToken) =>
            Task.FromResult(false);

        public Task<IReadOnlyList<Guid>> FetchLinkedStudentIdsByPsychologistUserId(Guid id,
            CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Guid>>([]);

        public Task<IReadOnlyList<Guid>> FetchLinkedPsychologistIdsByStudentId(Guid id,
            CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Guid>>([]);
    }
}
