using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Common.Paging;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Features.Resources;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Follows;

/// <summary>
/// FOL-01: Course follow/unfollow এবং followed-course resource feed.
/// </summary>
public sealed class FollowService(
    AppDbContext db,
    IClock clock)
{
    private readonly AppDbContext _db = db;
    private readonly IClock _clock = clock;

    /// <summary>
    /// FOL-01: Student একটি course follow করবে।
    /// একই course আগে থেকেই follow করা থাকলে duplicate তৈরি হবে না।
    /// </summary>
    public async Task FollowAsync(
        Guid courseId,
        Guid userId,
        CancellationToken ct = default)
    {
        var courseExists = await _db.Courses
            .AnyAsync(c => c.Id == courseId, ct);

        if (!courseExists)
            throw new NotFoundException("Course was not found.");

        var alreadyFollowing = await _db.CourseFollows
            .AnyAsync(
                f => f.UserId == userId
                     && f.CourseId == courseId,
                ct);

        if (alreadyFollowing)
            return;

        _db.CourseFollows.Add(new CourseFollow
        {
            UserId = userId,
            CourseId = courseId,
            CreatedAt = _clock.UtcNow
        });

        await _db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// FOL-01: Student একটি course unfollow করবে।
    /// Follow record না থাকলে operation কোনো পরিবর্তন করবে না।
    /// </summary>
    public async Task UnfollowAsync(
        Guid courseId,
        Guid userId,
        CancellationToken ct = default)
    {
        var follow = await _db.CourseFollows
            .FirstOrDefaultAsync(
                f => f.UserId == userId
                     && f.CourseId == courseId,
                ct);

        if (follow is null)
            return;

        _db.CourseFollows.Remove(follow);

        await _db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// FOL-01: বর্তমান Student-এর followed courses।
    /// </summary>
    public async Task<IReadOnlyList<FollowedCourseDto>> GetFollowedAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        return await _db.CourseFollows
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new FollowedCourseDto(
                f.CourseId,
                f.Course.Code,
                f.Course.Title,
                f.CreatedAt))
            .ToListAsync(ct);
    }

    /// <summary>
    /// FOL-01: Follow করা courses-এর newest approved resources।
    /// Deleted এবং non-approved resources বাদ দেওয়া হবে।
    /// </summary>
    public async Task<PagedResult<ResourceListItemDto>> GetFeedAsync(
        Guid userId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var paging = Paging.Normalize(page, pageSize);

        page = paging.Page;
        pageSize = paging.PageSize;

        var followedCourseIds = _db.CourseFollows
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .Select(f => f.CourseId);

        var query = _db.Resources
            .AsNoTracking()
            .Where(r =>
                followedCourseIds.Contains(r.CourseId)
                && r.Status == ResourceStatus.Approved
                && !r.IsDeleted);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ResourceListItemDto(
                r.Id,
                r.CourseId,
                r.Course.Code,
                r.Course.Title,
                r.Type,
                r.ExamType,
                r.Year,
                r.Title,
                r.Votes.Count(),
                r.DownloadLogs.Count(),
                r.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<ResourceListItemDto>(
            items,
            page,
            pageSize,
            total);
    }
}

/// <summary>
/// একজন Student-এর followed course-এর সংক্ষিপ্ত তথ্য।
/// </summary>
public sealed record FollowedCourseDto(
    Guid CourseId,
    string CourseCode,
    string CourseTitle,
    DateTime FollowedAt);
