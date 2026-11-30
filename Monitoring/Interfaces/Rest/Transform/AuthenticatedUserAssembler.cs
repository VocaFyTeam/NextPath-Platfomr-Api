using VocaFy.NextPath.Platform.Iam.Interfaces.Acl;
using VocaFy.NextPath.Platform.Shared.Interfaces.Rest.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace VocaFy.NextPath.Platform.Monitoring.Interfaces.Rest.Transform;

public static class AuthenticatedUserAssembler
{
    public static Guid? GetAuthenticatedUserId(HttpContext httpContext) =>
        httpContext.Items[AuthenticatedUserExtensions.UserIdKey] is Guid userId ? userId : null;

    public static async Task<Guid?> GetAuthenticatedPsychologistIdAsync(HttpContext httpContext)
    {
        if (GetAuthenticatedUserId(httpContext) is not { } userId) return null;

        var iamContextFacade = httpContext.RequestServices.GetRequiredService<IIamContextFacade>();
        var psychologistId = await iamContextFacade.FetchPsychologistIdByUserId(userId, httpContext.RequestAborted);
        return psychologistId == Guid.Empty ? null : psychologistId;
    }

    /// <summary>True only while the psychologist and the student have an ACTIVE link (accepted request).</summary>
    public static async Task<bool> IsLinkedToStudentAsync(HttpContext httpContext, Guid psychologistId,
        Guid studentId)
    {
        var iamContextFacade = httpContext.RequestServices.GetRequiredService<IIamContextFacade>();
        return await iamContextFacade.HasActiveAssignment(psychologistId, studentId, httpContext.RequestAborted);
    }
}
