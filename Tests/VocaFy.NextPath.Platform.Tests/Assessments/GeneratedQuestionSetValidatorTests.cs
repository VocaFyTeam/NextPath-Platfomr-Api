using VocaFy.NextPath.Platform.Assessments.Application.Internal.QuestionGeneration;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using static VocaFy.NextPath.Platform.Tests.Assessments.TestData;

namespace VocaFy.NextPath.Platform.Tests.Assessments;

public class GeneratedQuestionSetValidatorTests
{
    private static QuestionSetValidationResult Validate(string json) =>
        GeneratedQuestionSetValidator.Validate(json, Blueprint);

    private static List<object> Replace(int index, object question)
    {
        var questions = ValidQuestions();
        questions[index] = question;
        return questions;
    }

    private static object WithOptions(params (string Text, string Tag)[] options) => new
    {
        dimension = "interests",
        indicator = "arte",
        text = "Cuando visitas una biblioteca, ¿qué sección exploras primero?",
        options = options.Select((option, i) => new { code = $"c{i}", text = option.Text, scoreTag = option.Tag })
    };

    [Fact]
    public void Valid_set_produces_questions_matching_the_blueprint()
    {
        var result = Validate(ValidJson());

        Assert.True(result.IsValid, string.Join("\n", result.Errors));
        Assert.Equal(Blueprint.TotalQuestions, result.Questions.Count);
        foreach (var dimension in Blueprint.Dimensions)
            Assert.Equal(dimension.QuestionCount, result.Questions.Count(q => q.Dimension == dimension.Code));
        Assert.All(result.Questions, question =>
        {
            Assert.Equal(Enum.GetValues<EAffinityDimension>().Length, question.Options.Count());
            Assert.Equal(Enum.GetValues<EAffinityDimension>().ToHashSet(), question.Options.Select(o => o.Area).ToHashSet());
        });
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("{\"questions\": [")]
    [InlineData("{}")]
    [InlineData("{\"questions\": []}")]
    public void Malformed_or_empty_json_is_rejected(string json)
    {
        var result = Validate(json);

        Assert.False(result.IsValid);
        Assert.Empty(result.Questions);
    }

    [Fact]
    public void Incomplete_set_reports_wrong_amount_and_dimension_coverage()
    {
        var questions = ValidQuestions();
        questions.RemoveAt(questions.Count - 1);

        var result = Validate(Json(questions));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains($"exactamente {Blueprint.TotalQuestions} preguntas"));
        Assert.Contains(result.Errors, e => e.Contains("work-preferences"));
    }

    [Fact]
    public void Missing_fields_are_rejected()
    {
        var result = Validate(Json(Replace(0, new { dimension = "interests", text = "¿Qué haces?" })));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("indicador"));
        Assert.Contains(result.Errors, e => e.Contains("enunciado"));
        Assert.Contains(result.Errors, e => e.Contains("alternativas"));
    }

    [Fact]
    public void Unknown_dimension_is_rejected()
    {
        var result = Validate(Json(Replace(0, ValidQuestion(0, "personality"))));

        Assert.Contains(result.Errors, e => e.Contains("\"personality\" no permitida"));
    }

    [Fact]
    public void Duplicate_questions_are_rejected()
    {
        var questions = ValidQuestions();
        questions[1] = questions[0];

        var result = Validate(Json(questions));

        Assert.Contains(result.Errors, e => e.Contains("duplicada o demasiado similar"));
    }

    [Fact]
    public void Wrong_number_of_options_is_rejected()
    {
        var result = Validate(Json(Replace(0, WithOptions(("Leer novelas", "artistic"), ("Ayudar", "social")))));

        Assert.Contains(result.Errors, e => e.Contains("exactamente 5 alternativas"));
    }

    [Fact]
    public void Repeated_or_invalid_score_tags_are_rejected()
    {
        var result = Validate(Json(Replace(0, WithOptions(
            ("Leer novelas", "artistic"), ("Pintar cuadros", "artistic"), ("Ayudar a otros", "social"),
            ("Resolver acertijos", "investigative"), ("Vender rifas", "realistic")))));

        Assert.Contains(result.Errors, e => e.Contains("repite la etiqueta de puntuación"));
        Assert.Contains(result.Errors, e => e.Contains("etiqueta de puntuación inválida \"realistic\""));
    }

    [Fact]
    public void Questions_that_name_a_profession_are_rejected()
    {
        var result = Validate(Json(Replace(0, WithOptions(
            ("Ser médico en un hospital", "social"), ("Pintar cuadros", "artistic"),
            ("Resolver acertijos", "investigative"), ("Vender rifas", "enterprising"),
            ("Ordenar archivos", "conventional")))));

        Assert.Contains(result.Errors, e => e.Contains("profesión (\"medico\")"));
    }

    [Theory]
    [InlineData("¿No crees que ayudar a otros es lo más importante en la vida?", "dirigida")]
    [InlineData("¿Te gusta dibujar? ¿Y también te gusta cantar en público?", "más de una pregunta")]
    [InlineData("¿Qué?", "entre 15 y 300")]
    public void Biased_double_or_short_wording_is_rejected(string text, string expectedError)
    {
        var result = Validate(Json(Replace(0, new
        {
            dimension = "interests",
            indicator = "arte",
            text,
            options = new[] { "artistic", "social", "investigative", "enterprising", "conventional" }
                .Select((tag, i) => new { code = $"c{i}", text = $"Alternativa {tag}", scoreTag = tag })
        })));

        Assert.Contains(result.Errors, e => e.Contains(expectedError));
    }
}
