namespace QuestionBank.Api.Infrastructure.Storage;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>Relative paths are resolved against the API's content root — never inside wwwroot (BR-02).</summary>
    public string RootPath { get; set; } = "storage";
    public int MaxFileSizeMb { get; set; } = 20;

    public long MaxFileSizeBytes => MaxFileSizeMb * 1024L * 1024L;
}
