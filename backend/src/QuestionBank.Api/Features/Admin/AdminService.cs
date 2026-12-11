using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Common.Paging;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Admin;

public sealed class AdminService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    /// <summary>
    /// Admin-এর জন্য user search এবং paginated result।
    /// </summary>
    public async Task<PagedResult<AdminUserDto>> SearchUsersAsync(
        string? query,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var usersQuery = _db.Set<User>()
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim().ToLower();

            usersQuery = usersQuery.Where(u =>
                u.Name.ToLower().Contains(term) ||
                u.Email.ToLower().Contains(term) ||
                u.RollNo.ToLower().Contains(term) ||
                u.Batch.ToLower().Contains(term));
        }

        var total = await usersQuery.CountAsync(ct);

        var users = await usersQuery
            .OrderBy(u => u.Name)
            .ThenBy(u => u.RollNo)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new AdminUserDto(
                u.Id,
                u.Name,
                u.Email,
                u.RollNo,
                u.Batch,
                u.Role))
            .ToListAsync(ct);

        return new PagedResult<AdminUserDto>(
            users,
            page,
            pageSize,
            total);
    }

    /// <summary>
    /// সব Moderator এবং তাদের assigned courses ফেরত দেয়।
    /// </summary>
    public async Task<IReadOnlyList<ModeratorDto>> GetModeratorsAsync(
        CancellationToken ct = default)
    {
        var moderators = await _db.Set<User>()
            .AsNoTracking()
            .Where(u => u.Role == UserRole.Moderator)
            .OrderBy(u => u.Name)
            .Select(u => new ModeratorDto(
                u.Id,
                u.Name,
                u.Email,
                u.RollNo,
                u.Batch,
                u.ModeratedCourses
                    .OrderBy(mc => mc.Course.Code)
                    .Select(mc => new ModeratorCourseDto(
                        mc.Course.Id,
                        mc.Course.Code,
                        mc.Course.Title))
                    .ToList()))
            .ToListAsync(ct);

        return moderators;
    }

    /// <summary>
    /// একটি Moderator-এর সম্পূর্ণ course assignment পরিবর্তন করে।
    /// Request-এর CourseIds-ই হবে তার নতুন assignment।
    /// </summary>
    public async Task<ModeratorDto> SetModeratorCoursesAsync(
        Guid userId,
        SetModeratorCoursesRequest request,
        CancellationToken ct = default)
    {
        var moderator = await _db.Set<User>()
            .Include(u => u.ModeratedCourses)
            .FirstOrDefaultAsync(
                u => u.Id == userId,
                ct);

        if (moderator is null)
        {
            throw new NotFoundException("Moderator was not found.");
        }

        if (moderator.Role != UserRole.Moderator)
        {
            throw new BadRequestException(
                "The selected user is not a Moderator.");
        }

        var requestedCourseIds = request.CourseIds
            .Distinct()
            .ToList();

        if (requestedCourseIds.Count != request.CourseIds.Count)
        {
            throw new BadRequestException(
                "Duplicate course IDs are not allowed.");
        }

        var existingCourseIds = await _db.Set<Course>()
            .Where(c => requestedCourseIds.Contains(c.Id))
            .Select(c => c.Id)
            .ToListAsync(ct);

        if (existingCourseIds.Count != requestedCourseIds.Count)
        {
            throw new BadRequestException(
                "One or more selected courses do not exist.");
        }

        _db.Set<ModeratorCourse>().RemoveRange(
            moderator.ModeratedCourses);

        foreach (var courseId in requestedCourseIds)
        {
            moderator.ModeratedCourses.Add(new ModeratorCourse
            {
                UserId = moderator.Id,
                CourseId = courseId
            });
        }

        await _db.SaveChangesAsync(ct);

        var assignedCourses = await _db.Set<Course>()
            .AsNoTracking()
            .Where(c => requestedCourseIds.Contains(c.Id))
            .OrderBy(c => c.Code)
            .Select(c => new ModeratorCourseDto(
                c.Id,
                c.Code,
                c.Title))
            .ToListAsync(ct);

        return new ModeratorDto(
            moderator.Id,
            moderator.Name,
            moderator.Email,
            moderator.RollNo,
            moderator.Batch,
            assignedCourses);
    }
}
