using Microsoft.AspNetCore.Identity;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Infrastructure.Storage;

namespace QuestionBank.Api.Infrastructure.Persistence.Seed;

/// <summary>
/// Development seed (SRS 8.4): 8 semesters, ~40 courses, 1 admin, 3 moderators, students,
/// and ~150 sample resources (small PDFs saved through IFileStorage). Called from Program.cs.
/// </summary>
public static class DbSeeder
{
    public const string DefaultPassword = "Pass@1234";

    public static Task SeedAsync(AppDbContext db, IPasswordHasher<User> hasher, IFileStorage storage, IClock clock,
        int studentCount, int resourceCount, CancellationToken ct = default)
    {
        // TODO: return early if data exists, then create the demo data.
        return Task.CompletedTask;
    }
}
