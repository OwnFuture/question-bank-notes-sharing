namespace QuestionBank.Api.Features.Notifications;

/// <summary>
/// NOTI-01: একজন ব্যবহারকারীর notification response.
/// Password, DedupKey বা internal navigation property প্রকাশ করা হবে না।
/// </summary>
public sealed record NotificationDto(
    Guid Id,
    string Title,
    string Body,
    Guid? ResourceId,
    bool IsRead,
    DateTime CreatedAt);
