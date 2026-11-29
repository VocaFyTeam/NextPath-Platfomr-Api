using System.Net.Mime;
using VocaFy.NextPath.Platform.Iam.Application.CommandServices;
using VocaFy.NextPath.Platform.Iam.Application.QueryServices;
using VocaFy.NextPath.Platform.Iam.Domain.Model;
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
[Tags("Users")]
public class UsersController(
    IUserCommandService userCommandService,
    IUserQueryService userQueryService,
    IStudentQueryService studentQueryService,
    IPsychologistQueryService psychologistQueryService,
    ILinkingQueryService linkingQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [EndpointSummary("Sign up")]
    [EndpointDescription("Registers a student or a psychologist (users + students/psychologists)")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SignUp([FromBody] SignUpResource resource, CancellationToken cancellationToken)
    {
        var command = IamCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await userCommandService.Handle(command, cancellationToken);
        return IamActionResultAssembler.ToActionResult(this, result, problemDetailsFactory,
            created => CreatedAtAction(nameof(GetUserById), new { userId = created.user.Id.Value },
                UserResourceFromEntityAssembler.ToResourceFromEntity(created.user, created.profileId)));
    }

    [HttpGet("{userId:guid}")]
    [EndpointSummary("Get a user by id")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserById(Guid userId, CancellationToken cancellationToken)
    {
        if (this.GetAuthenticatedUserId() != userId) return StatusCode(StatusCodes.Status403Forbidden);

        var user = await userQueryService.Handle(new GetUserByIdQuery(new UserId(userId)), cancellationToken);
        if (user is null)
            return IamActionResultAssembler.ToNotFound(this, IamError.UserNotFound, errorLocalizer,
                problemDetailsFactory);

        var profileId = user.IsStudent()
            ? (await studentQueryService.Handle(new GetStudentByUserIdQuery(user.Id), cancellationToken))?.Id.Value
            : (await psychologistQueryService.Handle(new GetPsychologistByUserIdQuery(user.Id), cancellationToken))
            ?.Id.Value;
        return Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user, profileId ?? Guid.Empty));
    }

    [HttpGet]
    [EndpointSummary("Get all users")]
    [ProducesResponseType(typeof(IEnumerable<UserResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers([FromQuery] string? role, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();
        if (role is not null && !role.Equals("student", StringComparison.OrdinalIgnoreCase))
            return StatusCode(StatusCodes.Status403Forbidden);

        var assignments = (await linkingQueryService.Handle(
                new GetAssignmentsQuery(userId.Value, EAssignmentStatus.Active), cancellationToken))
            .Where(assignment => assignment.Psychologist.UserId == userId.Value)
            .ToList();
        if (assignments.Count == 0 &&
            await psychologistQueryService.Handle(new GetPsychologistByUserIdQuery(new UserId(userId.Value)),
                cancellationToken) is null)
            return StatusCode(StatusCodes.Status403Forbidden);

        return Ok(assignments.Select(assignment => new UserResource(assignment.Student.UserId,
            assignment.Student.Email, "student", false, assignment.StartedAt, assignment.Student.ProfileId,
            assignment.Student.FirstName, assignment.Student.LastName)));
    }
}
