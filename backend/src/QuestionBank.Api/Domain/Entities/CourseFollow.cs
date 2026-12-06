namespace QuestionBank.Api.Domain.Entities;

// TODO: public class CourseFollow { ... }
// UserId, CourseId, CreatedAt — composite key (UserId, CourseId)
// It has no Id of its own, so it does not inherit BaseEntity. Configure the composite key with HasKey(...),
// then add its DbSet to AppDbContext.
