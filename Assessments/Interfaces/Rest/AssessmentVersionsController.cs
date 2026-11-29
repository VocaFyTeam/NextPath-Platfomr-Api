using System.Net.Mime;
using VocaFy.NextPath.Platform.Assessments.Application.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Transform;
using VocaFy.NextPath.Platform.Resources.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest;

[ApiController]
[Route("api/v1/assessment-versions")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Vocational Tests")]
public class AssessmentVersionsController(
    IAssessmentVersionCommandService assessmentVersionCommandService,
    IAssessmentVersionQueryService assessmentVersionQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Start or resume a vocational test attempt")]
    [EndpointDescription("Returns the question set of the attempt. It is generated once and reused until the attempt is completed; when generation is disabled or fails, the approved catalog questions are returned.")]
    [ProducesResponseType(typeof(AssessmentVersionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartAssessment([FromBody] StartAssessmentResource resource,
        CancellationToken cancellationToken)
    {
        var result = await assessmentVersionCommandService.Handle(
            new StartAssessmentCommand(resource.StudentId, resource.TestId), cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromResult(this, result,
            questionSet => Ok(AssessmentVersionResourceFromEntityAssembler.ToResourceFromEntity(questionSet)));
    }

    [HttpGet("{assessmentVersionId:guid}")]
    [EndpointSummary("Get an assessment version with its questions")]
    [ProducesResponseType(typeof(AssessmentVersionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAssessmentVersionById(Guid assessmentVersionId,
        CancellationToken cancellationToken)
    {
        var questionSet = await assessmentVersionQueryService.Handle(
            new GetAssessmentVersionByIdQuery(assessmentVersionId), cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromEntity(this, questionSet,
            AssessmentsError.AssessmentVersionNotFound, errorLocalizer,
            found => Ok(AssessmentVersionResourceFromEntityAssembler.ToResourceFromEntity(found)));
    }
}
