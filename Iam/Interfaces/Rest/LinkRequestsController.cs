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
using Microsoft.Extensions.Localization;

namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest;

/// <summary>
///     Support requests ("solicitudes de acompañamiento") from students to psychologists.
///     A pending request is not a link: only the psychologist's explicit acceptance creates the assignment.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/link-requests")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Link requests")]
public class LinkRequestsController(
    ILinkingCommandService linkingCommandService,
    ILinkingQueryService linkingQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get my requests")]
    [EndpointDescription(
        "Students get the requests they sent (history included); psychologists the ones they received. " +
        "Optional filter status: PENDING, ACCEPTED, REJECTED or CANCELLED. Newest first.")]
    [ProducesResponseType(typeof(IEnumerable<StudentRequestResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetRequests([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();
        if (!LinkingResourceFromViewAssembler.TryParseStatus(status, out EStudentRequestStatus? requestedStatus))
            return ErrorResult(IamError.InvalidLinkStatus);

        var requests = await linkingQueryService.Handle(new GetStudentRequestsQuery(userId.Value, requestedStatus),
            cancellationToken);
        return Ok(requests.Select(request => LinkingResourceFromViewAssembler.ToResourceFromView(request)));
    }

    [HttpGet("{requestId:guid}")]
    [EndpointSummary("Get a request by id")]
    [EndpointDescription("Only the student who sent it or the psychologist who received it can see it.")]
    [ProducesResponseType(typeof(StudentRequestResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRequestById(Guid requestId, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var request = await linkingQueryService.Handle(
            new GetStudentRequestByIdQuery(new StudentRequestId(requestId), userId.Value), cancellationToken);
        return request is null
            ? ErrorResult(IamError.StudentRequestNotFound)
            : Ok(LinkingResourceFromViewAssembler.ToResourceFromView(request));
    }

    [HttpPost]
    [Authorize(EUserRole.Student)]
    [EndpointSummary("Send a support request to a psychologist")]
    [EndpointDescription(
        "Fails with 409 when the student already has a pending request or an active assignment, when the " +
        "psychologist paused requests or has no free slots, or when that psychologist already rejected the student.")]
    [ProducesResponseType(typeof(StudentRequestResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateRequest([FromBody] CreateStudentRequestResource resource,
        CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var command = IamCommandFromResourceAssembler.ToCommandFromResource(userId.Value, resource);
        var result = await linkingCommandService.Handle(command, cancellationToken);
        return IamActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            created => CreatedAtAction(nameof(GetRequestById), new { requestId = created.Id },
                LinkingResourceFromViewAssembler.ToResourceFromView(created)));
    }

    [HttpPatch("{requestId:guid}/accept")]
    [Authorize(EUserRole.Psychologist)]
    [EndpointSummary("Accept a request (creates the active assignment)")]
    [EndpointDescription(
        "Only the psychologist who received it. The capacity is validated again in the same operation; " +
        "409 when there are no free slots or another change happened at the same time.")]
    [ProducesResponseType(typeof(AcceptedStudentRequestResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AcceptRequest(Guid requestId, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await linkingCommandService.Handle(new AcceptStudentRequestCommand(requestId, userId.Value),
            cancellationToken);
        return IamActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            accepted => Ok(new AcceptedStudentRequestResource(
                LinkingResourceFromViewAssembler.ToResourceFromView(accepted.request),
                LinkingResourceFromViewAssembler.ToResourceFromView(accepted.assignment))));
    }

    [HttpPatch("{requestId:guid}/reject")]
    [Authorize(EUserRole.Psychologist)]
    [EndpointSummary("Reject a request")]
    [ProducesResponseType(typeof(StudentRequestResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RejectRequest(Guid requestId, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await linkingCommandService.Handle(new RejectStudentRequestCommand(requestId, userId.Value),
            cancellationToken);
        return IamActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            request => Ok(LinkingResourceFromViewAssembler.ToResourceFromView(request)));
    }

    [HttpPatch("{requestId:guid}/cancel")]
    [Authorize(EUserRole.Student)]
    [EndpointSummary("Cancel my pending request")]
    [ProducesResponseType(typeof(StudentRequestResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelRequest(Guid requestId, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await linkingCommandService.Handle(new CancelStudentRequestCommand(requestId, userId.Value),
            cancellationToken);
        return IamActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            request => Ok(LinkingResourceFromViewAssembler.ToResourceFromView(request)));
    }

    private IActionResult ErrorResult(IamError error) =>
        IamActionResultAssembler.ToNotFound(this, error, errorLocalizer, problemDetailsFactory);
}
