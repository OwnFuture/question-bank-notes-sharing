using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Admin;

public sealed class AdminService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    // TODO: business logic for this feature.
}
