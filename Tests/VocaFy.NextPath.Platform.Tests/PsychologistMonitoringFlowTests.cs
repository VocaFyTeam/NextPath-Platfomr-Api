using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;
using VocaFy.NextPath.Platform.Monitoring.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.Monitoring.Application.Internal.OutboundServices.ACL;
using VocaFy.NextPath.Platform.Monitoring.Application.Internal.QueryServices;
using VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Monitoring.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Monitoring.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Monitoring.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.Resources.Errors;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using static VocaFy.NextPath.Platform.Tests.Assessments.TestData;
using AssessmentsIam = VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices.ExternalIamService;

namespace VocaFy.NextPath.Platform.Tests;

/// <summary>
///     Student completes a test -> result saved on their account -> the linked psychologist sees the student and
///     the result -> the group report has real data. Psychologists never see students linked to someone else.
/// </summary>
public sealed class PsychologistMonitoringFlowTests : IDisposable
{
    private readonly Database _database = new();
    private readonly FakeIam _iam = new();

    private readonly Guid _psychologistUser = Guid.NewGuid();
    private readonly Guid _otherPsychologistUser = Guid.NewGuid();
    private readonly Guid _linkedStudentUser = Guid.NewGuid();
    private readonly Guid _otherStudentUser = Guid.NewGuid();

    public PsychologistMonitoringFlowTests()
    {
        _iam.Psychologists[_psychologistUser] = Guid.NewGuid();
        _iam.Psychologists[_otherPsychologistUser] = Guid.NewGuid();
        _iam.Students[_linkedStudentUser] = Guid.NewGuid();
        _iam.Students[_otherStudentUser] = Guid.NewGuid();
        // Accepted requests: each psychologist has one linked student.
        _iam.Links.Add((Psychologist(_psychologistUser), Student(_linkedStudentUser)));
        _iam.Links.Add((Psychologist(_otherPsychologistUser), Student(_otherStudentUser)));
    }

    public void Dispose() => _database.Dispose();

    private Guid Psychologist(Guid userId) => _iam.Psychologists[userId];
    private Guid Student(Guid userId) => _iam.Students[userId];

    [Fact]
    public async Task Completed_test_reaches_the_linked_psychologist_and_the_group_report()
    {
        var test = await _database.SeedTestAsync();
        var answers = test.Questions.ToDictionary(q => q.Id.Value.ToString(), _ => "o2");

        // 1. The student completes the test: the result is stored on their own account.
        var created = await ResultsController(_linkedStudentUser).SubmitTestResult(
            new SubmitTestResultResource(Student(_linkedStudentUser), test.Id.Value, "completed", answers,
                [new CareerMatchResource(Guid.Parse("00000000-0000-0000-0000-000000000003"), 88)]), default);
        Assert.IsType<CreatedAtActionResult>(created);
        await ResultsController(_otherStudentUser).SubmitTestResult(
            new SubmitTestResultResource(Student(_otherStudentUser), test.Id.Value, "completed",
                test.Questions.ToDictionary(q => q.Id.Value.ToString(), _ => "o1"), []), default);

        // 2. Monitoring opens the profile of the linked student (no manual step after accepting the request).
        var profiles = await SyncAsync(_psychologistUser);
        var profile = Assert.Single(profiles);
        Assert.Equal(Student(_linkedStudentUser), profile.StudentId.Value);
        Assert.Equal(Psychologist(_psychologistUser), profile.AssignedPsychologistId.Value);
        Assert.Single(await SyncAsync(_psychologistUser)); // idempotent

        // 3. The psychologist reads only the results of their linked students.
        var listed = Assert.IsType<OkObjectResult>(
            await ResultsController(_psychologistUser).GetTestResults(null, default));
        var result = Assert.Single(Assert.IsAssignableFrom<IEnumerable<TestResultResource>>(listed.Value));
        Assert.Equal(Student(_linkedStudentUser), result.StudentId);
        Assert.Equal("completed", result.Status);
        Assert.Equal(100, result.Scores.Social);
        Assert.Equal(88, Assert.Single(result.CareerMatches).Compatibility);

        // 4. Group report: a real group owned by the psychologist with the linked student assigned.
        await using (var context = _database.NewContext())
        {
            var created2 = await new StudentGroupCommandService(new StudentGroupRepository(context),
                new UnitOfWork(context)).Handle(
                new CreateStudentGroupCommand("Grupo A", "5to de secundaria", Psychologist(_psychologistUser)),
                default);
            Assert.True(created2.IsSuccess, created2.Message);
            var assigned = await ProfileService(context).Handle(new UpdateHistoricalProfileCommand(profile.Id.Value,
                Psychologist(_psychologistUser), null, null, created2.Value!.Id), default);
            Assert.True(assigned.IsSuccess, assigned.Message);
        }

        await using (var context = _database.NewContext())
        {
            var groups = await new StudentGroupQueryService(new StudentGroupRepository(context))
                .Handle(new GetAllStudentGroupsQuery(Psychologist(_psychologistUser)), default);
            var group = Assert.Single(groups);
            var members = (await SyncAsync(_psychologistUser)).Where(p => p.GroupId == group.Id).ToList();
            Assert.Equal(Student(_linkedStudentUser), Assert.Single(members).StudentId.Value);
            Assert.Empty(await new StudentGroupQueryService(new StudentGroupRepository(context))
                .Handle(new GetAllStudentGroupsQuery(Psychologist(_otherPsychologistUser)), default));
        }
    }

