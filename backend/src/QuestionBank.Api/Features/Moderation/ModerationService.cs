using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Moderation;

public sealed class ModerationService(AppDbContext db) : IModerationService
{
    private readonly AppDbContext _db = db;

    // TODO: business logic for this feature.
}
