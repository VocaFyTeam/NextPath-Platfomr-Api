namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>Student side of a request or assignment (what the psychologist needs to evaluate it).</summary>
public record LinkedStudentResource(
    Guid Id,
    Guid UserId,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string SchoolOrUniversity,
    string CurrentCycle);

/// <summary>Psychologist side of a request or assignment.</summary>
public record LinkedPsychologistResource(
    Guid Id,
    Guid UserId,
    string FirstName,
    string LastName,
    string FullName,
    string Specialty,
    string AvailabilityNote);
