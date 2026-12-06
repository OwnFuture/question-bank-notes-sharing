using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Notifications;

/// <summary>
/// BR-10: approved → the course's followers (not the uploader) and the uploader; rejected → the uploader with the reason.
/// Called by the moderation service in the same request. Use a dedup key so a retry never duplicates.
/// </summary>
public sealed class ResourceNotifier(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    // TODO
}
