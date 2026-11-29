using VocaFy.NextPath.Platform.VocationalResources.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.VocationalResources.Domain.Model.Queries;

public record GetVocationalResourceByIdQuery(VocationalResourceId Id, Guid? RequesterUserId = null);
