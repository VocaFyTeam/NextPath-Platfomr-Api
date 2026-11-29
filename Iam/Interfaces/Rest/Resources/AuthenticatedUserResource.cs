namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <param name="ProfileId">studentId or psychologistId of the user.</param>
/// <param name="Token">JWT to send as "Authorization: Bearer {token}".</param>
public record AuthenticatedUserResource(
    Guid Id,
    string Email,
    string Role,
    Guid ProfileId,
    string Token,
    string FirstName = "",
    string LastName = "");
