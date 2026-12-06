using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Infrastructure.Persistence.Configurations;

public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> b)
    {
        b.ToTable("resources");
        // TODO: lengths, required fields, enum conversions, relationships and the indexes from SRS 5.1.
    }
}

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> b)
    {
        b.ToTable("tags");
        // TODO: lengths, required fields, enum conversions, relationships and the indexes from SRS 5.1.
    }
}

// TODO: ResourceTagConfiguration — composite key (ResourceId, TagId), table "resource_tags".
