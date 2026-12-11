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

        var cacheKey =
            $"{CacheKeys.Popular(courseId)}:{page}:{pageSize}";

        return await _cache.GetOrCreateAsync(
            cacheKey,
            CacheKeys.PopularTtl,
            async () =>
            {
                var courseExists = await _db.Courses
                    .AnyAsync(c => c.Id == courseId, ct);

                if (!courseExists)
                    throw new NotFoundException("Course was not found.");

                var today = DateOnly.FromDateTime(_clock.UtcNow);
                var last30Days = today.AddDays(-29);

                var baseQuery = _db.Resources
                    .AsNoTracking()
                    .Where(r =>
                        r.CourseId == courseId
                        && r.Status == ResourceStatus.Approved
                        && !r.IsDeleted);

                var total = await baseQuery.CountAsync(ct);

                var rows = await baseQuery
                    .Select(r => new
                    {
                        Resource = r,
                        Upvotes = r.Votes.Count(),
                        Downloads = r.DownloadLogs.Count(
                            d => d.Date >= last30Days && d.Date <= today)
                    })
                    .OrderByDescending(x =>
                        (x.Upvotes * 3) + x.Downloads)
                    .ThenByDescending(x => x.Resource.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(ct);

                var items = rows
                    .Select(x =>
                    {
                        var resource = x.Resource;

                        var resourceDto = new ResourceListItemDto(
                            resource.Id,
                            resource.CourseId,
                            resource.Course.Code,
                            resource.Course.Title,
                            resource.Type,
                            resource.ExamType,
                            resource.Year,
                            resource.Title,
                            x.Upvotes,
                            x.Downloads,
                            resource.CreatedAt);

                        var score = PopularityCalculator.Calculate(
                            x.Upvotes,
                            x.Downloads);

                        return new PopularResourceDto(
                            resourceDto,
                            score);
                    })
                    .ToList();

                return new PagedResult<PopularResourceDto>(
                    items,
                    page,
                    pageSize,
                    total);
            },
            ct);
    }
}
