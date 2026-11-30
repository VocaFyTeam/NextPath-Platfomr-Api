using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using VocaFy.NextPath.Platform.CareerExploration.Application.CommandServices;
using VocaFy.NextPath.Platform.CareerExploration.Application.QueryServices;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Commands;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Queries;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.CareerExploration.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.CareerExploration.Interfaces.Rest.Transform;
using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.ProblemDetails;

namespace VocaFy.NextPath.Platform.CareerExploration.Interfaces.Rest;

/// <summary>Favorite careers of a student (HU19, TS11).</summary>
/// <remarks>
///     Access: a student adds, reads and removes only their own favorites; a psychologist only reads the
///     favorites of students with an ACTIVE link (accepted request).
/// </remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Favorites")]
public class FavoritesController(
    IFavoriteCareerCommandService favoriteCareerCommandService,
    IFavoriteCareerQueryService favoriteCareerQueryService,
    IIamContextFacade iamContextFacade,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private ObjectResult Forbidden() => StatusCode(StatusCodes.Status403Forbidden, null);

    /// <summary>Student profile id of the authenticated user, or null (psychologist / anonymous).</summary>
    private async Task<Guid?> AuthenticatedStudentIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var studentId = await iamContextFacade.FetchStudentIdByUserId(userId, cancellationToken);
        return studentId == Guid.Empty ? null : studentId;
    }

    private async Task<bool> CanReadAsync(Guid userId, Guid studentId, CancellationToken cancellationToken)
    {
        if (await AuthenticatedStudentIdAsync(userId, cancellationToken) == studentId) return true;
        var psychologistId = await iamContextFacade.FetchPsychologistIdByUserId(userId, cancellationToken);
        return psychologistId != Guid.Empty &&
               await iamContextFacade.HasActiveAssignment(psychologistId, studentId, cancellationToken);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FavoriteCareerResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetFavoritesByStudentId([FromQuery] Guid? studentId,
        CancellationToken cancellationToken)
    {
        if (this.GetAuthenticatedUserId() is not { } userId) return Unauthorized();

        if (studentId is null || studentId == Guid.Empty)
        {
            // A student without ?studentId gets their own favorites; a psychologist those of linked students.
            if (await AuthenticatedStudentIdAsync(userId, cancellationToken) is { } ownStudentId)
                studentId = ownStudentId;
        }

        if (studentId is null || studentId == Guid.Empty)
        {
            var linkedFavorites = await favoriteCareerQueryService.Handle(
                new GetFavoritesOfLinkedStudentsQuery(userId), cancellationToken);
            return Ok(linkedFavorites.Select(FavoriteCareerResourceFromEntityAssembler.ToResourceFromEntity));
        }

        if (!await CanReadAsync(userId, studentId.Value, cancellationToken)) return Forbidden();

        var favorites = await favoriteCareerQueryService.Handle(
            new GetFavoriteCareersByStudentIdQuery(new StudentId(studentId.Value)), cancellationToken);

        return Ok(favorites.Select(FavoriteCareerResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{favoriteId:int}")]
    [ProducesResponseType(typeof(FavoriteCareerResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFavoriteById(int favoriteId, CancellationToken cancellationToken)
    {
        if (this.GetAuthenticatedUserId() is not { } userId) return Unauthorized();
        var favorite = await favoriteCareerQueryService.Handle(
            new GetFavoriteCareerByIdQuery(new FavoriteCareerId(favoriteId)), cancellationToken);
        if (favorite is null)
            return CareerExplorationActionResultAssembler.ToNotFound(
                this, problemDetailsFactory, CareerExplorationError.FavoriteCareerNotFound);
        if (!await CanReadAsync(userId, favorite.StudentId.Value, cancellationToken)) return Forbidden();

        return Ok(FavoriteCareerResourceFromEntityAssembler.ToResourceFromEntity(favorite));
    }

    [HttpPost]
    [ProducesResponseType(typeof(FavoriteCareerResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AddFavorite([FromBody] CreateFavoriteCareerResource resource,
        CancellationToken cancellationToken)
    {
        // The favorite is always stored on the account of the authenticated student.
        if (this.GetAuthenticatedUserId() is not { } userId) return Unauthorized();
        if (await AuthenticatedStudentIdAsync(userId, cancellationToken) != resource.StudentId) return Forbidden();

        var command = AddFavoriteCareerCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await favoriteCareerCommandService.Handle(command, cancellationToken);

        return CareerExplorationActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            favorite => CreatedAtAction(nameof(GetFavoriteById), new { favoriteId = (int)favorite.Id },
                FavoriteCareerResourceFromEntityAssembler.ToResourceFromEntity(favorite)));
    }

    [HttpDelete("{favoriteId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RemoveFavorite(int favoriteId, CancellationToken cancellationToken)
    {
        if (this.GetAuthenticatedUserId() is not { } userId) return Unauthorized();
        var favorite = await favoriteCareerQueryService.Handle(
            new GetFavoriteCareerByIdQuery(new FavoriteCareerId(favoriteId)), cancellationToken);
        if (favorite is not null &&
            await AuthenticatedStudentIdAsync(userId, cancellationToken) != favorite.StudentId.Value)
            return Forbidden();

        var result = await favoriteCareerCommandService.Handle(
            new RemoveFavoriteCareerCommand(new FavoriteCareerId(favoriteId)), cancellationToken);

        return result.IsSuccess
            ? NoContent()
            : CareerExplorationActionResultAssembler.ToProblem(this, result, problemDetailsFactory);
    }
}