    /// <summary>
    ///     Reproduces "No se encontraron alumnos": the request was accepted (active assignment in IAM) but there is
    ///     no row in historical_profiles. The previous GET /student-profiles only read that table, so it returned [].
    /// </summary>
    [Fact]
    public async Task Accepted_link_without_historical_profile_is_listed_once_by_the_new_endpoint()
    {
        await using (var context = _database.NewContext())
        {
            Assert.Empty(await context.Set<HistoricalProfile>().ToListAsync());
            var previousBehaviour = await new HistoricalProfileQueryService(new HistoricalProfileRepository(context))
                .Handle(new GetAllHistoricalProfilesQuery(Psychologist(_psychologistUser), null, null), default);
            Assert.Empty(previousBehaviour); // what the deployed API still returns
        }

        var listed = await SyncAsync(_psychologistUser);
        Assert.Equal(Student(_linkedStudentUser), Assert.Single(listed).StudentId.Value);

        // Repeated loads never duplicate the relation (one profile per student).
        await SyncAsync(_psychologistUser);
        await SyncAsync(_psychologistUser);
        await using var check = _database.NewContext();
        Assert.Single(await check.Set<HistoricalProfile>()
            .Where(p => p.StudentId == new VocaFy.NextPath.Platform.Monitoring.Domain.Model.ValueObjects.StudentId(
                Student(_linkedStudentUser))).ToListAsync());
    }

    /// <summary>
    ///     "Grupos y alumnos": create group -> assign (profile opened with the group, as the web app does when
    ///     the student has no profile yet) -> reload -> move to another group -> reload -> remove -> reload.
    /// </summary>
    [Fact]
    public async Task Group_assignment_is_saved_changed_and_removed_and_survives_a_reload()
    {
        var psychologistId = Psychologist(_psychologistUser);
        var groupA = await CreateGroupAsync("Grupo A", psychologistId);
        var groupB = await CreateGroupAsync("Grupo B", psychologistId);

        int profileId;
        await using (var context = _database.NewContext())
        {
            var opened = await ProfileService(context).Handle(new CreateHistoricalProfileCommand(
                Student(_linkedStudentUser), psychologistId, groupA, string.Empty), default);
            Assert.True(opened.IsSuccess, opened.Message);
            profileId = opened.Value!.Id.Value;
        }
        Assert.Equal(groupA, (await ReloadProfileAsync(profileId)).GroupId?.Value);
        // The list the page loads keeps the same single profile with its group.
        Assert.Equal(groupA, Assert.Single(await SyncAsync(_psychologistUser)).GroupId?.Value);

        await UpdateAsync(new UpdateHistoricalProfileCommand(profileId, psychologistId, null, null, groupB));
        Assert.Equal(groupB, (await ReloadProfileAsync(profileId)).GroupId?.Value);

        await UpdateAsync(new UpdateHistoricalProfileCommand(profileId, psychologistId, null, null, null, true));
        Assert.Null((await ReloadProfileAsync(profileId)).GroupId);

        // Only the group membership changed: still one profile for the student.
        await using var check = _database.NewContext();
        Assert.Equal(1, await check.Set<HistoricalProfile>().CountAsync());
    }

