namespace QuestionBank.Api.Common.Domain;

/// <summary>Every table has these columns. CreatedAt / UpdatedAt are set in AppDbContext.SaveChangesAsync.</summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
