using System.Net.Mime;
using VocaFy.NextPath.Platform.Iam.Application.CommandServices;
using VocaFy.NextPath.Platform.Iam.Application.QueryServices;
using VocaFy.NextPath.Platform.Iam.Domain.Model;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Transform;
using VocaFy.NextPath.Platform.Resources.Errors;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Psychologists")]
public class PsychologistsController(
    IPsychologistCommandService psychologistCommandService,
    IPsychologistQueryService psychologistQueryService,
    ILinkingQueryService linkingQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get the psychologist directory")]
    [EndpointDescription(
        "Public profiles for the student's \"Buscar psicólogo\" section. By default only psychologists that are " +
        "accepting requests and have free slots are returned. Psychologists may send includeUnavailable=true to " +
        "see everyone. The linking code and the email are never included.")]
    [ProducesResponseType(typeof(IEnumerable<PsychologistProfileResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPsychologists([FromQuery] bool includeUnavailable,
        CancellationToken cancellationToken)
    {
        // Previously this endpoint was hard-wired to 403. Any authenticated user can read the directory now;
        // students always get only the available psychologists (rule: paused or full ones are not shown).
        if (HttpContext.Items["User"] is not User user) return Unauthorized();
        var onlyAvailable = !(includeUnavailable && user.IsPsychologist());

        var profiles = await linkingQueryService.Handle(new GetPsychologistProfilesQuery(onlyAvailable),
            cancellationToken);
        return Ok(profiles.Select(profile => PsychologistResourceFromEntityAssembler.ToResourceFromView(profile)));
    }

    [HttpGet("{psychologistId:guid}")]
    [EndpointSummary("Get a psychologist by id")]
    [ProducesResponseType(typeof(PsychologistResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPsychologistById(Guid psychologistId, CancellationToken cancellationToken)
    {
        var psychologist = await psychologistQueryService.Handle(
            new GetPsychologistByIdQuery(new PsychologistId(psychologistId)), cancellationToken);
        if (psychologist is null)
            return IamActionResultAssembler.ToNotFound(this, IamError.PsychologistNotFound, errorLocalizer,
                problemDetailsFactory);
        if (this.GetAuthenticatedUserId() != psychologist.UserId.Value) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(PsychologistResourceFromEntityAssembler.ToResourceFromEntity(psychologist));
    }

    [HttpPut("{psychologistId:guid}")]
    [EndpointSummary("Update my psychologist profile")]
    [ProducesResponseType(typeof(PsychologistResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePsychologist(Guid psychologistId,
        [FromBody] UpdatePsychologistResource resource, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var command = IamCommandFromResourceAssembler.ToCommandFromResource(psychologistId, userId.Value, resource);
        var result = await psychologistCommandService.Handle(command, cancellationToken);
        return IamActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            psychologist => Ok(PsychologistResourceFromEntityAssembler.ToResourceFromEntity(psychologist)));
    }

    [HttpGet("{psychologistId:guid}/capacity")]
    [EndpointSummary("Get my capacity indicator")]
    [EndpointDescription("Active students of the maximum, free slots, pending requests and whether new requests " +
                         "are paused. Only the owner can read it.")]
    [ProducesResponseType(typeof(PsychologistCapacityResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCapacity(Guid psychologistId, CancellationToken cancellationToken)
    {
        var psychologist = await psychologistQueryService.Handle(
            new GetPsychologistByIdQuery(new PsychologistId(psychologistId)), cancellationToken);
        if (psychologist is null)
            return IamActionResultAssembler.ToNotFound(this, IamError.PsychologistNotFound, errorLocalizer,
                problemDetailsFactory);
        if (this.GetAuthenticatedUserId() != psychologist.UserId.Value)
            return StatusCode(StatusCodes.Status403Forbidden);

        var capacity = await linkingQueryService.Handle(
            new GetPsychologistCapacityQuery(new PsychologistId(psychologistId)), cancellationToken);
        return capacity is null
            ? IamActionResultAssembler.ToNotFound(this, IamError.PsychologistNotFound, errorLocalizer,
                problemDetailsFactory)
            : Ok(PsychologistResourceFromEntityAssembler.ToResourceFromView(capacity));
    }

    [HttpPut("{psychologistId:guid}/capacity")]
    [Authorize(EUserRole.Psychologist)]
    [EndpointSummary("Configure my capacity and pause / resume requests")]
    [EndpointDescription("maxStudents: 1 to 50 and not lower than the current active students. " +
                         "isAcceptingRequests=false pauses new requests even with free slots.")]
    [ProducesResponseType(typeof(PsychologistCapacityResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateCapacity(Guid psychologistId,
        [FromBody] UpdatePsychologistCapacityResource resource, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var command = IamCommandFromResourceAssembler.ToCommandFromResource(psychologistId, userId.Value, resource);
        var result = await psychologistCommandService.Handle(command, cancellationToken);
        return IamActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            capacity => Ok(PsychologistResourceFromEntityAssembler.ToResourceFromView(capacity)));
    }

}
