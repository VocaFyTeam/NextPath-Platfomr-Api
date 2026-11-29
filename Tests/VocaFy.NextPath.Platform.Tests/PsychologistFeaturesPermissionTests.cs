using VocaFy.NextPath.Platform.Assessments.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.Counseling.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.Counseling.Application.Internal.QueryServices;
using VocaFy.NextPath.Platform.Counseling.Domain.Model;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Counseling.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.VocationalResources.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.VocationalResources.Application.Internal.QueryServices;
using VocaFy.NextPath.Platform.VocationalResources.Domain.Model;
using VocaFy.NextPath.Platform.VocationalResources.Domain.Model.Commands;
using VocaFy.NextPath.Platform.VocationalResources.Domain.Model.Queries;
using VocaFy.NextPath.Platform.VocationalResources.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using static VocaFy.NextPath.Platform.Tests.Assessments.TestData;
using AssessmentsIam = VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices.ExternalIamService;
using CounselingIam = VocaFy.NextPath.Platform.Counseling.Application.Internal.OutboundServices.ExternalIamService;
using ResourcesIam = VocaFy.NextPath.Platform.VocationalResources.Application.Internal.OutboundServices.ExternalIamService;

namespace VocaFy.NextPath.Platform.Tests;

public sealed class PsychologistFeaturesPermissionTests : IDisposable
{
    private readonly Database _database = new();
    private readonly FakeIam _iam = new();

    private readonly Guid _psychologistUser = Guid.NewGuid();
    private readonly Guid _otherPsychologistUser = Guid.NewGuid();
    private readonly Guid _linkedStudentUser = Guid.NewGuid();
    private readonly Guid _unlinkedStudentUser = Guid.NewGuid();

    public PsychologistFeaturesPermissionTests()
    {
        _iam.Psychologists[_psychologistUser] = Guid.NewGuid();
        _iam.Psychologists[_otherPsychologistUser] = Guid.NewGuid();
        _iam.Students[_linkedStudentUser] = Guid.NewGuid();
        _iam.Students[_unlinkedStudentUser] = Guid.NewGuid();
        _iam.Links.Add((_iam.Psychologists[_psychologistUser], _iam.Students[_linkedStudentUser]));
    }

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task AiTestStaysDraftUntilThePsychologistPublishesItToLinkedStudents()
    {
        var generated = await DraftServiceAsync(service => service.Handle(new GenerateTestDraftCommand(
            _psychologistUser, null, new TestDraftBrief("Explorar intereses", "Tecnologia", 3, null, [], null)), default));
        Assert.True(generated.IsSuccess);
        Assert.True(generated.Value!.Test.IsDraft);
        var testId = generated.Value.Test.Id.Value;

        Assert.Empty(await TestsVisibleToAsync(_linkedStudentUser));
        Assert.Single(await TestsVisibleToAsync(_psychologistUser));
        Assert.Empty(await TestsVisibleToAsync(_otherPsychologistUser));

        var revised = await DraftServiceAsync(service => service.Handle(new GenerateTestDraftCommand(
            _psychologistUser, testId, new TestDraftBrief("Explorar intereses", null, 4, null, [], null)), default));
        Assert.Equal(4, revised.Value!.Test.Questions.Count);

        var foreignEdit = await DraftServiceAsync(service =>
            service.Handle(new DeleteTestDraftCommand(_otherPsychologistUser, testId), default));
        Assert.Equal(AssessmentsError.NotTestAuthor, foreignEdit.Error);

        var toUnlinked = await DraftServiceAsync(service => service.Handle(new PublishVocationalTestCommand(
            _psychologistUser, testId, [_iam.Students[_unlinkedStudentUser]]), default));
        Assert.Equal(AssessmentsError.StudentNotLinked, toUnlinked.Error);

        var published = await DraftServiceAsync(service => service.Handle(new PublishVocationalTestCommand(
            _psychologistUser, testId, [_iam.Students[_linkedStudentUser]]), default));
        Assert.True(published.IsSuccess);

        Assert.Single(await TestsVisibleToAsync(_linkedStudentUser));
        Assert.Empty(await TestsVisibleToAsync(_unlinkedStudentUser));
        await using (var context = _database.NewContext())
        {
            var queries = new VocationalTestQueryService(new VocationalTestRepository(context), new AssessmentsIam(_iam));
            Assert.Equal(4, (await queries.Handle(
                new GetTestQuestionsByVocationalTestIdQuery(testId, _linkedStudentUser), default)).Count());
            Assert.Empty(await queries.Handle(
                new GetTestQuestionsByVocationalTestIdQuery(testId, _unlinkedStudentUser), default));
        }

        var editPublished = await DraftServiceAsync(service =>
            service.Handle(new DeleteTestDraftCommand(_psychologistUser, testId), default));
        Assert.Equal(AssessmentsError.TestIsNotDraft, editPublished.Error);
    }

