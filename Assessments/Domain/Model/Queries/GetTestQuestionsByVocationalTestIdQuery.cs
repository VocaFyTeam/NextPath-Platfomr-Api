namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;

public record GetTestQuestionsByVocationalTestIdQuery(Guid VocationalTestId, Guid? RequesterUserId = null);
