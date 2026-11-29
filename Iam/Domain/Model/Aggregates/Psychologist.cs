using System.Security.Cryptography;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;

public class Psychologist : AggregateRoot
{
    private const string LinkingCodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /// <summary>Capacity a new psychologist starts with (first version: the psychologist can change it).</summary>
    public const int DefaultMaxStudents = 10;

    public const int MinMaxStudents = 1;
    public const int MaxMaxStudents = 50;
    public const int MaxDescriptionLength = 1000;
    public const int MaxAvailabilityNoteLength = 255;

    public Psychologist()
    {
        ProfessionalLicense = string.Empty;
        Specialty = string.Empty;
        UniqueLinkingCode = string.Empty;
        Description = string.Empty;
        AvailabilityNote = string.Empty;
        MaxStudents = DefaultMaxStudents;
        IsAcceptingRequests = true;
    }

    public Psychologist(UserId ownerUserId, string license, string specialtyName, string linkingCode) : this()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(linkingCode);
        Id = PsychologistId.New();
        UserId = ownerUserId;
        UniqueLinkingCode = NormalizeLinkingCode(linkingCode)!;
        UpdateProfile(license, specialtyName);
    }

    public PsychologistId Id { get; private set; }
    public UserId UserId { get; private set; }
    public string ProfessionalLicense { get; private set; }
    public string Specialty { get; private set; }

    public string UniqueLinkingCode { get; private set; }

    /// <summary>Short presentation shown to students in the "Buscar psicólogo" directory.</summary>
    public string Description { get; private set; }

    /// <summary>Published availability, free text (e.g. "Lunes a viernes, 3 a 6 p. m.").</summary>
    public string AvailabilityNote { get; private set; }

    /// <summary>Maximum number of students with an active assignment at the same time.</summary>
    public int MaxStudents { get; private set; }

    /// <summary>When false the psychologist is paused: no new requests, even with free slots.</summary>
    public bool IsAcceptingRequests { get; private set; }

    public int LinkVersion { get; private set; }

    public Psychologist UpdateProfile(string professionalLicense, string specialty)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(professionalLicense);
        ArgumentException.ThrowIfNullOrWhiteSpace(specialty);
        ProfessionalLicense = professionalLicense.Trim();
        Specialty = specialty.Trim();
        return this;
    }

    /// <summary>Updates the public presentation. A null value keeps the current one.</summary>
    public Psychologist UpdatePresentation(string? description, string? availabilityNote)
    {
        if (description is not null)
        {
            var trimmed = description.Trim();
            if (trimmed.Length > MaxDescriptionLength)
                throw new ArgumentException($"The description cannot exceed {MaxDescriptionLength} characters.");
            Description = trimmed;
        }

        if (availabilityNote is not null)
        {
            var trimmed = availabilityNote.Trim();
            if (trimmed.Length > MaxAvailabilityNoteLength)
                throw new ArgumentException(
                    $"The availability note cannot exceed {MaxAvailabilityNoteLength} characters.");
            AvailabilityNote = trimmed;
        }

        return this;
    }

    public static bool IsValidMaxStudents(int maxStudents) =>
        maxStudents is >= MinMaxStudents and <= MaxMaxStudents;

    /// <summary>Changes the capacity. The caller checks it is not lower than the current active students.</summary>
    public Psychologist ChangeCapacity(int maxStudents)
    {
        if (!IsValidMaxStudents(maxStudents))
            throw new ArgumentOutOfRangeException(nameof(maxStudents),
                $"The capacity must be between {MinMaxStudents} and {MaxMaxStudents}.");
        MaxStudents = maxStudents;
        return this;
    }

    public Psychologist PauseRequests()
    {
        IsAcceptingRequests = false;
        return this;
    }

    public Psychologist ResumeRequests()
    {
        IsAcceptingRequests = true;
        return this;
    }

    public bool HasFreeSlots(int activeStudents) => activeStudents < MaxStudents;

    /// <summary>Available for new requests: not paused and below capacity.</summary>
    public bool IsAvailableForRequests(int activeStudents) => IsAcceptingRequests && HasFreeSlots(activeStudents);

    public void RegisterLinkChange() => LinkVersion++;

    public static string GenerateLinkingCode() =>
        "PSY-" + RandomNumberGenerator.GetString(LinkingCodeAlphabet, 6);

    public static string? NormalizeLinkingCode(string? code) =>
        string.IsNullOrWhiteSpace(code) ? null : code.Trim().ToUpperInvariant();
}