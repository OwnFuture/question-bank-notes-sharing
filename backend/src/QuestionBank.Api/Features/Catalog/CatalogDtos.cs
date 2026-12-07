namespace QuestionBank.Api.Features.Catalog;

// ---------- GET /catalog (CAT-02) ----------

/// <summary>catalog গাছে কোর্সের সংক্ষিপ্ত তথ্য।</summary>
public sealed record CourseSummaryDto(
    Guid Id,
    string Code,
    string Title);

/// <summary>catalog গাছের একটা সেমিস্টার ও তার সব কোর্স।</summary>
public sealed record SemesterNodeDto(
    Guid Id,
    int Number,
    string Name,
    IReadOnlyList<CourseSummaryDto> Courses);

// ---------- GET /courses/{id} ----------

/// <summary>কোর্স পাতার header: তথ্য, কনটেন্ট ও follower সংখ্যা, আর আমি follow করি কিনা।</summary>
public sealed record CourseDetailDto(
    Guid Id,
    Guid SemesterId,
    int SemesterNumber,
    string Code,
    string Title,
    int ResourceCount,
    int FollowerCount,
    bool IsFollowing);

// ---------- Admin: semester (CAT-01) ----------

public sealed record CreateSemesterRequest(int Number, string Name);

public sealed record UpdateSemesterRequest(int Number, string Name);

public sealed record SemesterDto(Guid Id, int Number, string Name);

// ---------- Admin: course (CAT-01) ----------

public sealed record CreateCourseRequest(Guid SemesterId, string Code, string Title);

public sealed record UpdateCourseRequest(Guid SemesterId, string Code, string Title);

public sealed record CourseDto(Guid Id, Guid SemesterId, string Code, string Title);