    [Fact]
    public async Task Psychologist_only_assigns_own_students_to_own_groups()
    {
        var psychologistId = Psychologist(_psychologistUser);
        var ownGroup = await CreateGroupAsync("Grupo A", psychologistId);
        var foreignGroup = await CreateGroupAsync("Grupo X", Psychologist(_otherPsychologistUser));

        await using var context = _database.NewContext();
        var service = ProfileService(context);

        // Student linked to another psychologist.
        var foreignStudent = await service.Handle(new CreateHistoricalProfileCommand(Student(_otherStudentUser),
            psychologistId, ownGroup, string.Empty), default);
        Assert.Equal(Monitoring.Domain.Model.MonitoringError.PsychologistNotAuthorized, foreignStudent.Error);

        // Own student into a group of another psychologist.
        var intoForeignGroup = await service.Handle(new CreateHistoricalProfileCommand(Student(_linkedStudentUser),
            psychologistId, foreignGroup, string.Empty), default);
        Assert.Equal(Monitoring.Domain.Model.MonitoringError.PsychologistNotAuthorized, intoForeignGroup.Error);

        var profile = Assert.Single(await SyncAsync(_psychologistUser));
        var moveToForeign = await service.Handle(new UpdateHistoricalProfileCommand(profile.Id.Value, psychologistId,
            null, null, foreignGroup), default);
        var otherPsychologistEdits = await service.Handle(new UpdateHistoricalProfileCommand(profile.Id.Value,
            Psychologist(_otherPsychologistUser), null, null, null, true), default);
        var ambiguous = await service.Handle(new UpdateHistoricalProfileCommand(profile.Id.Value, psychologistId,
            null, null, ownGroup, true), default);

        Assert.Equal(Monitoring.Domain.Model.MonitoringError.PsychologistNotAuthorized, moveToForeign.Error);
        Assert.Equal(Monitoring.Domain.Model.MonitoringError.PsychologistNotAuthorized, otherPsychologistEdits.Error);
        Assert.Equal(Monitoring.Domain.Model.MonitoringError.InvalidStudentGroup, ambiguous.Error);
        Assert.Null((await ReloadProfileAsync(profile.Id.Value)).GroupId);
        Assert.DoesNotContain(await check(), p => p.StudentId.Value == Student(_otherStudentUser));

        async Task<List<HistoricalProfile>> check()
        {
            await using var reload = _database.NewContext();
            return await reload.Set<HistoricalProfile>().ToListAsync();
        }
    }

    private async Task<int> CreateGroupAsync(string name, Guid psychologistId)
    {
        await using var context = _database.NewContext();
        var created = await new StudentGroupCommandService(new StudentGroupRepository(context), new UnitOfWork(context))
            .Handle(new CreateStudentGroupCommand(name, string.Empty, psychologistId), default);
        Assert.True(created.IsSuccess, created.Message);
        return created.Value!.Id.Value;
    }

    private async Task UpdateAsync(UpdateHistoricalProfileCommand command)
    {
        await using var context = _database.NewContext();
        var result = await ProfileService(context).Handle(command, default);
        Assert.True(result.IsSuccess, result.Message);
    }

    private async Task<HistoricalProfile> ReloadProfileAsync(int profileId)
    {
        await using var context = _database.NewContext();
        return (await new HistoricalProfileQueryService(new HistoricalProfileRepository(context))
            .Handle(new GetHistoricalProfileByIdQuery(profileId), default))!;
    }

