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
[Route("api/v1/messages")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Messaging")]
public class MessagesController(
    IMessagingCommandService commandService,
    IMessagingQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get the messages of one of my conversations")]
    [ProducesResponseType(typeof(IEnumerable<MessageResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMessages([FromQuery] Guid conversationId, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await queryService.Handle(new GetMessagesByConversationIdQuery(userId.Value, conversationId),
            cancellationToken);
        return CounselingActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            messages => Ok(messages.Select(MessagingResourceAssembler.ToResource)));
    }

    [HttpPost]
    [EndpointSummary("Send a message")]
    [EndpointDescription("The sender role is taken from the token, not from the body.")]
    [ProducesResponseType(typeof(MessageResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateMessage([FromBody] CreateMessageResource resource,
        CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await commandService.Handle(MessagingResourceAssembler.ToCommand(userId.Value, resource),
            cancellationToken);
        return CounselingActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            message => StatusCode(StatusCodes.Status201Created, MessagingResourceAssembler.ToResource(message)));
    }
}
