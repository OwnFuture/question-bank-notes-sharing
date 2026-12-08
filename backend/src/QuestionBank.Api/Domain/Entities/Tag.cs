using QuestionBank.Api.Common.Domain;

namespace QuestionBank.Api.Domain.Entities;

public class Tag : BaseEntity
{
    // TODO: Name (lower-case, unique)

    private string _name = string.Empty;

   
    public string Name
    {
        get => _name;
        set => _name = (value ?? string.Empty).Trim().ToLowerInvariant();
    }

    /// <summary>এই ট্যাগ যেসব কনটেন্টে ব্যবহার হয়েছে।</summary>
    public ICollection<ResourceTag> ResourceTags { get; set; } = new List<ResourceTag>();
}

// TODO: ResourceTag — the join entity for the Resource <-> Tag many-to-many relationship (ResourceId, TagId).

public class ResourceTag
{
    public Guid ResourceId { get; set; }
    public Guid TagId { get; set; }

    public Resource Resource { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
