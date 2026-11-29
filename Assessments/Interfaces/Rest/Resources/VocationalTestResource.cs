namespace VocaFy.NextPath.Platform.Assessments.Interfaces.Rest.Resources;

public record VocationalTestResource(
    Guid Id,
    string Title,
    string ShortName,
    string Headline,
    string Description,
    string Instructions,
    string Type,
    bool Featured,
    int Order,
    string Version,
    int DurationMinutes,
    string Status = "published",
    Guid? AuthorPsychologistId = null,
    IEnumerable<Guid>? AssignedStudentIds = null,
    string ResultsGuide = "");
