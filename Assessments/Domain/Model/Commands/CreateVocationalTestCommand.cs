using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;


public record CreateVocationalTestCommand(
    string Title,
    string ShortName,
    string Headline,
    string Description,
    string Instructions,
    ETestType Type,
    bool Featured,
    int Order,
    string Version,
    int DurationMinutes,
    IEnumerable<TestQuestionData> Questions);

public record TestQuestionData(
    int Order,
    ETestType Type,
    string Text,
    EAffinityDimension? Area,
    string? Placeholder,
    IEnumerable<QuestionOptionData> Options);

public record QuestionOptionData(string Code, string Text, EAffinityDimension Area);

public record GeneratedQuestionData(
    int Order,
    string Dimension,
    string Indicator,
    string Text,
    IEnumerable<QuestionOptionData> Options);
