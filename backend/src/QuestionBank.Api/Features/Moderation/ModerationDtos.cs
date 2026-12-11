using QuestionBank.Api.Domain.Enums;

namespace QuestionBank.Api.Features.Moderation;

// ---------- GET /moderation/queue (MOD-01) ----------

/// <summary>Moderator-এর queue-র একটা সারি। ফাইল খুলে দেখার জন্য সব দরকারি তথ্য আছে।</summary>
public sealed record QueueItemDto(
    Guid Id,
    Guid CourseId,
    string CourseCode,
    string CourseTitle,
    ResourceType Type,
    ExamType? ExamType,
    int Year,
    string Title,
    string? Description,
    string OriginalName,
    string ContentType,
    long SizeBytes,
    string UploaderName,
    DateTime CreatedAt);

// ---------- POST /moderation/{id}/reject (MOD-02) ----------

/// <summary>বাতিলের body: { "reason": "..." }। কারণ বাধ্যতামূলক (BR-04)।</summary>
public sealed record RejectRequest(string Reason);

// ---------- PUT /moderation/{id} (MOD-03) ----------

/// <summary>প্রকাশিত বা Pending কনটেন্টের তথ্য সংশোধন।</summary>
public sealed record UpdateResourceRequest(
    ResourceType Type,
    ExamType? ExamType,
    int Year,
    string Title,
    string? Description);

// ---------- approve / reject / update-এর উত্তর ----------

public sealed record ReviewResultDto(
    Guid Id,
    ResourceStatus Status,
    string? RejectReason,
    DateTime? ReviewedAt);
