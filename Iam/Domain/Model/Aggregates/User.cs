using System.Text.Json.Serialization;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Events;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;

public class User : AggregateRoot
{
    public const int MaxNameLength = 100;

    public User()
    {
        Email = string.Empty;
        PasswordHash = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
    }

    public User(string emailAddress, string hashedPassword, EUserRole userRole, string? firstName = null,
        string? lastName = null) : this()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(emailAddress);
        ArgumentException.ThrowIfNullOrWhiteSpace(hashedPassword);

        Id = UserId.New();
        Email = NormalizeEmail(emailAddress);
        PasswordHash = hashedPassword;
        Role = userRole;
        IsSessionActive = false;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdateName(firstName, lastName);

        AddDomainEvent(new UserRegisteredEvent(Id, Email, Role));
    }

    public UserId Id { get; private set; }
    public string Email { get; private set; }

    [JsonIgnore] public string PasswordHash { get; private set; }

    /// <summary>Display name shown to the other party (e.g. in the psychologist directory). Optional.</summary>
    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public EUserRole Role { get; private set; }
    public bool IsSessionActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public bool IsStudent() => Role == EUserRole.Student;
    public bool IsPsychologist() => Role == EUserRole.Psychologist;

    public void StartSession() => IsSessionActive = true;

    public void EndSession() => IsSessionActive = false;

    public void ChangePassword(string hashedPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hashedPassword);
        PasswordHash = hashedPassword;
        EndSession();
    }

    public User UpdateName(string? firstName, string? lastName)
    {
        FirstName = NormalizeName(firstName);
        LastName = NormalizeName(lastName);
        return this;
    }

    private static string NormalizeName(string? name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        return trimmed.Length > MaxNameLength ? trimmed[..MaxNameLength] : trimmed;
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
