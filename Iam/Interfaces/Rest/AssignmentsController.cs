using System.Net.Mime;
using VocaFy.NextPath.Platform.Iam.Application.CommandServices;
using VocaFy.NextPath.Platform.Iam.Application.QueryServices;
using VocaFy.NextPath.Platform.Iam.Domain.Model;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Transform;
using VocaFy.NextPath.Platform.Resources.Errors;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;

namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest;

/// <summary>
///     Accepted links between psychologists and students. An ACTIVE assignment enables messages and sessions;
///     ENDED ones are kept as history.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/assignments")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Assignments")]
public class AssignmentsController(
    ILinkingCommandService linkingCommandService,
    ILinkingQueryService linkingQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get my assignments")]
    [EndpointDescription(
        "Students get their own (at most one ACTIVE); psychologists get their linked students. " +
        "Optional filter status: ACTIVE or ENDED. Newest first.")]
    [ProducesResponseType(typeof(IEnumerable<AssignmentResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAssignments([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();
        if (!LinkingResourceFromViewAssembler.TryParseStatus(status, out EAssignmentStatus? requestedStatus))
            return ErrorResult(IamError.InvalidLinkStatus);

        var assignments = await linkingQueryService.Handle(new GetAssignmentsQuery(userId.Value, requestedStatus),
            cancellationToken);
        return Ok(assignments.Select(assignment => LinkingResourceFromViewAssembler.ToResourceFromView(assignment)));
    }

    [HttpGet("{assignmentId:guid}")]
    [EndpointSummary("Get an assignment by id")]
    [EndpointDescription("Only its student or its psychologist can see it.")]
    [ProducesResponseType(typeof(AssignmentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAssignmentById(Guid assignmentId, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var assignment = await linkingQueryService.Handle(
            new GetAssignmentByIdQuery(new PsychologistStudentAssignmentId(assignmentId), userId.Value),
            cancellationToken);
        return assignment is null
            ? ErrorResult(IamError.AssignmentNotFound)
            : Ok(LinkingResourceFromViewAssembler.ToResourceFromView(assignment));
    }

    [HttpPatch("{assignmentId:guid}/end")]
    [EndpointSummary("End an active assignment")]
    [EndpointDescription("Either the student or the psychologist can end it; the reason is optional. " +
                         "It frees a slot of the psychologist and disables messages and new sessions.")]
    [ProducesResponseType(typeof(AssignmentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EndAssignment(Guid assignmentId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] EndAssignmentResource? resource,
        CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await linkingCommandService.Handle(
            new EndAssignmentCommand(assignmentId, userId.Value, resource?.Reason), cancellationToken);
        return IamActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            assignment => Ok(LinkingResourceFromViewAssembler.ToResourceFromView(assignment)));
    }

    private IActionResult ErrorResult(IamError error) =>
        IamActionResultAssembler.ToNotFound(this, error, errorLocalizer, problemDetailsFactory);
}
