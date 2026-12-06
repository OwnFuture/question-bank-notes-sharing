using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Auth;

public sealed class AuthService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    // TODO: business logic for this feature.
}
