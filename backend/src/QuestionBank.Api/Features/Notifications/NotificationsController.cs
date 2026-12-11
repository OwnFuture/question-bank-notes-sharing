using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Notifications;

[ApiController]
[Route("api/v1/notifications")]
[Authorize]
public sealed class NotificationsController(
    NotificationService notifications) : ControllerBase
{
    private readonly NotificationService _notifications = notifications;

    /// <summary>
    /// NOTI-01: বর্তমান user-এর notification list।
    /// GET /api/v1/notifications?page=1&pageSize=20
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMyNotifications(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _notifications.GetMyNotificationsAsync(
            User.GetUserId(),
            page,
            pageSize,
            ct);

        return Ok(result);
    }

    /// <summary>
    /// NOTI-01: নিজের notification read হিসেবে mark করা।
    /// PUT /api/v1/notifications/{id}/read
    /// </summary>
    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(
        Guid id,
        CancellationToken ct)
    {
        await _notifications.MarkAsReadAsync(
            id,
            User.GetUserId(),
            ct);

        return NoContent();
    }
}
