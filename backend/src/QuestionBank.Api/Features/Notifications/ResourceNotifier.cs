using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Notifications;

public sealed class ResourceNotifier(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    // BR-10: Resource approved হলে uploader এবং course followers-দের notification
    public async Task NotifyApprovedAsync(
        Resource resource,
        string courseCode,
        CancellationToken ct = default)
    {
        // Uploader এবং course followers-এর UserId সংগ্রহ
        var recipientIds = await _db.CourseFollows
            .AsNoTracking()
            .Where(f => f.CourseId == resource.CourseId)
            .Select(f => f.UserId)
            .ToListAsync(ct);

        // Uploader-কে অবশ্যই notification পাঠাতে হবে
        recipientIds.Add(resource.UploaderId);

        // একই user একাধিকবার থাকলে duplicate বাদ
        var uniqueRecipientIds = recipientIds
            .Distinct()
            .ToList();

        var notifications = uniqueRecipientIds
            .Select(userId => new Notification
            {
                UserId = userId,
                Title = "Content approved",
                Body = $"Your course ({courseCode}) has a new approved resource: {resource.Title}.",
                ResourceId = resource.Id,
                IsRead = false,
                DedupKey = $"approved:{resource.Id}:{userId}"
            })
            .ToList();

        await AddNotificationsIfNotExistsAsync(notifications, ct);
    }

    // BR-10: Resource rejected হলে শুধু uploader-কে notification
    public async Task NotifyRejectedAsync(
        Resource resource,
        string reason,
        CancellationToken ct = default)
    {
        var notification = new Notification
        {
            UserId = resource.UploaderId,
            Title = "Content rejected",
            Body = $"Your resource '{resource.Title}' was rejected. Reason: {reason}",
            ResourceId = resource.Id,
            IsRead = false,
            DedupKey = $"rejected:{resource.Id}:{resource.UploaderId}"
        };

        await AddNotificationsIfNotExistsAsync(
            [notification],
            ct);
    }

    // একই DedupKey-এর notification আগে থাকলে নতুন করে তৈরি হবে না
    private async Task AddNotificationsIfNotExistsAsync(
        List<Notification> notifications,
        CancellationToken ct)
    {
        if (notifications.Count == 0)
            return;

        var dedupKeys = notifications
            .Select(n => n.DedupKey)
            .ToList();

        var existingKeys = await _db.Notifications
            .AsNoTracking()
            .Where(n => dedupKeys.Contains(n.DedupKey))
            .Select(n => n.DedupKey)
            .ToListAsync(ct);

        var existingKeySet = existingKeys.ToHashSet();

        var newNotifications = notifications
            .Where(n => !existingKeySet.Contains(n.DedupKey))
            .ToList();

        if (newNotifications.Count == 0)
            return;

        _db.Notifications.AddRange(newNotifications);
    }
}
