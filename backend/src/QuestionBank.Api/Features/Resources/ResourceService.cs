using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Common.Paging;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Infrastructure.Caching;
using QuestionBank.Api.Infrastructure.Persistence;
using QuestionBank.Api.Infrastructure.Storage;

namespace QuestionBank.Api.Features.Resources;

public sealed class ResourceService(AppDbContext db, IFileStorage storage, ICacheService cache)
{
    private readonly AppDbContext _db = db;
    private readonly IFileStorage _storage = storage;
    private readonly ICacheService _cache = cache;

    // ---------- UP-01, UP-02, UP-03: আপলোড ----------

    public async Task<UploadResultDto> UploadAsync(UploadResourceRequest request, Guid userId, CancellationToken ct = default)
    {
        var file = request.File ?? throw new BadRequestException("ফাইল বাছাই করুন।");

        if (!await _db.Courses.AnyAsync(c => c.Id == request.CourseId, ct))
            throw new NotFoundException("কোর্সটি পাওয়া যায়নি।");

        // BR-01: extension আর ফাইলের শুরুর byte দুটো মিলিয়ে ধরন যাচাই (ডিস্কে লেখার আগে)
        await using var stream = file.OpenReadStream();
        var header = new byte[FileSignature.HeaderLength];
        var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);

        var contentType = FileSignature.Detect(file.FileName, header.AsSpan(0, read))
            ?? throw new BadRequestException("ফাইলের ধরন সঠিক নয়। শুধু আসল PDF, JPG বা PNG ফাইল অনুমোদিত।");

        stream.Position = 0;

        // BR-02: GUID নামে ডিস্কে রাখা, একই সাথে SHA-256 বের হয়
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var stored = await _storage.SaveAsync(stream, extension, ct);

