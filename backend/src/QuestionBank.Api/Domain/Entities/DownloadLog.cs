namespace QuestionBank.Api.Domain.Entities;

/// <summary>
/// কে কোন ফাইল কোন দিনে নামিয়েছে (BR-08)।
/// (UserId, ResourceId, Date) composite key, তাই একই দিনে একই ফাইল একবারই গোনা হয়।
/// </summary>
public class DownloadLog
{
    public Guid UserId { get; set; }
    public Guid ResourceId { get; set; }

    /// <summary>শুধু তারিখ (সময় ছাড়া)। দিনে একবার গোনার জন্য।</summary>
    public DateOnly Date { get; set; }

    public User User { get; set; } = null!;
    public Resource Resource { get; set; } = null!;
}
