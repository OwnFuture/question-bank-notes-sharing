namespace QuestionBank.Api.Domain.Entities;

/// <summary>
/// কোন Moderator কোন কোর্স যাচাই করবে (MOD-04, BR-05)।
/// (UserId, CourseId) composite key।
/// </summary>
public class ModeratorCourse
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
