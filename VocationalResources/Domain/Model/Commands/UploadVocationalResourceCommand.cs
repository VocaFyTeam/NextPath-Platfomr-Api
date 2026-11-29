namespace VocaFy.NextPath.Platform.VocationalResources.Domain.Model.Commands;

public record UploadVocationalResourceCommand(Guid RequesterUserId, string Title, string Category,
    string? Description, string? CoverUrl, string FileName, byte[] Content);
