using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Downloads;

public sealed class DownloadService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    // TODO: business logic for this feature.
}
