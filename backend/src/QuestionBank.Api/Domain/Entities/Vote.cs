namespace QuestionBank.Api.Domain.Entities;

/// <summary>
/// একজন ব্যবহারকারীর একটা কনটেন্টে upvote (BR-07)।
/// (UserId, ResourceId) composite key, তাই একজনের একটাই vote।
/// নিজের Id নেই, তাই BaseEntity থেকে নেয় না।
/// </summary>
public class Vote
{
    public Guid UserId { get; set; }
    public Guid ResourceId { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public Resource Resource { get; set; } = null!;
}
