using QuestionBank.Api.Common.Domain;

namespace QuestionBank.Api.Domain.Entities;

public class Tag : BaseEntity
{
    // TODO: Name (lower-case, unique)
}

// TODO: ResourceTag — the join entity for the Resource <-> Tag many-to-many relationship (ResourceId, TagId).
