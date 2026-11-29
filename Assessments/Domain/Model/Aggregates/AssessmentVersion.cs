using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Aggregates.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;

public class AssessmentVersion : AggregateRoot
{
    public const string CatalogModelId = "catalog";

    public AssessmentVersion()
    {
        TestVersion = string.Empty;
        BlueprintCode = string.Empty;
        BlueprintVersion = string.Empty;
        PromptVersion = string.Empty;
        ModelId = string.Empty;
        Questions = new List<TestQuestion>();
    }

    private AssessmentVersion(VocationalTest test, Guid studentId, EQuestionSource source) : this()
    {
        if (studentId == Guid.Empty) throw new ArgumentException("Student id is required.", nameof(studentId));
        Id = AssessmentVersionId.New();
        VocationalTestId = test.Id;
        StudentId = studentId;
        TestVersion = test.Version;
        Source = source;
        GeneratedAt = DateTime.UtcNow;
    }

    public AssessmentVersionId Id { get; }
    public VocationalTestId VocationalTestId { get; private set; }
    public Guid StudentId { get; private set; }
    public string TestVersion { get; private set; }
    public EQuestionSource Source { get; private set; }
    public string BlueprintCode { get; private set; }
    public string BlueprintVersion { get; private set; }
    public string PromptVersion { get; private set; }
    public string ModelId { get; private set; }
    public string? FallbackReason { get; private set; }
    public DateTime GeneratedAt { get; private set; }
    public ICollection<TestQuestion> Questions { get; }

    [NotMapped] public bool IsGenerated => Source == EQuestionSource.Generated;

    public static AssessmentVersion FromGeneratedQuestions(VocationalTest test, Guid studentId,
        AssessmentBlueprint blueprint, string promptVersion, string modelId,
        IEnumerable<GeneratedQuestionData> questions)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(promptVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(modelId);
        var version = new AssessmentVersion(test, studentId, EQuestionSource.Generated)
        {
            BlueprintCode = blueprint.Code,
            BlueprintVersion = blueprint.Version,
            PromptVersion = promptVersion,
            ModelId = modelId
        };
        foreach (var question in questions)
            version.Questions.Add(new TestQuestion(question.Order, ETestType.Choice, question.Text, null, null,
                question.Options.Select(option => new QuestionOption(option.Code, option.Text, option.Area)),
                question.Dimension, question.Indicator));
        if (version.Questions.Count == 0)
            throw new ArgumentException("A generated version needs at least one question.", nameof(questions));
        return version;
    }

    public static AssessmentVersion FromCatalog(VocationalTest test, Guid studentId, string reason) =>
        new(test, studentId, EQuestionSource.Catalog)
        {
            ModelId = CatalogModelId,
            FallbackReason = reason.Length > 200 ? reason[..200] : reason
        };

    public IEnumerable<TestQuestion> QuestionsOf(VocationalTest test)
    {
        if (test.Id != VocationalTestId)
            throw new InvalidOperationException("The assessment version belongs to another vocational test.");
        return (IsGenerated ? Questions : test.Questions).OrderBy(question => question.Order);
    }

    public bool BelongsTo(Guid studentId, Guid vocationalTestId) =>
        StudentId == studentId && VocationalTestId.Value == vocationalTestId;
}
