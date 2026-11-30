using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using VocaFy.NextPath.Platform.CareerExploration.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.CareerExploration.Application.Internal.QueryServices;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Commands;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.CareerExploration.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.CareerExploration.Interfaces.Rest;
using VocaFy.NextPath.Platform.CareerExploration.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using static VocaFy.NextPath.Platform.Tests.Assessments.TestData;

namespace VocaFy.NextPath.Platform.Tests;

/// <summary>Heart button of a career: add, list, remove a favorite (POST/GET/DELETE /api/v1/favorites).</summary>
public sealed class FavoriteCareersFlowTests : IDisposable
{
    private readonly Database _database = new();
    private readonly FakeIam _iam = new();
    private readonly Guid _studentUser = Guid.NewGuid();
    private readonly Guid _otherStudentUser = Guid.NewGuid();
    private readonly Guid _psychologistUser = Guid.NewGuid();

    public FavoriteCareersFlowTests()
    {
        _iam.Students[_studentUser] = Guid.NewGuid();
        _iam.Students[_otherStudentUser] = Guid.NewGuid();
        _iam.Psychologists[_psychologistUser] = Guid.NewGuid();
        _iam.Links.Add((_iam.Psychologists[_psychologistUser], _iam.Students[_studentUser]));
    }

    public void Dispose() => _database.Dispose();

    private Guid Student(Guid userId) => _iam.Students[userId];

    [Fact]
    public async Task Student_adds_lists_and_removes_a_favorite_career()
    {
        var careerId = await SeedCareerAsync();

        // Body exactly as the web app sends it: careerId as text, studentId = profile id of the student.
        var created = Assert.IsType<CreatedAtActionResult>(await Controller(_studentUser)
            .AddFavorite(new CreateFavoriteCareerResource(Student(_studentUser), careerId), default));
        var favorite = Assert.IsType<FavoriteCareerResource>(created.Value);
        Assert.Equal(careerId, favorite.CareerId);

        var listed = Assert.IsType<OkObjectResult>(
            await Controller(_studentUser).GetFavoritesByStudentId(Student(_studentUser), default));
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<FavoriteCareerResource>>(listed.Value));

        Assert.IsType<NoContentResult>(await Controller(_studentUser).RemoveFavorite(favorite.Id, default));
        await using var context = _database.NewContext();
        Assert.Empty(await context.Set<FavoriteCareer>().ToListAsync());
    }

    [Fact]
    public async Task The_same_career_is_never_saved_twice()
    {
        var careerId = await SeedCareerAsync();
        var command = new AddFavoriteCareerCommand(new StudentId(Student(_studentUser)), new CareerId(careerId));

        await using (var context = _database.NewContext())
            Assert.True((await CommandService(context).Handle(command, default)).IsSuccess);
        await using (var context = _database.NewContext())
        {
            var duplicated = await CommandService(context).Handle(command, default);
            Assert.Equal(CareerExploration.Domain.Model.CareerExplorationError.DuplicateFavoriteCareer,
                duplicated.Error);
        }

        await using var check = _database.NewContext();
        Assert.Single(await check.Set<FavoriteCareer>().ToListAsync());
    }

    [Fact]
    public async Task Favorites_respect_the_account_and_the_active_link()
    {
        var careerId = await SeedCareerAsync();
        var created = Assert.IsType<CreatedAtActionResult>(await Controller(_studentUser)
            .AddFavorite(new CreateFavoriteCareerResource(Student(_studentUser), careerId), default));
        var favoriteId = Assert.IsType<FavoriteCareerResource>(created.Value).Id;

        // Nobody stores a favorite on another student's account, anonymous requests are rejected.
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(await Controller(_otherStudentUser)
            .AddFavorite(new CreateFavoriteCareerResource(Student(_studentUser), careerId), default)).StatusCode);
        Assert.IsType<UnauthorizedResult>(await Controller(null)
            .AddFavorite(new CreateFavoriteCareerResource(Student(_studentUser), careerId), default));

        // Another student can neither read nor delete it.
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(await Controller(_otherStudentUser)
            .GetFavoritesByStudentId(Student(_studentUser), default)).StatusCode);
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(await Controller(_otherStudentUser)
            .RemoveFavorite(favoriteId, default)).StatusCode);

        // The linked psychologist reads it (with and without ?studentId), but cannot delete it.
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<FavoriteCareerResource>>(Assert.IsType<OkObjectResult>(
            await Controller(_psychologistUser).GetFavoritesByStudentId(Student(_studentUser), default)).Value));
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<FavoriteCareerResource>>(Assert.IsType<OkObjectResult>(
            await Controller(_psychologistUser).GetFavoritesByStudentId(null, default)).Value));
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(await Controller(_psychologistUser)
            .RemoveFavorite(favoriteId, default)).StatusCode);

        // A student without ?studentId gets their own list.
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<FavoriteCareerResource>>(Assert.IsType<OkObjectResult>(
            await Controller(_studentUser).GetFavoritesByStudentId(null, default)).Value));

        await using var check = _database.NewContext();
        Assert.Single(await check.Set<FavoriteCareer>().ToListAsync());
    }

    private FavoriteCareerCommandService CommandService(
        VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.AppDbContext
            context) =>
        new(new FavoriteCareerRepository(context), new CareerRepository(context), new UnitOfWork(context),
            NullLogger<FavoriteCareerCommandService>.Instance);

    private async Task<int> SeedCareerAsync()
    {
        await using var context = _database.NewContext();
        var career = new Career(new CreateCareerCommand("Psicología", "🧠", "Salud", "/img.jpg", "Corta", "Larga", 5,
            "5 años", 10, "Presencial", "Lima", [new University("UPC", "UPC", "https://upc.edu.pe")], ["Clínica"],
            "Clínica", ["Empatía"], new SalaryRange(2000, 5000), new SalaryRange(1500, 8000), 80, "Alta", 70,
            new RiasecProfile(20, 90, 60, 30, 20), [new ProjectionStage("1-3", "Junior", "S/ 2500")], ["Leer"]));
        context.Add(career);
        await context.SaveChangesAsync();
        return career.Id.Value;
    }

    private FavoritesController Controller(Guid? userId)
    {
        var context = _database.NewContext();
        var controller = new FavoritesController(
            CommandService(context),
            new FavoriteCareerQueryService(new FavoriteCareerRepository(context), _iam),
            _iam,
            null!); // ProblemDetailsFactory is only used for domain failures, covered at service level below.
        var httpContext = new DefaultHttpContext();
        if (userId is { } id) httpContext.Items[AuthenticatedUserExtensions.UserIdKey] = id;
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        return controller;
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
