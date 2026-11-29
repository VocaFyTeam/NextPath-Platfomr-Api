using VocaFy.NextPath.Platform.CareerExploration.Application.QueryServices;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Queries;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.CareerExploration.Domain.Repositories;
using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;

namespace VocaFy.NextPath.Platform.CareerExploration.Application.Internal.QueryServices;

public class FavoriteCareerQueryService(IFavoriteCareerRepository favoriteCareerRepository,
    IIamContextFacade iamContextFacade)
    : IFavoriteCareerQueryService
{
    public async Task<IEnumerable<FavoriteCareer>> Handle(GetFavoritesOfLinkedStudentsQuery query,
        CancellationToken cancellationToken)
    {
        var studentIds = await iamContextFacade.FetchLinkedStudentIdsByPsychologistUserId(
            query.PsychologistUserId, cancellationToken);
        return await favoriteCareerRepository.FindByStudentIdsAsync(
            studentIds.Select(id => new StudentId(id)).ToList(), cancellationToken);
    }

    public async Task<IEnumerable<FavoriteCareer>> Handle(GetFavoriteCareersByStudentIdQuery query,
        CancellationToken cancellationToken)
    {
        return await favoriteCareerRepository.FindByStudentIdAsync(query.StudentId, cancellationToken);
    }

    public async Task<FavoriteCareer?> Handle(GetFavoriteCareerByIdQuery query, CancellationToken cancellationToken)
    {
        return await favoriteCareerRepository.FindByFavoriteCareerIdAsNoTrackingAsync(
            query.FavoriteCareerId, cancellationToken);
    }
}
