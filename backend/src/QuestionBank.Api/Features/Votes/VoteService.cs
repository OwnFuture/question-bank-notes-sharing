using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Votes;

public sealed class VoteService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    // TODO: business logic for this feature.
}
