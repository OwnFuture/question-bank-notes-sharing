namespace QuestionBank.Api.Domain.Entities;

/// <summary>
/// কোন ব্যবহারকারী কোন কোর্স follow করে (FOL-01)।
/// (UserId, CourseId) composite key।
/// </summary>
public class CourseFollow
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
