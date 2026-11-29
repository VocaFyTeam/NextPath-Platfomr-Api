using System.Net.Mime;
using VocaFy.NextPath.Platform.Counseling.Application.CommandServices;
using VocaFy.NextPath.Platform.Counseling.Application.QueryServices;
using VocaFy.NextPath.Platform.Counseling.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Counseling.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.Counseling.Interfaces.Rest.Transform;
using VocaFy.NextPath.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace VocaFy.NextPath.Platform.Counseling.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/conversations")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Messaging")]
public class ConversationsController(
    IMessagingCommandService commandService,
    IMessagingQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get my conversations")]
    [ProducesResponseType(typeof(IEnumerable<ConversationResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetConversations([FromQuery] Guid? studentId, [FromQuery] Guid? psychologistId,
        CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await queryService.Handle(new GetConversationsQuery(userId.Value, studentId, psychologistId),
            cancellationToken);
        return CounselingActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            conversations => Ok(conversations.Select(MessagingResourceAssembler.ToResource)));
    }

    [HttpPost]
    [EndpointSummary("Start (or reuse) the conversation of a linked student and psychologist")]
    [ProducesResponseType(typeof(ConversationResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateConversation([FromBody] CreateConversationResource resource,
        CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await commandService.Handle(MessagingResourceAssembler.ToCommand(userId.Value, resource),
            cancellationToken);
        return CounselingActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            conversation => StatusCode(StatusCodes.Status201Created, MessagingResourceAssembler.ToResource(conversation)));
    }
}
