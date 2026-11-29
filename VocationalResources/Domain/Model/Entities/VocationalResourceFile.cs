using VocaFy.NextPath.Platform.VocationalResources.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.VocationalResources.Domain.Model.Entities;

public class VocationalResourceFile
{
    public const long MaxSizeBytes = 10 * 1024 * 1024;

    public static readonly IReadOnlyDictionary<string, string> AllowedContentTypes =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = "application/pdf",
            [".doc"] = "application/msword",
            [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            [".ppt"] = "application/vnd.ms-powerpoint",
            [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            [".xls"] = "application/vnd.ms-excel",
            [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            [".odt"] = "application/vnd.oasis.opendocument.text",
            [".txt"] = "text/plain",
            [".csv"] = "text/csv",
            [".png"] = "image/png",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".mp3"] = "audio/mpeg",
            [".mp4"] = "video/mp4"
        };

    protected VocationalResourceFile()
    {
        Content = [];
    }

    public VocationalResourceFile(VocationalResourceId resourceId, byte[] content) : this()
    {
        ResourceId = resourceId;
        Content = content;
    }

    public VocationalResourceId ResourceId { get; private set; }
    public byte[] Content { get; private set; }

    public static bool IsAllowed(string fileName, long sizeBytes) =>
        sizeBytes is > 0 and <= MaxSizeBytes && AllowedContentTypes.ContainsKey(Path.GetExtension(fileName));

    public static string ContentTypeOf(string fileName) =>
        AllowedContentTypes.GetValueOrDefault(Path.GetExtension(fileName), "application/octet-stream");
}
