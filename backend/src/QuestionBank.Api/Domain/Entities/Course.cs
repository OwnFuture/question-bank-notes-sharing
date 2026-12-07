using QuestionBank.Api.Common.Domain;

namespace QuestionBank.Api.Domain.Entities;

public class Course : BaseEntity
{
    // TODO: properties and navigation properties. SRS section 5: SemesterId, Code (unique), Title

   
    public Guid SemesterId { get; set; }

    /// <summary>কোর্স কোড, যেমন "SE-201"। unique হবে (EF configuration-এ)।</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>কোর্সের নাম।</summary>
    public string Title { get; set; } = string.Empty;

    public Semester Semester { get; set; } = null!;

    /// <summary>এই কোর্সের সব আপলোড (1 → অনেক)।</summary>
    public ICollection<Resource> Resources { get; set; } = new List<Resource>();

    /// <summary>যারা এই কোর্স follow করে।</summary>
    public ICollection<CourseFollow> Followers { get; set; } = new List<CourseFollow>();

    /// <summary>যে Moderator-রা এই কোর্স দেখে।</summary>
    public ICollection<ModeratorCourse> Moderators { get; set; } = new List<ModeratorCourse>();
}
