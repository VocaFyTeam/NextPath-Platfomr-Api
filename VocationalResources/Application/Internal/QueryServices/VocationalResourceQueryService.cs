using VocaFy.NextPath.Platform.VocationalResources.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.VocationalResources.Application.QueryServices;
using VocaFy.NextPath.Platform.VocationalResources.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.VocationalResources.Domain.Model.Queries;
using VocaFy.NextPath.Platform.VocationalResources.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.VocationalResources.Domain.Repositories;

namespace VocaFy.NextPath.Platform.VocationalResources.Application.Internal.QueryServices;

public class VocationalResourceQueryService(
    IVocationalResourceRepository vocationalResourceRepository,
    ExternalIamService externalIamService) : IVocationalResourceQueryService
{
    public async Task<VocationalResource?> Handle(GetVocationalResourceByIdQuery query,
        CancellationToken cancellationToken)
    {
        var resource = await vocationalResourceRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
        if (resource is null || query.RequesterUserId is null) return resource;
        var visibleOwners = await VisibleOwnersAsync(query.RequesterUserId.Value, cancellationToken);
        return visibleOwners.Contains(resource.PsychologistId) ? resource : null;
    }

    public async Task<VocationalResourceDownload?> Handle(GetVocationalResourceFileQuery query,
        CancellationToken cancellationToken)
    {
        var resource = await Handle(
            new GetVocationalResourceByIdQuery(new VocationalResourceId(query.ResourceId), query.RequesterUserId),
            cancellationToken);
        if (resource is not { HasStoredFile: true }) return null;
        var file = await vocationalResourceRepository.FindFileAsync(resource.Id, cancellationToken);
        return file is null
            ? null
            : new VocationalResourceDownload(resource.FileName!, resource.ContentType!, file.Content);
    }

    public async Task<IEnumerable<VocationalResource>> Handle(GetAllVocationalResourcesQuery query,
        CancellationToken cancellationToken)
    {
        if (query.RequesterUserId is null)
        {
            PsychologistId? psychologistId = query.PsychologistId is { } id ? new PsychologistId(id) : null;
            return await vocationalResourceRepository.FindAllAsync(psychologistId, query.Category, cancellationToken);
        }

        var visibleOwners = await VisibleOwnersAsync(query.RequesterUserId.Value, cancellationToken);
        if (query.PsychologistId is { } requestedOwner)
            visibleOwners = visibleOwners.Where(owner => owner.Value == requestedOwner).ToList();
        return await vocationalResourceRepository.FindByPsychologistIdsAsync(visibleOwners, query.Category,
            cancellationToken);
    }

    private async Task<IReadOnlyList<PsychologistId>> VisibleOwnersAsync(Guid userId,
        CancellationToken cancellationToken)
    {
        var psychologistId = await externalIamService.FetchPsychologistIdByUserId(userId, cancellationToken);
        return psychologistId is not null
            ? [psychologistId.Value]
            : await externalIamService.FetchLinkedPsychologistIdsByUserId(userId, cancellationToken);
    }
}
