using Microsoft.Extensions.Options;
using VocaFy.NextPath.Platform.Assessments.Application.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.CommandServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.QuestionGeneration;
using VocaFy.NextPath.Platform.Assessments.Application.QueryServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Repositories;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.AI.Gemini;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace VocaFy.NextPath.Platform.Assessments;

public static class AssessmentsServiceCollectionExtensions
{

    public static IServiceCollection AddAssessmentsQuestionGeneration(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<QuestionGenerationOptions>(configuration.GetSection(QuestionGenerationOptions.SectionName));
        services.Configure<GeminiOptions>(configuration.GetSection(GeminiOptions.SectionName));

        services.AddScoped<IAssessmentVersionRepository, AssessmentVersionRepository>();
        services.AddScoped<IAssessmentVersionCommandService, AssessmentVersionCommandService>();
        services.AddScoped<IAssessmentVersionQueryService, AssessmentVersionQueryService>();

        services.AddHttpClient<IQuestionGenerator, GeminiQuestionGenerator>((serviceProvider, client) =>
        {
            var gemini = serviceProvider.GetRequiredService<IOptions<GeminiOptions>>().Value;
            client.BaseAddress = new Uri(gemini.BaseUrl.EndsWith('/') ? gemini.BaseUrl : gemini.BaseUrl + "/");
            client.Timeout = TimeSpan.FromSeconds(gemini.TimeoutSeconds + 5);
        });
        services.AddScoped<Application.Internal.OutboundServices.ExternalIamService>();
        services.AddScoped<IVocationalTestDraftCommandService, VocationalTestDraftCommandService>();
        services.AddTransient<IVocationalTestDraftGenerator>(serviceProvider =>
            new GeminiTestDraftGenerator((GeminiQuestionGenerator)serviceProvider.GetRequiredService<IQuestionGenerator>()));
        return services;
    }
}
