namespace QuestionBank.Api.Domain.Entities;

// TODO: public class DownloadLog { ... }
// UserId, ResourceId, Date — composite key (UserId, ResourceId, Date): once per user per day (BR-08)
// It has no Id of its own, so it does not inherit BaseEntity. Configure the composite key with HasKey(...),
// then add its DbSet to AppDbContext.
