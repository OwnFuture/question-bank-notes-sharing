using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Common.Paging;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Notifications;

public sealed class NotificationService(
    AppDbContext db,
    IMapper mapper)
{
    private readonly AppDbContext _db = db;
    private readonly IMapper _mapper = mapper;

    /// <summary>
    /// NOTI-01: বর্তমান user-এর notifications।
    /// সর্বশেষ notification আগে দেখানো হবে।
    /// </summary>
    public async Task<PagedResult<NotificationDto>> GetMyNotificationsAsync(
        Guid userId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var paging = Paging.Normalize(page, pageSize);

        page = paging.Page;
        pageSize = paging.PageSize;

        var query = _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<NotificationDto>(
                _mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return new PagedResult<NotificationDto>(
            items,
            page,
            pageSize,
            total);
    }

    /// <summary>
    /// NOTI-01: নিজের notification-কে read হিসেবে চিহ্নিত করা।
    /// </summary>
    public async Task MarkAsReadAsync(
        Guid notificationId,
        Guid userId,
        CancellationToken ct = default)
    {
        var notification = await _db.Notifications
            .FirstOrDefaultAsync(
                n => n.Id == notificationId
                     && n.UserId == userId,
                ct);

        if (notification is null)
            throw new NotFoundException("Notification was not found.");

        if (notification.IsRead)
            return;

        notification.IsRead = true;

        await _db.SaveChangesAsync(ct);
    }
}
