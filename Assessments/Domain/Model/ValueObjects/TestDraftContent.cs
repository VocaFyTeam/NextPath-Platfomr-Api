using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

public record TestDraftContent(
    string Title,
    string Description,
    string Instructions,
    int DurationMinutes,
    string ResultsGuide,
    IReadOnlyList<TestQuestionData> Questions)
{
    public const int MinQuestions = 3;
    public const int MaxQuestions = 30;
    public const int MinOptions = 2;
    public const int MaxOptions = 6;

    public static TestDraftContent Create(string? title, string? description, string? instructions,
        int durationMinutes, string? resultsGuide,
        IEnumerable<(string? Text, IEnumerable<(string? Text, EAffinityDimension Area)> Options)> questions) =>
        new(title?.Trim() ?? string.Empty, description?.Trim() ?? string.Empty, instructions?.Trim() ?? string.Empty,
            durationMinutes, resultsGuide ?? string.Empty,
            questions.Select((question, index) => new TestQuestionData(index + 1, ETestType.Choice,
                    question.Text?.Trim() ?? string.Empty, null, null,
                    question.Options.Select((option, optionIndex) => new QuestionOptionData(
                            ((char)('A' + optionIndex)).ToString(), option.Text?.Trim() ?? string.Empty, option.Area))
                        .ToList()))
                .ToList());

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Title) || Title.Trim().Length > 100) return "The title is required (max 100 characters).";
        if ((Description?.Length ?? 0) > 500) return "The description can have up to 500 characters.";
        if ((Instructions?.Length ?? 0) > 500) return "The instructions can have up to 500 characters.";
        if (DurationMinutes is < 1 or > 180) return "The duration must be between 1 and 180 minutes.";
        if (Questions.Count is < MinQuestions or > MaxQuestions)
            return $"A test needs between {MinQuestions} and {MaxQuestions} questions.";
        foreach (var question in Questions)
        {
            if (string.IsNullOrWhiteSpace(question.Text) || question.Text.Length > 500)
                return "Every question needs a text of up to 500 characters.";
            var options = question.Options.ToList();
            if (options.Count is < MinOptions or > MaxOptions)
                return $"Every question needs between {MinOptions} and {MaxOptions} options.";
            if (options.Any(option => string.IsNullOrWhiteSpace(option.Text) || option.Text.Length > 240))
                return "Every option needs a text of up to 240 characters.";
        }

        return null;
    }
}
