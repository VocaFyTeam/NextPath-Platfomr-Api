namespace VocaFy.NextPath.Platform.CareerExploration.Interfaces.Rest.Resources;

public record CareerCompatibilityResource(int CareerId, Guid StudentId, int Compatibility, string Level);
