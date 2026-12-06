namespace QuestionBank.Api.Domain.Entities;

// TODO: public class Vote { ... }
// UserId, ResourceId, CreatedAt — composite key (UserId, ResourceId): one vote per user (BR-07)
// It has no Id of its own, so it does not inherit BaseEntity. Configure the composite key with HasKey(...),
// then add its DbSet to AppDbContext.
