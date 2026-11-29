namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;

public record GetVocationalTestByIdQuery(Guid VocationalTestId, Guid? RequesterUserId = null);
