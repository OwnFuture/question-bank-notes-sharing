using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Common.Paging;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Features.Resources;
using QuestionBank.Api.Infrastructure.Caching;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Votes;

public sealed class VoteService(
    AppDbContext db,
    ICacheService cache,
    IClock clock)
{
    private readonly AppDbContext _db = db;
    private readonly ICacheService _cache = cache;
    private readonly IClock _clock = clock;

    /// <summary>
    /// VOTE-01, BR-07: একজন Student-এর upvote toggle।
    /// নিজের upload অথবা non-approved resource-এ vote দেওয়া যাবে না।
    /// </summary>
    public async Task<VoteToggleResultDto> ToggleVoteAsync(
        Guid resourceId,
        Guid userId,
        CancellationToken ct = default)
    {
        var resource = await _db.Resources
            .FirstOrDefaultAsync(
                r => r.Id == resourceId
                     && r.Status == ResourceStatus.Approved
                     && !r.IsDeleted,
                ct);

        if (resource is null)
            throw new NotFoundException("Approved resource was not found.");

        if (resource.UploaderId == userId)
            throw new ForbiddenException("You cannot upvote your own resource.");

        var existingVote = await _db.Votes
            .FirstOrDefaultAsync(
                v => v.UserId == userId
                     && v.ResourceId == resourceId,
                ct);

        bool hasUpvoted;

        if (existingVote is not null)
        {
            _db.Votes.Remove(existingVote);
            hasUpvoted = false;
        }
        else
        {
            _db.Votes.Add(new Domain.Entities.Vote
            {
                UserId = userId,
                ResourceId = resourceId,
                CreatedAt = _clock.UtcNow
            });

            hasUpvoted = true;
        }

        await _db.SaveChangesAsync(ct);

        var upvoteCount = await _db.Votes
            .CountAsync(v => v.ResourceId == resourceId, ct);

        // সব page-এর popular cache একই base key ব্যবহার করে।
        await _cache.RemoveAsync(
            CacheKeys.Popular(resource.CourseId),
            ct);

        return new VoteToggleResultDto(
            hasUpvoted,
            upvoteCount);
    }

    /// <summary>
    /// VOTE-02, BR-09: একটি course-এর popular resources।
    /// Score = Upvotes × 3 + last 30 days downloads.
    /// Redis cache: 15 minutes.
    /// </summary>
    public async Task<PagedResult<PopularResourceDto>> GetPopularAsync(
        Guid courseId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var paging = Paging.Normalize(page, pageSize);

        page = paging.Page;
        pageSize = paging.PageSize;

        var courseExists = await _db.Courses
            .AnyAsync(c => c.Id == courseId, ct);

        if (!courseExists)
            throw new NotFoundException("Course was not found.");

        // পুরো course-এর popular list একটি cache entry-তে রাখা হচ্ছে।
        var allItems = await _cache.GetOrCreateAsync(
            CacheKeys.Popular(courseId),
            CacheKeys.PopularTtl,
            async () =>
            {
                var today = DateOnly.FromDateTime(_clock.UtcNow);
                var last30Days = today.AddDays(-29);

                var rows = await _db.Resources
                    .AsNoTracking()
                    .Where(r =>
                        r.CourseId == courseId
                        && r.Status == ResourceStatus.Approved
                        && !r.IsDeleted)
                    .Select(r => new
                    {
                        r.Id,
                        r.CourseId,
                        CourseCode = r.Course.Code,
                        CourseTitle = r.Course.Title,
                        r.Type,
                        r.ExamType,
                        r.Year,
                        r.Title,
                        r.CreatedAt,
                        Upvotes = r.Votes.Count(),
                        TotalDownloads = r.DownloadLogs.Count(),
                        RecentDownloads = r.DownloadLogs.Count(
                            d => d.Date >= last30Days
                                 && d.Date <= today)
                    })
                    .OrderByDescending(x =>
                        (x.Upvotes * 3) + x.RecentDownloads)
                    .ThenByDescending(x => x.CreatedAt)
                    .ToListAsync(ct);

                var items = rows
                    .Select(x =>
                    {
                        var resourceDto = new ResourceListItemDto(
                            x.Id,
                            x.CourseId,
                            x.CourseCode,
                            x.CourseTitle,
                            x.Type,
                            x.ExamType,
                            x.Year,
                            x.Title,
                            x.Upvotes,
                            x.TotalDownloads,
                            x.CreatedAt);

                        var score = PopularityCalculator.Calculate(
                            x.Upvotes,
                            x.RecentDownloads);

                        return new PopularResourceDto(
                            resourceDto,
                            score);
                    })
                    .ToList();

                return items;
            },
            ct);

        // Cache থেকে পাওয়া সম্পূর্ণ list-এর ওপর pagination।
        var total = allItems.Count;

        var pagedItems = allItems
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<PopularResourceDto>(
            pagedItems,
            page,
            pageSize,
            total);
    }
}
