using QuestionBank.Api.Common.Domain;
using QuestionBank.Api.Domain.Enums;

namespace QuestionBank.Api.Domain.Entities;

public class User : BaseEntity
{
    
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string RollNo { get; set; } = string.Empty;


    public string Batch { get; set; } = string.Empty;


    public string PasswordHash { get; set; } = string.Empty;


    public UserRole Role { get; set; } = UserRole.Student;

    /// <summary>false হলে অ্যাকাউন্ট বন্ধ, লগইন করতে পারবে না।</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>এই ব্যবহারকারী (Moderator হলে) যে কোর্সগুলো দেখে।</summary>
    public ICollection<ModeratorCourse> ModeratedCourses { get; set; } = new List<ModeratorCourse>();

    /// <summary>এই ব্যবহারকারী যে কোর্সগুলো follow করে।</summary>
    public ICollection<CourseFollow> Follows { get; set; } = new List<CourseFollow>();
}