    [Theory]
    [InlineData("gemini-not-configured", AssessmentsError.TestGeneratorNotConfigured)]
    [InlineData("gemini-http-429", AssessmentsError.TestGeneratorUnavailable)]
    [InlineData("gemini-invalid-json", AssessmentsError.TestGeneratorInvalidResponse)]
    public async Task AiProviderFailuresReturnAClearErrorAndPersistNothing(string reason, AssessmentsError expected)
    {
        var generator = new FailingDraftGenerator(reason);
        var result = await DraftServiceAsync(service => service.Handle(new GenerateTestDraftCommand(
            _psychologistUser, null, new TestDraftBrief("Objetivo", null, 5, null, [], null)), default), generator);

        Assert.Equal(expected, result.Error);
        Assert.Equal(reason.StartsWith("gemini-invalid") ? 2 : 1, generator.Calls);
        Assert.Empty(await TestsVisibleToAsync(_psychologistUser));
    }

    private async Task<T> DraftServiceAsync<T>(Func<VocationalTestDraftCommandService, Task<T>> action,
        IVocationalTestDraftGenerator? generator = null)
    {
        await using var context = _database.NewContext();
        return await action(new VocationalTestDraftCommandService(new VocationalTestRepository(context),
            generator ?? new FakeDraftGenerator(), new AssessmentsIam(_iam), new UnitOfWork(context),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<VocationalTestDraftCommandService>.Instance));
    }

    private async Task<List<VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates.VocationalTest>> TestsVisibleToAsync(Guid userId)
    {
        await using var context = _database.NewContext();
        var queries = new VocationalTestQueryService(new VocationalTestRepository(context), new AssessmentsIam(_iam));
        return (await queries.Handle(new GetAllVocationalTestsQuery(userId), default)).ToList();
    }

    [Fact]
    public async Task OnlyLinkedParticipantsCanStartAndReadConversations()
    {
        await using var context = _database.NewContext();
        var conversations = new ConversationRepository(context);
        var messages = new MessageRepository(context);
        var commands = new MessagingCommandService(conversations, messages, new CounselingIam(_iam),
            new UnitOfWork(context));
        var queries = new MessagingQueryService(conversations, messages, new CounselingIam(_iam));
        var psychologistId = _iam.Psychologists[_psychologistUser];

        var unlinked = await commands.Handle(new StartConversationCommand(_psychologistUser,
            _iam.Students[_unlinkedStudentUser], "Ana", null, psychologistId, "Ernesto", null), default);
        Assert.Equal(CounselingError.StudentNotLinked, unlinked.Error);

        var started = await commands.Handle(new StartConversationCommand(_psychologistUser,
            _iam.Students[_linkedStudentUser], "Luis", null, psychologistId, "Ernesto", null), default);
        Assert.True(started.IsSuccess);
        var conversationId = started.Value!.Id.Value;

        var again = await commands.Handle(new StartConversationCommand(_linkedStudentUser,
            _iam.Students[_linkedStudentUser], "Luis", null, psychologistId, "Ernesto", null), default);
        Assert.Equal(conversationId, again.Value!.Id.Value);

        var sent = await commands.Handle(new SendMessageCommand(_linkedStudentUser, conversationId, "Hola", null),
            default);
        Assert.Equal("student", sent.Value!.SenderRole);

        Assert.Single((await queries.Handle(new GetMessagesByConversationIdQuery(_psychologistUser, conversationId),
            default)).Value!);
        Assert.Single((await queries.Handle(new GetConversationsQuery(_psychologistUser, null, null), default)).Value!);

        var intruder = await queries.Handle(new GetMessagesByConversationIdQuery(_otherPsychologistUser,
            conversationId), default);
        Assert.Equal(CounselingError.NotConversationParticipant, intruder.Error);
        Assert.Empty((await queries.Handle(new GetConversationsQuery(_unlinkedStudentUser, null, null), default))
            .Value!);
    }

