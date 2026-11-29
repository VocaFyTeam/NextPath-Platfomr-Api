using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Application.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;
using VocaFy.NextPath.Platform.Assessments.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.QueryServices;

public class VocationalTestQueryService(
    IVocationalTestRepository vocationalTestRepository,
    ExternalIamService externalIamService) : IVocationalTestQueryService
{
    public async Task<IEnumerable<VocationalTest>> Handle(GetAllVocationalTestsQuery query,
        CancellationToken cancellationToken)
    {
        var requester = await externalIamService.ResolveAsync(query.RequesterUserId, cancellationToken);
        return (await vocationalTestRepository.ListOrderedAsNoTrackingAsync(cancellationToken))
            .Where(test => test.IsVisibleTo(requester.PsychologistId, requester.StudentId));
    }

    public async Task<VocationalTest?> Handle(GetVocationalTestByIdQuery query, CancellationToken cancellationToken)
    {
        var test = await vocationalTestRepository.FindByTestIdAsNoTrackingAsync(query.VocationalTestId,
            cancellationToken);
        if (test is null) return null;
        var requester = await externalIamService.ResolveAsync(query.RequesterUserId, cancellationToken);
        return test.IsVisibleTo(requester.PsychologistId, requester.StudentId) ? test : null;
    }

    public async Task<IEnumerable<TestQuestion>> Handle(GetTestQuestionsByVocationalTestIdQuery query,
        CancellationToken cancellationToken)
    {
        var vocationalTest = await vocationalTestRepository.FindWithQuestionsByIdAsNoTrackingAsync(
            query.VocationalTestId, cancellationToken);
        if (vocationalTest is null) return [];
        var requester = await externalIamService.ResolveAsync(query.RequesterUserId, cancellationToken);
        return vocationalTest.IsVisibleTo(requester.PsychologistId, requester.StudentId)
            ? vocationalTest.OrderedQuestions
            : [];
    }
}
