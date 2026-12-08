using QuestionBank.Api.Domain.Enums;

namespace QuestionBank.Api.Features.Resources;

// ---------- POST /resources (UP-01), multipart/form-data ----------

/// <summary>আপলোডের ফর্ম। ফাইলসহ সব তথ্য একসাথে আসে (BR-03)।</summary>
public sealed class UploadResourceRequest
{
    public IFormFile? File { get; set; }
    public Guid CourseId { get; set; }
    public ResourceType Type { get; set; }

    /// <summary>শুধু Type = Question হলে লাগে (CT, Mid, Final)।</summary>
    public ExamType? ExamType { get; set; }

    public int Year { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>ট্যাগের তালিকা, যেমন "final", "dbms"।</summary>
    public List<string>? Tags { get; set; }
}

// ---------- GET /resources (BRW-01, BRW-02) ----------

/// <summary>ব্রাউজ ও search-এর query string। শুধু Approved কনটেন্ট আসবে (BR-12)।</summary>
public sealed class ResourceQuery
{
    public Guid? CourseId { get; set; }
    public ResourceType? Type { get; set; }
    public ExamType? ExamType { get; set; }
    public int? Year { get; set; }

    /// <summary>search শব্দ: শিরোনাম, কোর্স কোড, কোর্সের নাম, ট্যাগ।</summary>
    public string? Q { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>তালিকার একটা সারি। ফলাফলে কোর্স কোড, ধরন, সাল, upvote দেখায়।</summary>
public sealed record ResourceListItemDto(
    Guid Id,
    Guid CourseId,
    string CourseCode,
    string CourseTitle,
    ResourceType Type,
    ExamType? ExamType,
    int Year,
    string Title,
    int UpvoteCount,
    int DownloadCount,
    DateTime CreatedAt);

// ---------- GET /resources/{id} (BRW-03) ----------

public sealed record ResourceDetailDto(
    Guid Id,
    Guid CourseId,
    string CourseCode,
    string CourseTitle,
    ResourceType Type,
    ExamType? ExamType,
    int Year,
    string Title,
    string? Description,
    IReadOnlyList<string> Tags,
    string OriginalName,
    string ContentType,
    long SizeBytes,
    string UploaderName,
    ResourceStatus Status,
    string? RejectReason,
    int UpvoteCount,
    int DownloadCount,
    bool HasUpvoted,
    DateTime CreatedAt);

// ---------- GET /resources/mine (UP-04) ----------

/// <summary>"আমার আপলোড": অবস্থা ও বাতিলের কারণসহ।</summary>
public sealed record MyResourceDto(
    Guid Id,
    string CourseCode,
    ResourceType Type,
    ExamType? ExamType,
    int Year,
    string Title,
    ResourceStatus Status,
    string? RejectReason,
    DateTime CreatedAt,
    DateTime? ReviewedAt);

// ---------- POST /resources-এর উত্তর ----------

public sealed record UploadResultDto(Guid Id, ResourceStatus Status);
