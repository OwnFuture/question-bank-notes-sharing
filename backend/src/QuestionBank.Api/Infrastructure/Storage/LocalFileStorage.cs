using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using QuestionBank.Api.Common.Time;

namespace QuestionBank.Api.Infrastructure.Storage;

/// <summary>Stores files on disk under the storage root (outside wwwroot, BR-02). Already registered in Program.cs.</summary>
public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _root;
    private readonly IClock _clock;

    public LocalFileStorage(IOptions<StorageOptions> options, IWebHostEnvironment env, IClock clock)
    {
        var configured = options.Value.RootPath;
        _root = Path.GetFullPath(Path.IsPathRooted(configured) ? configured : Path.Combine(env.ContentRootPath, configured));
        Directory.CreateDirectory(_root);
        _clock = clock;
    }

    public async Task<StoredFile> SaveAsync(Stream content, string extension, CancellationToken ct)
    {
        // extension শুধু অনুমোদিত তালিকা থেকে আসতে হবে (নিরাপত্তার দ্বিতীয় প্রহরী)
        var ext = extension.StartsWith('.') ? extension.ToLowerInvariant() : "." + extension.ToLowerInvariant();
        if (!FileSignature.AllowedExtensions.Contains(ext))
            throw new ArgumentException("অনুমোদিত নয় এমন ফাইলের ধরন।", nameof(extension));

        // BR-02: storage/{yyyy}/{MM}/{guid}{ext}, ব্যবহারকারীর দেওয়া নাম কখনো ডিস্কে যায় না
        var now = _clock.UtcNow;
        var relativePath = Path.Combine(now.ToString("yyyy"), now.ToString("MM"), $"{Guid.NewGuid()}{ext}");
        var fullPath = GetFullPath(relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        try
        {
            // লেখার সময়ই hash বের করি, ফাইল দুবার পড়তে হয় না (BR-06)
            using var sha = SHA256.Create();
            long size = 0;
            var buffer = new byte[81920];

            await using (var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            {
                int read;
                while ((read = await content.ReadAsync(buffer, ct)) > 0)
                {
                    sha.TransformBlock(buffer, 0, read, null, 0);
                    await output.WriteAsync(buffer.AsMemory(0, read), ct);
                    size += read;
                }
                sha.TransformFinalBlock([], 0, 0);
            }

            var hash = Convert.ToHexString(sha.Hash!).ToLowerInvariant();
            // relative path-এ সবসময় '/' রাখি, যাতে DB-তে একই রূপ থাকে
            return new StoredFile(relativePath.Replace('\\', '/'), size, hash);
        }
        catch
        {
            // মাঝপথে ব্যর্থ হলে আধা-লেখা ফাইল ডিস্কে ফেলে রাখি না
            if (File.Exists(fullPath)) File.Delete(fullPath);
            throw;
        }
    }

    public string GetFullPath(string relativePath)
    {
        var full = Path.GetFullPath(Path.Combine(_root, relativePath));
        var rootWithSeparator = _root.EndsWith(Path.DirectorySeparatorChar) ? _root : _root + Path.DirectorySeparatorChar;

        // "../../x" ধরনের পথ দিয়ে root-এর বাইরে যাওয়া আটকাই
        if (!full.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("ফাইলের পথ storage root-এর বাইরে যেতে পারে না।");

        return full;
    }

    public Task DeleteAsync(string relativePath, CancellationToken ct)
    {
        var fullPath = GetFullPath(relativePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }
}
