using Microsoft.AspNetCore.Http;

namespace VocaFy.NextPath.Platform.VocationalResources.Interfaces.Rest.Resources;

public class UploadVocationalResourceResource
{
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CoverUrl { get; set; }
    public IFormFile? File { get; set; }
}
