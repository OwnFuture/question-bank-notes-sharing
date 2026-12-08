using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Infrastructure.Caching;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Catalog;

public sealed class CatalogService(AppDbContext db, ICacheService cache)
{
    private readonly AppDbContext _db = db;
    private readonly ICacheService _cache = cache;

    // ---------- CAT-02: পুরো গাছ (Redis cache-aside, TTL ১ ঘণ্টা) ----------

    public Task<List<SemesterNodeDto>> GetCatalogAsync(CancellationToken ct = default) =>
        _cache.GetOrCreateAsync(CacheKeys.CatalogTree, CacheKeys.CatalogTtl, async () =>
        {
            var semesters = await _db.Semesters
                .AsNoTracking()
                .Include(s => s.Courses)
                .OrderBy(s => s.Number)
                .ToListAsync(ct);

            return semesters
                .Select(s => new SemesterNodeDto(
                    s.Id,
                    s.Number,
                    s.Name,
                    s.Courses
                        .OrderBy(c => c.Code)
                        .Select(c => new CourseSummaryDto(c.Id, c.Code, c.Title))
                        .ToList()))
                .ToList();
        }, ct);

    // ---------- কোর্স পাতার header (cache হয় না, কারণ IsFollowing user-ভেদে আলাদা) ----------

    public async Task<CourseDetailDto> GetCourseAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var course = await _db.Courses
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new
            {
                c.Id,
                c.SemesterId,
                SemesterNumber = c.Semester.Number,
                c.Code,
                c.Title
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("কোর্সটি পাওয়া যায়নি।");

        // শুধু Approved ও মুছে-না-ফেলা কনটেন্ট গোনা হয় (BR-04, BR-12)
        var resourceCount = await _db.Resources
            .AsNoTracking()
            .CountAsync(r => r.CourseId == id && r.Status == ResourceStatus.Approved && !r.IsDeleted, ct);

        var followerCount = await _db.CourseFollows
            .AsNoTracking()
            .CountAsync(f => f.CourseId == id, ct);

        var isFollowing = await _db.CourseFollows
            .AsNoTracking()
            .AnyAsync(f => f.CourseId == id && f.UserId == userId, ct);

        return new CourseDetailDto(
            course.Id, course.SemesterId, course.SemesterNumber,
            course.Code, course.Title,
            resourceCount, followerCount, isFollowing);
    }

    // ---------- CAT-01: সেমিস্টার ----------

    public async Task<SemesterDto> CreateSemesterAsync(CreateSemesterRequest request, CancellationToken ct = default)
    {
        await EnsureSemesterNumberFreeAsync(request.Number, exceptId: null, ct);

        var semester = new Semester
        {
            Number = request.Number,
            Name = request.Name.Trim()
        };
        _db.Semesters.Add(semester);

        await SaveOrConflictAsync("এই নম্বরের সেমিস্টার আগেই আছে।", ct);
        await _cache.RemoveAsync(CacheKeys.CatalogTree, ct);

        return new SemesterDto(semester.Id, semester.Number, semester.Name);
    }

    public async Task<SemesterDto> UpdateSemesterAsync(Guid id, UpdateSemesterRequest request, CancellationToken ct = default)
    {
        var semester = await _db.Semesters.FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new NotFoundException("সেমিস্টারটি পাওয়া যায়নি।");

        await EnsureSemesterNumberFreeAsync(request.Number, exceptId: id, ct);

        semester.Number = request.Number;
        semester.Name = request.Name.Trim();

        await SaveOrConflictAsync("এই নম্বরের সেমিস্টার আগেই আছে।", ct);
        await _cache.RemoveAsync(CacheKeys.CatalogTree, ct);

        return new SemesterDto(semester.Id, semester.Number, semester.Name);
    }

    // ---------- CAT-01: কোর্স ----------

    public async Task<CourseDto> CreateCourseAsync(CreateCourseRequest request, CancellationToken ct = default)
    {
        await EnsureSemesterExistsAsync(request.SemesterId, ct);

        var code = NormalizeCode(request.Code);
        await EnsureCourseCodeFreeAsync(code, exceptId: null, ct);

        var course = new Course
        {
            SemesterId = request.SemesterId,
            Code = code,
            Title = request.Title.Trim()
        };
        _db.Courses.Add(course);

        await SaveOrConflictAsync("এই কোডের কোর্স আগেই আছে।", ct);
        await _cache.RemoveAsync(CacheKeys.CatalogTree, ct);

        return new CourseDto(course.Id, course.SemesterId, course.Code, course.Title);
    }

    public async Task<CourseDto> UpdateCourseAsync(Guid id, UpdateCourseRequest request, CancellationToken ct = default)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException("কোর্সটি পাওয়া যায়নি।");

        await EnsureSemesterExistsAsync(request.SemesterId, ct);

        var code = NormalizeCode(request.Code);
        await EnsureCourseCodeFreeAsync(code, exceptId: id, ct);

        course.SemesterId = request.SemesterId;
        course.Code = code;
        course.Title = request.Title.Trim();

        await SaveOrConflictAsync("এই কোডের কোর্স আগেই আছে।", ct);
        await _cache.RemoveAsync(CacheKeys.CatalogTree, ct);

        return new CourseDto(course.Id, course.SemesterId, course.Code, course.Title);
    }

    // ---------- helper ----------

    // কোড সবসময় বড় হাতের অক্ষরে রাখা হয়, যাতে "se-201" আর "SE-201" এক হয়
    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();

    private async Task EnsureSemesterExistsAsync(Guid semesterId, CancellationToken ct)
    {
        if (!await _db.Semesters.AnyAsync(s => s.Id == semesterId, ct))
            throw new NotFoundException("সেমিস্টারটি পাওয়া যায়নি।");
    }

    private async Task EnsureSemesterNumberFreeAsync(int number, Guid? exceptId, CancellationToken ct)
    {
        if (await _db.Semesters.AnyAsync(s => s.Number == number && s.Id != exceptId, ct))
            throw new ConflictException("এই নম্বরের সেমিস্টার আগেই আছে।");
    }

    private async Task EnsureCourseCodeFreeAsync(string code, Guid? exceptId, CancellationToken ct)
    {
        if (await _db.Courses.AnyAsync(c => c.Code == code && c.Id != exceptId, ct))
            throw new ConflictException("এই কোডের কোর্স আগেই আছে।");
    }

    // দুজন একসাথে একই জিনিস বানালে DB-র unique index আটকায়, সেটাকে সুন্দর 409 বানাই
    private async Task SaveOrConflictAsync(string conflictMessage, CancellationToken ct)
    {
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException(conflictMessage);
        }
    }
}
