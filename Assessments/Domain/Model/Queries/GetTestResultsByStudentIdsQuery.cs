namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Queries;

/// <summary>Results of several students (the students linked to a psychologist).</summary>
public record GetTestResultsByStudentIdsQuery(IReadOnlyCollection<Guid> StudentIds);
