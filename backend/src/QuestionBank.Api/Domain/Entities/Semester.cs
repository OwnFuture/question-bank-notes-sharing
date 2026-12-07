using QuestionBank.Api.Common.Domain;

namespace QuestionBank.Api.Domain.Entities;

public class Semester : BaseEntity
{
    // TODO: properties and navigation properties. SRS section 5: Number (1-8), Name (+ Courses)
  
    public int Number { get; set; }

    /// <summary>দেখানোর নাম, যেমন "1st Semester"।</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>এই সেমিস্টারের সব কোর্স (1 → অনেক)।</summary>
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