    [Fact]
    public async Task Psychologist_cannot_read_results_of_students_linked_to_someone_else()
    {
        var test = await _database.SeedTestAsync();
        var submitted = Assert.IsType<CreatedAtActionResult>(await ResultsController(_otherStudentUser)
            .SubmitTestResult(new SubmitTestResultResource(Student(_otherStudentUser), test.Id.Value, "completed",
                test.Questions.ToDictionary(q => q.Id.Value.ToString(), _ => "o1"), []), default));
        var resultId = Assert.IsType<TestResultResource>(submitted.Value).Id;

        var byStudent = await ResultsController(_psychologistUser).GetTestResults(Student(_otherStudentUser), default);
        var byId = await ResultsController(_psychologistUser).GetTestResultById(resultId, default);
        var anonymous = await ResultsController(null).GetTestResults(null, default);
        var all = Assert.IsType<OkObjectResult>(await ResultsController(_psychologistUser).GetTestResults(null, default));

        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<StatusCodeResult>(byStudent).StatusCode);
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<StatusCodeResult>(byId).StatusCode);
        Assert.IsType<UnauthorizedResult>(anonymous);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<TestResultResource>>(all.Value));
        Assert.DoesNotContain(await SyncAsync(_psychologistUser),
            p => p.StudentId.Value == Student(_otherStudentUser));
    }

    [Fact]
    public async Task Student_cannot_store_a_result_on_another_account()
    {
        var test = await _database.SeedTestAsync();
        var forged = await ResultsController(_linkedStudentUser).SubmitTestResult(
            new SubmitTestResultResource(Student(_otherStudentUser), test.Id.Value, "completed",
                test.Questions.ToDictionary(q => q.Id.Value.ToString(), _ => "o1"), []), default);

        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<StatusCodeResult>(forged).StatusCode);
        await using var context = _database.NewContext();
        Assert.Empty(await context.Set<VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates.TestResult>()
            .ToListAsync());
    }

    [Fact]
    public async Task Profile_follows_the_student_when_they_link_to_another_psychologist()
    {
        var first = Assert.Single(await SyncAsync(_psychologistUser));

        // The link with the first psychologist ends and the student is accepted by the other one.
        _iam.Links.Remove((Psychologist(_psychologistUser), Student(_linkedStudentUser)));
        _iam.Links.Add((Psychologist(_otherPsychologistUser), Student(_linkedStudentUser)));

        Assert.Empty(await SyncAsync(_psychologistUser));
        var moved = (await SyncAsync(_otherPsychologistUser)).Single(p => p.StudentId.Value == Student(_linkedStudentUser));
        Assert.Equal(first.Id, moved.Id); // same profile, no data lost
        Assert.Equal(Psychologist(_otherPsychologistUser), moved.AssignedPsychologistId.Value);
        Assert.Null(moved.GroupId);
    }

    private async Task<IReadOnlyList<HistoricalProfile>> SyncAsync(Guid psychologistUser)
    {
        await using var context = _database.NewContext();
        var result = await ProfileService(context).Handle(
            new SyncLinkedStudentProfilesCommand(Psychologist(psychologistUser), psychologistUser), default);
        Assert.True(result.IsSuccess, result.Message);
        return result.Value!;
    }

    private HistoricalProfileCommandService ProfileService(
        VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.AppDbContext
            context) =>
        new(new HistoricalProfileRepository(context), new StudentGroupRepository(context), new ExternalIamService(_iam),
            new UnitOfWork(context));

    private TestResultsController ResultsController(Guid? userId)
    {
        var context = _database.NewContext();
        var controller = new TestResultsController(
            new TestResultCommandService(new TestResultRepository(context), new VocationalTestRepository(context),
                new AssessmentVersionRepository(context), new UnitOfWork(context)),
            new TestResultQueryService(new TestResultRepository(context)),
            new AssessmentsIam(_iam),
            new NullLocalizer());
        var httpContext = new DefaultHttpContext();
        if (userId is { } id) httpContext.Items[AuthenticatedUserExtensions.UserIdKey] = id;
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        return controller;
    }

    private sealed class NullLocalizer : IStringLocalizer<ErrorMessages>
    {
        public LocalizedString this[string name] => new(name, name);
        public LocalizedString this[string name, params object[] arguments] => new(name, name);
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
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
