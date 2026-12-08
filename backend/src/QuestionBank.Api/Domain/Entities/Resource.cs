using QuestionBank.Api.Common.Domain;
using QuestionBank.Api.Domain.Enums;

namespace QuestionBank.Api.Domain.Entities;


public class Resource : BaseEntity
{
    
    public Guid CourseId { get; set; }

    
    public Guid UploaderId { get; set; }

    
    public ResourceType Type { get; set; }

    public ExamType? ExamType { get; set; }

    
    public int Year { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ResourceStatus Status { get; set; } = ResourceStatus.Pending;

   
    public string? RejectReason { get; set; }

    public string OriginalName { get; set; } = string.Empty;


    public string StoredPath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;


    public long SizeBytes { get; set; }

    public string Sha256 { get; set; } = string.Empty;

 
    public Guid? ReviewedBy { get; set; }


    public DateTime? ReviewedAt { get; set; }

    /// <summary>soft delete (BR-11)। true হলে কোথাও দেখানো হবে না।</summary>
    public bool IsDeleted { get; set; }

    public Course Course { get; set; } = null!;

    public User Uploader { get; set; } = null!;

    /// <summary>এই কনটেন্টের ট্যাগ (many-to-many, ResourceTag দিয়ে)।</summary>
    public ICollection<ResourceTag> ResourceTags { get; set; } = new List<ResourceTag>();

    /// <summary>এই কনটেন্টের upvote।</summary>
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();

    /// <summary>এই কনটেন্টের ডাউনলোডের হিসাব।</summary>
    public ICollection<DownloadLog> DownloadLogs { get; set; } = new List<DownloadLog>();
}
