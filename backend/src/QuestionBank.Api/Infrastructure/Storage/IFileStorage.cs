namespace QuestionBank.Api.Infrastructure.Storage;

public sealed record StoredFile(string RelativePath, long SizeBytes, string Sha256);

public interface IFileStorage
{
    /// <summary>Saves under storage/{yyyy}/{MM}/{guid}{ext}. The user's file name is never used on disk.</summary>
    Task<StoredFile> SaveAsync(Stream content, string extension, CancellationToken ct);

    string GetFullPath(string relativePath);

    Task DeleteAsync(string relativePath, CancellationToken ct);
}
