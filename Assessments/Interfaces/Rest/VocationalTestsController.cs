using EUserRole = VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects.EUserRole;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using VocaFy.NextPath.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using System.Net.Mime;
using VocaFy.NextPath.Platform.Assessments.Application.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Transform;
using VocaFy.NextPath.Platform.Resources.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest;

[ApiController]
[Route("api/v1/vocational-tests")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Vocational Tests")]
public class VocationalTestsController(
    IVocationalTestCommandService vocationalTestCommandService,
    IVocationalTestQueryService vocationalTestQueryService,
    IVocationalTestDraftCommandService draftCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get all vocational tests")]
    [EndpointDescription("Returns the catalog of vocational tests ordered by the 'order' field.")]
    [ProducesResponseType(typeof(IEnumerable<VocationalTestResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllVocationalTests(CancellationToken cancellationToken)
    {
        var tests = await vocationalTestQueryService.Handle(new GetAllVocationalTestsQuery(this.GetAuthenticatedUserId()), cancellationToken);
        return Ok(tests.Select(VocationalTestResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{vocationalTestId:guid}")]
    [EndpointSummary("Get a vocational test by id")]
    [ProducesResponseType(typeof(VocationalTestResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVocationalTestById(Guid vocationalTestId, CancellationToken cancellationToken)
    {
        var test = await vocationalTestQueryService.Handle(new GetVocationalTestByIdQuery(vocationalTestId, this.GetAuthenticatedUserId()),
            cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromEntity(this, test,
            AssessmentsError.VocationalTestNotFound, errorLocalizer,
            found => Ok(VocationalTestResourceFromEntityAssembler.ToResourceFromEntity(found)));
    }

    [HttpPost]
    [EndpointSummary("Create a vocational test with its questions")]
    [EndpointDescription("Used to load the test catalog (NextPath IA, Holland, Kuder...).")]
    [ProducesResponseType(typeof(VocationalTestResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateVocationalTest([FromBody] CreateVocationalTestResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateVocationalTestCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await vocationalTestCommandService.Handle(command, cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromResult(this, result,
            created => CreatedAtAction(nameof(GetVocationalTestById), new { vocationalTestId = created.Id.Value },
                VocationalTestResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }

    [HttpPost("drafts/generate")]
    [Authorize(EUserRole.Psychologist)]
    [EndpointSummary("Generate or refine a test draft with AI")]
    [EndpointDescription("The result is stored as a draft: students never see it until the psychologist publishes it.")]
    [ProducesResponseType(typeof(TestDraftResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GenerateTestDraft([FromBody] GenerateTestDraftResource resource,
        CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await draftCommandService.Handle(TestDraftAssembler.ToCommand(userId.Value, resource),
            cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromResult(this, result,
            generation => Ok(TestDraftAssembler.ToResource(generation.Test, generation.AssistantMessage)));
    }

    [HttpPut("{vocationalTestId:guid}")]
    [Authorize(EUserRole.Psychologist)]
    [EndpointSummary("Edit one of my test drafts")]
    [ProducesResponseType(typeof(TestDraftResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateTestDraft(Guid vocationalTestId, [FromBody] UpdateTestDraftResource resource,
        CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await draftCommandService.Handle(
            TestDraftAssembler.ToCommand(userId.Value, vocationalTestId, resource), cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromResult(this, result,
            test => Ok(TestDraftAssembler.ToResource(test)));
    }

    [HttpPost("{vocationalTestId:guid}/publication")]
    [Authorize(EUserRole.Psychologist)]
    [EndpointSummary("Approve and publish my test, assigning it to linked students")]
    [ProducesResponseType(typeof(VocationalTestResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> PublishVocationalTest(Guid vocationalTestId,
        [FromBody] PublishVocationalTestResource resource, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await draftCommandService.Handle(
            new PublishVocationalTestCommand(userId.Value, vocationalTestId, (resource.StudentIds ?? []).ToList()),
            cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromResult(this, result,
            test => Ok(VocationalTestResourceFromEntityAssembler.ToResourceFromEntity(test)));
    }

    [HttpDelete("{vocationalTestId:guid}")]
    [Authorize(EUserRole.Psychologist)]
    [EndpointSummary("Delete one of my test drafts")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteTestDraft(Guid vocationalTestId, CancellationToken cancellationToken)
    {
        var userId = this.GetAuthenticatedUserId();
        if (userId is null) return Unauthorized();

        var result = await draftCommandService.Handle(new DeleteTestDraftCommand(userId.Value, vocationalTestId),
            cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromResult(this, result, _ => NoContent());
    }
}
