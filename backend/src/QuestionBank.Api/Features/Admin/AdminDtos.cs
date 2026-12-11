using QuestionBank.Api.Domain.Enums;

namespace QuestionBank.Api.Features.Admin;

/// <summary>
/// Admin-এর user search result.
/// PasswordHash কখনো response-এ থাকবে না।
/// </summary>
public sealed record AdminUserDto(
    Guid Id,
    string Name,
    string Email,
    string RollNo,
    string Batch,
    UserRole Role
);

/// <summary>
/// Moderator-এর assigned course-এর সংক্ষিপ্ত তথ্য।
/// </summary>
public sealed record ModeratorCourseDto(
    Guid Id,
    string Code,
    string Title
);

/// <summary>
/// Moderator এবং তার assigned course-গুলোর তথ্য।
/// </summary>
public sealed record ModeratorDto(
    Guid UserId,
    string Name,
    string Email,
    string RollNo,
    string Batch,
    IReadOnlyList<ModeratorCourseDto> Courses
);

/// <summary>
/// একটি Moderator-এর course assignment পরিবর্তনের request.
/// CourseIds-এর তালিকাই হবে তার সম্পূর্ণ নতুন assignment।
/// </summary>
public sealed record SetModeratorCoursesRequest(
    IReadOnlyList<Guid> CourseIds
);
