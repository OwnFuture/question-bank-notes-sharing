using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Common.Paging;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Features.Notifications;
using QuestionBank.Api.Infrastructure.Caching;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Moderation;

public sealed class ModerationService(
    AppDbContext db,
    ResourceNotifier notifier,
    ICacheService cache,
    IClock clock) : IModerationService
{
    private readonly AppDbContext _db = db;
    private readonly ResourceNotifier _notifier = notifier;
    private readonly ICacheService _cache = cache;
    private readonly IClock _clock = clock;

    // ---------- MOD-01: Pending queue, পুরনোটা আগে ----------

    public async Task<PagedResult<QueueItemDto>> GetQueueAsync(
        Guid reviewerId, bool isAdmin, int page, int pageSize, CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);

        // নিজের আপলোড queue-তে দেখানো হয় না, কারণ নিজে approve করা যায় না (BR-05)
        var query = _db.Resources
            .AsNoTracking()
            .Where(r => r.Status == ResourceStatus.Pending && !r.IsDeleted && r.UploaderId != reviewerId);

        // Moderator শুধু নিজের দায়িত্বের কোর্স দেখে; Admin সব দেখে
        if (!isAdmin)
        {
            query = query.Where(r => _db.ModeratorCourses
                .Any(m => m.UserId == reviewerId && m.CourseId == r.CourseId));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new QueueItemDto(
                r.Id, r.CourseId, r.Course.Code, r.Course.Title,
                r.Type, r.ExamType, r.Year, r.Title, r.Description,
                r.OriginalName, r.ContentType, r.SizeBytes,
                r.Uploader.Name, r.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<QueueItemDto>(items, page, pageSize, total);
    }

    // ---------- MOD-02: অনুমোদন ----------

    public async Task<ReviewResultDto> ApproveAsync(
        Guid resourceId, Guid reviewerId, bool isAdmin, CancellationToken ct = default)
    {
        var resource = await LoadForReviewAsync(resourceId, reviewerId, isAdmin, ct);

        // একই কাজ আবার চেষ্টা করলে কিছু বদলায় না, notification-ও দুবার হয় না
        if (resource.Status == ResourceStatus.Approved)
            return ToResult(resource);

        EnsurePending(resource);

        resource.Status = ResourceStatus.Approved;
        resource.RejectReason = null;
        resource.ReviewedBy = reviewerId;
        resource.ReviewedAt = _clock.UtcNow;

        // BR-10: একই request-এ notification, একই SaveChanges-এ
        await _notifier.NotifyApprovedAsync(resource, resource.Course.Code, ct);
        await _db.SaveChangesAsync(ct);

        // SRS ৮.২: অনুমোদন পেলে popular cache মুছে ফেলা
        await _cache.RemoveAsync(CacheKeys.Popular(resource.CourseId), ct);

        return ToResult(resource);
    }

    // ---------- MOD-02: কারণসহ বাতিল ----------

    public async Task<ReviewResultDto> RejectAsync(
        Guid resourceId, string reason, Guid reviewerId, bool isAdmin, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new BadRequestException("বাতিলের কারণ লেখা বাধ্যতামূলক।");

        var resource = await LoadForReviewAsync(resourceId, reviewerId, isAdmin, ct);

        if (resource.Status == ResourceStatus.Rejected)
            return ToResult(resource);

        EnsurePending(resource);

        resource.Status = ResourceStatus.Rejected;
        resource.RejectReason = reason.Trim();
        resource.ReviewedBy = reviewerId;
        resource.ReviewedAt = _clock.UtcNow;

        await _notifier.NotifyRejectedAsync(resource, resource.RejectReason, ct);
        await _db.SaveChangesAsync(ct);

        return ToResult(resource);
    }

    // ---------- MOD-03: তথ্য সংশোধন ----------

    public async Task<ReviewResultDto> UpdateAsync(
        Guid resourceId, UpdateResourceRequest request, Guid reviewerId, bool isAdmin, CancellationToken ct = default)
    {
        var resource = await _db.Resources.Include(r => r.Course)
            .FirstOrDefaultAsync(r => r.Id == resourceId && !r.IsDeleted, ct)
            ?? throw new NotFoundException("কনটেন্টটি পাওয়া যায়নি।");

        // নিজের দায়িত্বের কোর্স কিনা (নিজের আপলোড সংশোধনে বাধা নেই, শুধু অবস্থা বদলানোয় আছে)
        await EnsureCanModerateCourseAsync(resource.CourseId, reviewerId, isAdmin, ct);

        resource.Type = request.Type;
        // পরীক্ষার ধরন শুধু Question-এ থাকে (BR-03)
        resource.ExamType = request.Type == ResourceType.Question ? request.ExamType : null;
        resource.Year = request.Year;
        resource.Title = request.Title.Trim();
        resource.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        await _db.SaveChangesAsync(ct);

        // জনপ্রিয় তালিকায় শিরোনাম বদলায়, তাই cache মুছি
        if (resource.Status == ResourceStatus.Approved)
            await _cache.RemoveAsync(CacheKeys.Popular(resource.CourseId), ct);

        return ToResult(resource);
    }

    // ---------- helper ----------

    private async Task<Resource> LoadForReviewAsync(Guid resourceId, Guid reviewerId, bool isAdmin, CancellationToken ct)
    {
        var resource = await _db.Resources.Include(r => r.Course)
            .FirstOrDefaultAsync(r => r.Id == resourceId && !r.IsDeleted, ct)
            ?? throw new NotFoundException("কনটেন্টটি পাওয়া যায়নি।");

        // BR-05: শুধু নিজের দায়িত্বের কোর্স (AC-5: অন্য কোর্সের Moderator -> 403)
        await EnsureCanModerateCourseAsync(resource.CourseId, reviewerId, isAdmin, ct);

        // BR-05: নিজের আপলোড নিজে অনুমোদন বা বাতিল করা যায় না
        if (resource.UploaderId == reviewerId)
            throw new ForbiddenException("নিজের আপলোড নিজে যাচাই করা যাবে না।");

        return resource;
    }

    private async Task EnsureCanModerateCourseAsync(Guid courseId, Guid reviewerId, bool isAdmin, CancellationToken ct)
    {
        if (isAdmin)
            return;

        var assigned = await _db.ModeratorCourses
            .AnyAsync(m => m.UserId == reviewerId && m.CourseId == courseId, ct);

        if (!assigned)
            throw new ForbiddenException("এই কোর্স যাচাইয়ের দায়িত্ব আপনার নয়।");
    }

    private static void EnsurePending(Resource resource)
    {
        if (resource.Status != ResourceStatus.Pending)
            throw new ConflictException("কনটেন্টটি আগেই যাচাই করা হয়েছে।");
    }

    private static ReviewResultDto ToResult(Resource r) =>
        new(r.Id, r.Status, r.RejectReason, r.ReviewedAt);
}
