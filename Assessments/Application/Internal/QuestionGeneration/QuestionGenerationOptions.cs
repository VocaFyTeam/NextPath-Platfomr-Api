using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.QuestionGeneration;

public class QuestionGenerationOptions
{
    public const string SectionName = "QuestionGeneration";

    public bool Enabled { get; set; }

    public ETestType[] EligibleTestTypes { get; set; } = [ETestType.Choice];

    public int MaxGenerationsPerStudentPerDay { get; set; } = 3;

    public int MaxValidationRetries { get; set; } = 1;
}
