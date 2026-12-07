using QuestionBank.Api.Common.Domain;

namespace QuestionBank.Api.Domain.Entities;

/// <summary>
/// অ্যাপের ভেতরের notification (NOTI-01, BR-10)।
/// </summary>
public class Notification : BaseEntity
{
    /// <summary>যে ব্যবহারকারী notification পাবে।</summary>
    public Guid UserId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    /// <summary>কোন কনটেন্ট নিয়ে notification (থাকতে না-ও পারে)।</summary>
    public Guid? ResourceId { get; set; }

    public bool IsRead { get; set; }

    /// <summary>
    /// একই কাজ আবার চেষ্টা করলে notification দুবার তৈরি হবে না (SRS ৮.৩)।
    /// যেমন "approved:{resourceId}:{userId}"। unique হবে (EF configuration-এ)।
    /// SRS ৫-এর কলাম তালিকায় নেই, তাই migration-এর কারণসহ PR-এ লিখতে হবে।
    /// </summary>
    public string DedupKey { get; set; } = string.Empty;

    public User User { get; set; } = null!;
    public Resource? Resource { get; set; }
}
