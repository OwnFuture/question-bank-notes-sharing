using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Notifications;

[ApiController]
[Route("api/v1/notifications")]
[Authorize]
public sealed class NotificationsController(NotificationService notifications) : ControllerBase
{
    private readonly NotificationService _notifications = notifications;

    // Endpoints to implement (SRS section 6):
    // TODO GET    (root) — NOTI-01: my latest notifications.
    // TODO PUT    {id:guid}/read
}