    [Fact]
    public async Task ResourcesAreVisibleOnlyToTheOwnerAndItsLinkedStudents()
    {
        await using var context = _database.NewContext();
        var repository = new VocationalResourceRepository(context);
        var commands = new VocationalResourceCommandService(repository, new ResourcesIam(_iam),
            new UnitOfWork(context));
        var queries = new VocationalResourceQueryService(repository, new ResourcesIam(_iam));

        var invalid = await commands.Handle(new UploadVocationalResourceCommand(_psychologistUser, "Guia", "Guía",
            null, null, "virus.exe", [1, 2, 3]), default);
        Assert.Equal(VocationalResourcesError.InvalidResourceFile, invalid.Error);

        var byStudent = await commands.Handle(new UploadVocationalResourceCommand(_linkedStudentUser, "Guia",
            "Guía", null, null, "guia.pdf", [1, 2, 3]), default);
        Assert.Equal(VocationalResourcesError.NotAPsychologist, byStudent.Error);

        var uploaded = await commands.Handle(new UploadVocationalResourceCommand(_psychologistUser, "Guia de carreras",
            "Guía", "Resumen", null, "guia.pdf", [1, 2, 3]), default);
        Assert.True(uploaded.IsSuccess);
        var resourceId = uploaded.Value!.Id.Value;
        Assert.Equal($"/api/v1/resources/{resourceId}/file", uploaded.Value.FileUrl);

        Assert.Single(await queries.Handle(new GetAllVocationalResourcesQuery(RequesterUserId: _linkedStudentUser),
            default));
        Assert.Empty(await queries.Handle(new GetAllVocationalResourcesQuery(RequesterUserId: _unlinkedStudentUser),
            default));
        Assert.Empty(await queries.Handle(new GetAllVocationalResourcesQuery(RequesterUserId: _otherPsychologistUser),
            default));

        var download = await queries.Handle(new GetVocationalResourceFileQuery(resourceId, _linkedStudentUser), default);
        Assert.Equal("application/pdf", download!.ContentType);
        Assert.Equal([1, 2, 3], download.Content);
        Assert.Null(await queries.Handle(new GetVocationalResourceFileQuery(resourceId, _unlinkedStudentUser), default));

        var foreignDelete = await commands.Handle(new DeleteVocationalResourceCommand(resourceId,
            _otherPsychologistUser), default);
        Assert.Equal(VocationalResourcesError.NotResourceOwner, foreignDelete.Error);
        Assert.True((await commands.Handle(new DeleteVocationalResourceCommand(resourceId, _psychologistUser),
            default)).IsSuccess);
    }

    private sealed class FailingDraftGenerator(string reason) : IVocationalTestDraftGenerator
    {
        public int Calls { get; private set; }

        public Task<GeneratedTestDraft> GenerateAsync(TestDraftBrief brief, CancellationToken cancellationToken)
        {
            Calls++;
            throw new QuestionGeneratorUnavailableException(reason);
        }
    }

    private sealed class FakeDraftGenerator : IVocationalTestDraftGenerator
    {
        public Task<GeneratedTestDraft> GenerateAsync(TestDraftBrief brief, CancellationToken cancellationToken) =>
            Task.FromResult(new GeneratedTestDraft("Listo", TestDraftContent.Create("Test de intereses",
                "Descripcion", "Instrucciones", 10, "[]",
                Enumerable.Range(1, brief.QuestionCount).Select(index => ((string?)$"Pregunta {index}",
                    (IEnumerable<(string?, EAffinityDimension)>)
                    [("Opcion A", EAffinityDimension.Social), ("Opcion B", EAffinityDimension.Artistic)])))));
    }

    private sealed class FakeIam : IIamContextFacade
    {
        public Dictionary<Guid, Guid> Psychologists { get; } = [];
        public Dictionary<Guid, Guid> Students { get; } = [];
        public List<(Guid PsychologistId, Guid StudentId)> Links { get; } = [];

        public Task<Guid> FetchPsychologistIdByUserId(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(Psychologists.GetValueOrDefault(userId));

        public Task<Guid> FetchStudentIdByUserId(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(Students.GetValueOrDefault(userId));

        public Task<bool> ExistsPsychologistById(Guid psychologistId, CancellationToken cancellationToken) =>
            Task.FromResult(Psychologists.ContainsValue(psychologistId));

        public Task<bool> ExistsStudentById(Guid studentId, CancellationToken cancellationToken) =>
            Task.FromResult(Students.ContainsValue(studentId));

        public Task<string> FetchEmailByUserId(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(string.Empty);

        public Task<bool> HasActiveAssignment(Guid psychologistId, Guid studentId,
            CancellationToken cancellationToken) =>
            Task.FromResult(Links.Contains((psychologistId, studentId)));

        public Task<IReadOnlyList<Guid>> FetchLinkedStudentIdsByPsychologistUserId(Guid userId,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Guid>>(Links
                .Where(link => link.PsychologistId == Psychologists.GetValueOrDefault(userId))
                .Select(link => link.StudentId).ToList());

        public Task<IReadOnlyList<Guid>> FetchLinkedPsychologistIdsByStudentId(Guid studentId,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Guid>>(Links.Where(link => link.StudentId == studentId)
                .Select(link => link.PsychologistId).ToList());
    }
}
