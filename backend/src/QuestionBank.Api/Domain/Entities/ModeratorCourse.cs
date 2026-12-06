namespace QuestionBank.Api.Domain.Entities;

// TODO: public class ModeratorCourse { ... }
// UserId, CourseId — which moderator reviews which course (BR-05)
// It has no Id of its own, so it does not inherit BaseEntity. Configure the composite key with HasKey(...),
// then add its DbSet to AppDbContext.
