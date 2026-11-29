using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Aggregates.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;

/// <summary>
///     Vocational test of the catalog (NextPath IA, Holland, Kuder...). Aggregate root that owns its questions.
/// </summary>
public class VocationalTest : AggregateRoot
{
    public VocationalTest()
    {
        Title = string.Empty;
        ShortName = string.Empty;
        Headline = string.Empty;
        Description = string.Empty;
        Instructions = string.Empty;
        Version = "1.0";
        Questions = new List<TestQuestion>();
        Assignments = new List<TestAssignment>();
        ResultsGuide = string.Empty;
        Status = ETestStatus.Published;
    }

    private VocationalTest(Guid authorPsychologistId, TestDraftContent content) : this()
    {
        Id = VocationalTestId.New();
        AuthorPsychologistId = authorPsychologistId;
        Status = ETestStatus.Draft;
        Type = ETestType.Choice;
        Version = "1.0";
        ApplyContent(content);
    }

    public VocationalTest(CreateVocationalTestCommand command) : this()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(command.Title);
        Id = VocationalTestId.New();
        Title = command.Title;
        ShortName = string.IsNullOrWhiteSpace(command.ShortName) ? command.Title : command.ShortName;
        Headline = string.IsNullOrWhiteSpace(command.Headline) ? command.Title.ToUpperInvariant() : command.Headline;
        Description = command.Description;
        Instructions = command.Instructions;
        Type = command.Type;
        Featured = command.Featured;
        Order = command.Order;
        Version = string.IsNullOrWhiteSpace(command.Version) ? "1.0" : command.Version;
        DurationMinutes = command.DurationMinutes;
        foreach (var question in command.Questions) AddQuestion(question);
    }

    public VocationalTestId Id { get; }
    public string Title { get; private set; }
    public string ShortName { get; private set; }
    public string Headline { get; private set; }
    public string Description { get; private set; }
    public string Instructions { get; private set; }
    public ETestType Type { get; private set; }
    public bool Featured { get; private set; }
    public int Order { get; private set; }
    public string Version { get; private set; }
    public int DurationMinutes { get; private set; }
    public ICollection<TestQuestion> Questions { get; }

    public Guid? AuthorPsychologistId { get; private set; }

    public ETestStatus Status { get; private set; }

    public string ResultsGuide { get; private set; }

    public ICollection<TestAssignment> Assignments { get; }

    public bool IsDraft => Status == ETestStatus.Draft;

    public bool IsAuthoredBy(Guid psychologistId) => AuthorPsychologistId == psychologistId;

    public bool IsAssignedTo(Guid studentId) => Assignments.Any(assignment => assignment.StudentId == studentId);

    public bool IsVisibleTo(Guid? psychologistId, Guid? studentId) =>
        AuthorPsychologistId is null ||
        (psychologistId is not null && IsAuthoredBy(psychologistId.Value)) ||
        (!IsDraft && studentId is not null && IsAssignedTo(studentId.Value));

    public static VocationalTest CreateDraft(Guid authorPsychologistId, TestDraftContent content) =>
        new(authorPsychologistId, content);

    public void ReviseDraft(TestDraftContent content)
    {
        if (!IsDraft) throw new InvalidOperationException("Only drafts can be revised.");
        Questions.Clear();
        ApplyContent(content);
    }

    public void Publish(IEnumerable<Guid> studentIds)
    {
        Status = ETestStatus.Published;
        Assignments.Clear();
        foreach (var studentId in studentIds.Distinct()) Assignments.Add(new TestAssignment(studentId));
    }

    private void ApplyContent(TestDraftContent content)
    {
        Title = content.Title.Trim();
        ShortName = Title.Length <= 60 ? Title : Title[..60];
        Headline = Title.ToUpperInvariant().Length <= 120 ? Title.ToUpperInvariant() : Title.ToUpperInvariant()[..120];
        Description = content.Description.Trim();
        Instructions = content.Instructions.Trim();
        DurationMinutes = content.DurationMinutes;
        ResultsGuide = content.ResultsGuide;
        Order = 100;
        foreach (var question in content.Questions) AddQuestion(question);
    }

    [NotMapped]
    public IEnumerable<TestQuestion> OrderedQuestions => Questions.OrderBy(question => question.Order);

    public void AddQuestion(TestQuestionData data)
    {
        var options = data.Options.Select(option => new QuestionOption(option.Code, option.Text, option.Area));
        Questions.Add(new TestQuestion(data.Order, data.Type, data.Text, data.Area, data.Placeholder, options));
    }

    /// <summary>
    ///     Business rule: every answered question must belong to this test.
    /// </summary>
    public bool ContainsAllQuestions(IEnumerable<Guid> questionIds) =>
        questionIds.All(questionId => Questions.Any(question => question.Id.Value == questionId));
}