        try
        {
            // BR-06: একই hash আগে থেকে Pending বা Approved থাকলে 409
            var existingId = await _db.Resources
                .AsNoTracking()
                .Where(r => r.Sha256 == stored.Sha256
                            && !r.IsDeleted
                            && (r.Status == ResourceStatus.Pending || r.Status == ResourceStatus.Approved))
                .Select(r => (Guid?)r.Id)
                .FirstOrDefaultAsync(ct);

            if (existingId is not null)
            {
                await _storage.DeleteAsync(stored.RelativePath, ct);
                var conflict = new ConflictException("এই ফাইলটি আগেই আপলোড করা হয়েছে।");
                conflict.Extensions["existingResourceId"] = existingId;
                throw conflict;
            }

            var resource = new Resource
            {
                CourseId = request.CourseId,
                UploaderId = userId,
                Type = request.Type,
                // পরীক্ষার ধরন শুধু Question-এ থাকে (BR-03)
                ExamType = request.Type == ResourceType.Question ? request.ExamType : null,
                Year = request.Year,
                Title = request.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                Status = ResourceStatus.Pending,
                OriginalName = TrimTo(Path.GetFileName(file.FileName), 255),
                StoredPath = stored.RelativePath,
                ContentType = contentType,
                SizeBytes = stored.SizeBytes,
                Sha256 = stored.Sha256
            };

            await AttachTagsAsync(resource, request.Tags, ct);

            _db.Resources.Add(resource);
            await _db.SaveChangesAsync(ct);

            return new UploadResultDto(resource.Id, resource.Status);
        }
        catch (ConflictException)
        {
            throw; // ফাইল আগেই মোছা হয়েছে
        }
        catch
        {
            // DB-তে ব্যর্থ হলে ডিস্কে এতিম ফাইল থাকবে না
            await _storage.DeleteAsync(stored.RelativePath, ct);
            throw;
        }
    }

    // ---------- UP-04: আমার আপলোড ----------

    public async Task<PagedResult<MyResourceDto>> GetMineAsync(Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);

        var query = _db.Resources
            .AsNoTracking()
            .Where(r => r.UploaderId == userId && !r.IsDeleted);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new MyResourceDto(
                r.Id, r.Course.Code, r.Type, r.ExamType, r.Year, r.Title,
                r.Status, r.RejectReason, r.CreatedAt, r.ReviewedAt))
            .ToListAsync(ct);

        return new PagedResult<MyResourceDto>(items, page, pageSize, total);
    }

    // ---------- BR-11: মুছে ফেলা ----------

    public async Task DeleteAsync(Guid id, Guid userId, bool isAdmin, bool isModerator, CancellationToken ct = default)
    {
        var resource = await _db.Resources.FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct)
            ?? throw new NotFoundException("কনটেন্টটি পাওয়া যায়নি।");

        // আপলোডকারী নিজের Pending কনটেন্ট পুরোপুরি মুছতে পারে
        if (resource.UploaderId == userId && resource.Status == ResourceStatus.Pending)
        {
            _db.Resources.Remove(resource);
            await _db.SaveChangesAsync(ct);
            await _storage.DeleteAsync(resource.StoredPath, ct);
            return;
        }

        // এর বাইরে শুধু Admin বা দায়িত্বপ্রাপ্ত Moderator সরাতে পারে (soft delete)
        var allowed = isAdmin
            || (isModerator && await _db.ModeratorCourses
                .AnyAsync(m => m.UserId == userId && m.CourseId == resource.CourseId, ct));

        if (!allowed)
            throw new ForbiddenException("এই কনটেন্ট মুছে ফেলার অনুমতি আপনার নেই।");

        resource.IsDeleted = true;
        await _db.SaveChangesAsync(ct);

        // জনপ্রিয় তালিকায় আর দেখানো যাবে না (SRS ৮.২)
        if (resource.Status == ResourceStatus.Approved)
            await _cache.RemoveAsync(CacheKeys.Popular(resource.CourseId), ct);
    }

    // ---------- BRW-01, BRW-02: ব্রাউজ ও search (শুধু Approved, BR-12) ----------

    public async Task<PagedResult<ResourceListItemDto>> BrowseAsync(ResourceQuery q, CancellationToken ct = default)
    {
        var (page, pageSize) = Paging.Normalize(q.Page, q.PageSize);

        // BR-12: শুধু Approved ও মুছে-না-ফেলা
        var query = _db.Resources
            .AsNoTracking()
            .Where(r => r.Status == ResourceStatus.Approved && !r.IsDeleted);

        if (q.CourseId is not null) query = query.Where(r => r.CourseId == q.CourseId);
        if (q.Type is not null) query = query.Where(r => r.Type == q.Type);
        if (q.ExamType is not null) query = query.Where(r => r.ExamType == q.ExamType);
        if (q.Year is not null) query = query.Where(r => r.Year == q.Year);

        // "SE-201 final 2024" লিখলে প্রতিটা শব্দ আলাদা করে মেলানো হয়, সব শব্দ মিলতে হবে
        if (!string.IsNullOrWhiteSpace(q.Q))
        {
            var terms = q.Q.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(8);

            foreach (var term in terms)
            {
                // ILIKE-র বিশেষ চিহ্ন (% _ \) সাধারণ অক্ষর হিসেবে ধরা
                var pattern = "%" + term.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

                var isYear = int.TryParse(term, out var year);
                var isExam = Enum.TryParse<ExamType>(term, ignoreCase: true, out var exam);

                query = query.Where(r =>
                    EF.Functions.ILike(r.Title, pattern, "\\")
                    || EF.Functions.ILike(r.Course.Code, pattern, "\\")
                    || EF.Functions.ILike(r.Course.Title, pattern, "\\")
                    || r.ResourceTags.Any(rt => EF.Functions.ILike(rt.Tag.Name, pattern, "\\"))
                    || (isYear && r.Year == year)
                    || (isExam && r.ExamType == exam));
            }
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.Year)
            .ThenByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ResourceListItemDto(
                r.Id, r.CourseId, r.Course.Code, r.Course.Title,
                r.Type, r.ExamType, r.Year, r.Title,
                r.Votes.Count, r.DownloadLogs.Count, r.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<ResourceListItemDto>(items, page, pageSize, total);
    }

    // ---------- BRW-03: বিস্তারিত ----------

    public async Task<ResourceDetailDto> GetDetailAsync(
        Guid id, Guid userId, bool isAdmin, bool isModerator, CancellationToken ct = default)
    {
        var r = await _db.Resources
            .AsNoTracking()
            .Where(x => x.Id == id && !x.IsDeleted)
            .Select(x => new
            {
                x.Id,
                x.CourseId,
                CourseCode = x.Course.Code,
                CourseTitle = x.Course.Title,
                x.Type,
                x.ExamType,
                x.Year,
                x.Title,
                x.Description,
                Tags = x.ResourceTags.Select(rt => rt.Tag.Name).ToList(),
                x.OriginalName,
                x.ContentType,
                x.SizeBytes,
                UploaderName = x.Uploader.Name,
                x.UploaderId,
                x.Status,
                x.RejectReason,
                UpvoteCount = x.Votes.Count,
                DownloadCount = x.DownloadLogs.Count,
                HasUpvoted = x.Votes.Any(v => v.UserId == userId),
                x.CreatedAt
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("কনটেন্টটি পাওয়া যায়নি।");

        // BR-04: Approved ছাড়া অন্যরা দেখতে পাবে না। দেখবে আপলোডকারী, Admin, আর কোর্সের Moderator।
        if (r.Status != ResourceStatus.Approved && r.UploaderId != userId && !isAdmin)
        {
            var isCourseModerator = isModerator && await _db.ModeratorCourses
                .AnyAsync(m => m.UserId == userId && m.CourseId == r.CourseId, ct);

            if (!isCourseModerator)
                throw new NotFoundException("কনটেন্টটি পাওয়া যায়নি।");
        }

        // বাতিলের কারণ শুধু আপলোডকারী, Admin ও Moderator দেখে
        var canSeeReason = r.UploaderId == userId || isAdmin || isModerator;

        return new ResourceDetailDto(
            r.Id, r.CourseId, r.CourseCode, r.CourseTitle,
            r.Type, r.ExamType, r.Year, r.Title, r.Description,
            r.Tags.OrderBy(t => t).ToList(),
            r.OriginalName, r.ContentType, r.SizeBytes, r.UploaderName,
            r.Status, canSeeReason ? r.RejectReason : null,
            r.UpvoteCount, r.DownloadCount, r.HasUpvoted, r.CreatedAt);
    }

    // ---------- helper ----------

    private async Task AttachTagsAsync(Resource resource, List<string>? rawTags, CancellationToken ct)
    {
        if (rawTags is null || rawTags.Count == 0)
            return;

        // Tag.Name setter lower-case ও trim করে, এখানেও একই রূপ বানাই
        var names = rawTags
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

        var existing = await _db.Tags.Where(t => names.Contains(t.Name)).ToListAsync(ct);

        foreach (var name in names)
        {
            var tag = existing.FirstOrDefault(t => t.Name == name) ?? new Tag { Name = name };
            resource.ResourceTags.Add(new ResourceTag { Tag = tag });
        }
    }

    private static string TrimTo(string value, int max) => value.Length <= max ? value : value[..max];
}
