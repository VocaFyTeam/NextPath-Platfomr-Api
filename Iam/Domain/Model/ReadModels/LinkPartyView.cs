namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;

/// <summary>Details of the student or psychologist in a request or assignment.</summary>
public record LinkPartyView(
    Guid ProfileId,
    Guid UserId,
    string FirstName,
    string LastName,
    string Email,
    string Detail1,
    string Detail2)
{
    public string FullName => $"{FirstName} {LastName}".Trim();
}