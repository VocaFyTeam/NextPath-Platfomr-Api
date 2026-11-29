using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace VocaFy.NextPath.Platform.Tests.Assessments;

/// <summary>Builders for valid / broken question sets and a relational in-memory database.</summary>
public static class TestData
{
    public static readonly AssessmentBlueprint Blueprint = AssessmentBlueprint.Default;

    private static readonly string[] Areas = ["artistic", "social", "investigative", "enterprising", "conventional"];

    /// <summary>Distinct, unbiased sentences so the similarity check never flags them.</summary>
    private static readonly string[] Topics =
    [
        "un fin de semana libre", "un proyecto del colegio", "una feria de tu comunidad", "una tarde en casa",
        "un viaje de estudios", "un club escolar nuevo", "una campaña de reciclaje", "un concurso de ideas",
        "una visita a un museo", "un voluntariado de verano", "una clase de laboratorio", "un evento deportivo"
    ];

    private static readonly string[] Verbs =
    [
        "Durante", "Si participas en", "Imagina que organizan", "Cuando preparas", "Al planificar", "En",
        "Mientras ocurre", "Para", "Frente a", "Después de", "Antes de", "Tras"
    ];

    public static object ValidQuestion(int index, string dimension, string indicator = "tecnología") => new
    {
        dimension,
        indicator,
        text = $"{Verbs[index]} {Topics[index]}, ¿qué actividad elegirías primero?",
        options = Areas.Select((area, i) => new
        {
            code = ((char)('a' + i)).ToString(),
            text = $"Opción {area} para {Topics[index]}",
            scoreTag = area
        }).ToArray()
    };

    public static List<object> ValidQuestions()
    {
        var questions = new List<object>();
        foreach (var dimension in Blueprint.Dimensions)
            for (var i = 0; i < dimension.QuestionCount; i++)
                questions.Add(ValidQuestion(questions.Count, dimension.Code));
        return questions;
    }

    public static string Json(IEnumerable<object> questions) => JsonSerializer.Serialize(new { questions });

    public static string ValidJson() => Json(ValidQuestions());

    public static QuestionGenerationResponse Response(string json) =>
        new(json, "gemini-test-model", "prompt-test-v1");

    public static CreateVocationalTestCommand ChoiceTestCommand(string title = "Test de Holland",
        ETestType type = ETestType.Choice) => new(title, "", "", "Descripción", "Instrucciones", type, false, 1, "2.0",
        20,
    [
        new TestQuestionData(1, type, "¿Qué prefieres hacer en tu tiempo libre?", null, null,
        [
            new QuestionOptionData("o1", "Pintar un mural", EAffinityDimension.Artistic),
            new QuestionOptionData("o2", "Ayudar a un amigo", EAffinityDimension.Social)
        ]),
        new TestQuestionData(2, type, "¿Qué tarea escolar disfrutas más?", null, null,
        [
            new QuestionOptionData("o1", "Un experimento", EAffinityDimension.Investigative),
            new QuestionOptionData("o2", "Ordenar el archivo", EAffinityDimension.Conventional)
        ])
    ]);

    /// <summary>SQLite in-memory database with the real AppDbContext model (relational constraints apply).</summary>
    public sealed class Database : IDisposable
    {
        private readonly SqliteConnection _connection = new("DataSource=:memory:");

        public Database()
        {
            _connection.Open();
            using var context = NewContext();
            context.Database.EnsureCreated();
        }

        public AppDbContext NewContext() =>
            new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);

        public async Task<VocationalTest> SeedTestAsync(CreateVocationalTestCommand? command = null)
        {
            await using var context = NewContext();
            var test = new VocationalTest(command ?? ChoiceTestCommand());
            context.Add(test);
            await context.SaveChangesAsync();
            return test;
        }

        public void Dispose() => _connection.Dispose();
    }
}
