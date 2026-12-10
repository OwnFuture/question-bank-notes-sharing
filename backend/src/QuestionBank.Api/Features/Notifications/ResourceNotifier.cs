using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Notifications;

/// <summary>
/// BR-10: approved → the course's followers (not the uploader) and the uploader; rejected → the uploader with the reason.
/// Called by the moderation service in the same request. Use a dedup key so a retry never duplicates.
/// </summary>
public sealed class ResourceNotifier(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    /// <summary>
    /// Approved হলে: কোর্সের সব follower (আপলোডকারী ছাড়া) ও আপলোডকারী notification পায়।
    /// এখানে SaveChanges হয় না, caller (ModerationService) নিজে save করবে।
    /// </summary>
    public async Task NotifyApprovedAsync(Resource resource, string courseCode, CancellationToken ct = default)
    {
        var followerIds = await _db.CourseFollows
            .AsNoTracking()
            .Where(f => f.CourseId == resource.CourseId && f.UserId != resource.UploaderId)
            .Select(f => f.UserId)
            .ToListAsync(ct);

        var recipients = followerIds
            .Select(userId => (
                UserId: userId,
                Title: $"{courseCode}: নতুন কনটেন্ট",
                Body: $"\"{resource.Title}\" প্রকাশিত হয়েছে।",
                Kind: "approved-follower"))
            .ToList();

        // আপলোডকারী অনুমোদনের notification পায়
        recipients.Add((
            resource.UploaderId,
            "আপনার আপলোড অনুমোদিত হয়েছে",
            $"\"{resource.Title}\" এখন সবার জন্য দৃশ্যমান।",
            "approved-uploader"));

        await AddAsync(resource, recipients, ct);
    }

    /// <summary>Rejected হলে: শুধু আপলোডকারী কারণসহ notification পায়।</summary>
    public async Task NotifyRejectedAsync(Resource resource, string reason, CancellationToken ct = default)
    {
        await AddAsync(resource, new List<(Guid, string, string, string)>
        {
            (resource.UploaderId,
             "আপনার আপলোড বাতিল হয়েছে",
             $"\"{resource.Title}\" বাতিল হয়েছে। কারণ: {reason}",
             "rejected")
        }, ct);
    }

    // DedupKey: "{ধরন}:{resourceId}:{userId}"। একই কাজ আবার চেষ্টা করলে আগের key মেলে, নতুন সারি হয় না।
    private async Task AddAsync(
        Resource resource,
        List<(Guid UserId, string Title, string Body, string Kind)> recipients,
        CancellationToken ct)
    {
        var keys = recipients
            .Select(r => $"{r.Kind}:{resource.Id}:{r.UserId}")
            .ToList();

        var existing = await _db.Notifications
            .AsNoTracking()
            .Where(n => keys.Contains(n.DedupKey))
            .Select(n => n.DedupKey)
            .ToListAsync(ct);

        var existingSet = existing.ToHashSet();

        foreach (var r in recipients)
        {
            var key = $"{r.Kind}:{resource.Id}:{r.UserId}";
            if (existingSet.Contains(key))
                continue;

            _db.Notifications.Add(new Notification
            {
                UserId = r.UserId,
                Title = Truncate(r.Title, 200),
                Body = Truncate(r.Body, 1000),
                ResourceId = resource.Id,
                IsRead = false,
                DedupKey = key
            });
        }
    }

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];
}
