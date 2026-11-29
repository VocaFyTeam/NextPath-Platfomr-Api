namespace VocaFy.NextPath.Platform.Iam.Domain.Model.Queries;

/// <param name="OnlyAvailable">true: only psychologists accepting requests and with free slots.</param>
public record GetPsychologistProfilesQuery(bool OnlyAvailable = true);
