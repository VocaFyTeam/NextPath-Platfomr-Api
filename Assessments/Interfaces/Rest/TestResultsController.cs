using System.Net.Mime;
using VocaFy.NextPath.Platform.Assessments.Application.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Application.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;
using VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Transform;
using VocaFy.NextPath.Platform.Resources.Errors;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest;

/// <remarks>
///     Access rules: a student only reads and writes their own results; a psychologist only reads the results
///     of the students with an ACTIVE link (accepted request) to them.
/// </remarks>
[ApiController]
[Route("api/v1/test-results")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Test Results")]
public class TestResultsController(
    ITestResultCommandService testResultCommandService,
    ITestResultQueryService testResultQueryService,
    ExternalIamService externalIamService,
    IStringLocalizer<ErrorMessages> errorLocalizer) : ControllerBase
{
    private async Task<AssessmentRequester> RequesterAsync(CancellationToken cancellationToken) =>
        await externalIamService.ResolveAsync(this.GetAuthenticatedUserId(), cancellationToken);

    private async Task<bool> CanReadStudentAsync(AssessmentRequester requester, Guid studentId,
        CancellationToken cancellationToken) =>
        requester.StudentId == studentId ||
        (requester.PsychologistId is { } psychologistId &&
         await externalIamService.HasActiveAssignment(psychologistId, studentId, cancellationToken));

    [HttpGet]
    [EndpointSummary("Get test results")]
    [EndpointDescription(
        "With ?studentId={guid} returns the results of one student (the student or a linked psychologist). Without it: a student gets their own results and a psychologist the results of their linked students.")]
    [ProducesResponseType(typeof(IEnumerable<TestResultResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetTestResults([FromQuery] Guid? studentId, CancellationToken cancellationToken)
    {
        var requester = await RequesterAsync(cancellationToken);
        if (requester.PsychologistId is null && requester.StudentId is null) return Unauthorized();

        IEnumerable<TestResult> results;
        if (studentId is { } requestedStudentId)
        {
            if (!await CanReadStudentAsync(requester, requestedStudentId, cancellationToken))
                return StatusCode(StatusCodes.Status403Forbidden);
            results = await testResultQueryService.Handle(new GetTestResultsByStudentIdQuery(requestedStudentId),
                cancellationToken);
        }
        else if (requester.StudentId is { } ownStudentId)
        {
            results = await testResultQueryService.Handle(new GetTestResultsByStudentIdQuery(ownStudentId),
                cancellationToken);
        }
        else
        {
            var linkedStudentIds = await externalIamService.FetchLinkedStudentIdsByPsychologistUserId(
                this.GetAuthenticatedUserId()!.Value, cancellationToken);
            results = await testResultQueryService.Handle(new GetTestResultsByStudentIdsQuery(linkedStudentIds),
                cancellationToken);
        }

        return Ok(results.Select(TestResultResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{testResultId:guid}")]
    [EndpointSummary("Get a test result by id")]
    [ProducesResponseType(typeof(TestResultResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTestResultById(Guid testResultId, CancellationToken cancellationToken)
    {
        var requester = await RequesterAsync(cancellationToken);
        if (requester.PsychologistId is null && requester.StudentId is null) return Unauthorized();

        var testResult = await testResultQueryService.Handle(new GetTestResultByIdQuery(testResultId),
            cancellationToken);
        if (testResult is not null && !await CanReadStudentAsync(requester, testResult.StudentId, cancellationToken))
            return StatusCode(StatusCodes.Status403Forbidden);
        return AssessmentsActionResultAssembler.ToActionResultFromEntity(this, testResult,
            AssessmentsError.TestResultNotFound, errorLocalizer,
            found => Ok(TestResultResourceFromEntityAssembler.ToResourceFromEntity(found)));
    }

    [HttpPost]
    [EndpointSummary("Submit a vocational test")]
    [EndpointDescription("status 'completed' calculates the vocational profile; 'pending' only saves answers.")]
    [ProducesResponseType(typeof(TestResultResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubmitTestResult([FromBody] SubmitTestResultResource resource,
        CancellationToken cancellationToken)
    {
        // The result is always stored on the account of the authenticated student.
        var requester = await RequesterAsync(cancellationToken);
        if (requester.PsychologistId is null && requester.StudentId is null) return Unauthorized();
        if (requester.StudentId != resource.StudentId) return StatusCode(StatusCodes.Status403Forbidden);

        var command = SubmitTestResultCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await testResultCommandService.Handle(command, cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromResult(this, result,
            created => CreatedAtAction(nameof(GetTestResultById), new { testResultId = created.Id.Value },
                TestResultResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }

    [HttpPut("{testResultId:guid}")]
    [EndpointSummary("Continue or finish a pending test")]
    [ProducesResponseType(typeof(TestResultResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateTestResult(Guid testResultId, [FromBody] SubmitTestResultResource resource,
        CancellationToken cancellationToken)
    {
        var requester = await RequesterAsync(cancellationToken);
        if (requester.PsychologistId is null && requester.StudentId is null) return Unauthorized();
        var existing = await testResultQueryService.Handle(new GetTestResultByIdQuery(testResultId),
            cancellationToken);
        if (existing is not null && existing.StudentId != requester.StudentId)
            return StatusCode(StatusCodes.Status403Forbidden);

        var command = SubmitTestResultCommandFromResourceAssembler.ToUpdateCommandFromResource(testResultId, resource);
        var result = await testResultCommandService.Handle(command, cancellationToken);
        return AssessmentsActionResultAssembler.ToActionResultFromResult(this, result,
            updated => Ok(TestResultResourceFromEntityAssembler.ToResourceFromEntity(updated)));
    }
}
