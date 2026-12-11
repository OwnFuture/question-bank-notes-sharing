using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Infrastructure.Persistence;
using QuestionBank.Api.Infrastructure.Storage;

namespace QuestionBank.Api.Features.Downloads;

public sealed record DownloadFileResult(
    Stream Content,
    string ContentType,
    string FileName);

public sealed class DownloadService(
    AppDbContext db,
    IFileStorage fileStorage,
    IClock clock)
{
    private readonly AppDbContext _db = db;
    private readonly IFileStorage _fileStorage = fileStorage;
    private readonly IClock _clock = clock;

    public async Task<DownloadFileResult> DownloadAsync(
        Guid resourceId,
        Guid userId,
        CancellationToken ct = default)
    {
        // শুধু Approved এবং non-deleted resource download করা যাবে।
        var resource = await _db.Resources
            .AsNoTracking()
            .FirstOrDefaultAsync(
                r => r.Id == resourceId
                     && r.Status == ResourceStatus.Approved
                     && !r.IsDeleted,
                ct);

        if (resource is null)
            throw new NotFoundException("Resource was not found.");

        var fullPath = _fileStorage.GetFullPath(resource.StoredPath);

        if (!File.Exists(fullPath))
            throw new NotFoundException("The requested file was not found.");

        // File আগে open করা হচ্ছে, যাতে file missing হলে download log না তৈরি হয়।
        var stream = new FileStream(
            fullPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 64 * 1024,
            useAsync: true);

        try
        {
            // BR-08: একই user, একই resource, একই UTC date-এ একবারই count হবে।
            var today = DateOnly.FromDateTime(_clock.UtcNow);

            var alreadyDownloaded = await _db.DownloadLogs
                .AnyAsync(
                    d => d.UserId == userId
                         && d.ResourceId == resourceId
                         && d.Date == today,
                    ct);

            if (!alreadyDownloaded)
            {
                _db.DownloadLogs.Add(new DownloadLog
                {
                    UserId = userId,
                    ResourceId = resourceId,
                    Date = today
                });

                await _db.SaveChangesAsync(ct);
            }

            return new DownloadFileResult(
                stream,
                resource.ContentType,
                resource.OriginalName);
        }
        catch
        {
            await stream.DisposeAsync();
            throw;
        }
    }
}
