using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Infrastructure.Persistence.Configurations;

public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> b)
    {
        b.ToTable("resources");

        b.Property(r => r.Title).IsRequired().HasMaxLength(200);
        b.Property(r => r.Description).HasMaxLength(2000);
        b.Property(r => r.RejectReason).HasMaxLength(1000);
        b.Property(r => r.OriginalName).IsRequired().HasMaxLength(255);
        b.Property(r => r.StoredPath).IsRequired().HasMaxLength(500);
        b.Property(r => r.ContentType).IsRequired().HasMaxLength(100);
        b.Property(r => r.SizeBytes).IsRequired();
        b.Property(r => r.Year).IsRequired();

        // SHA-256 hex string সবসময় ৬৪ অক্ষর
        b.Property(r => r.Sha256).IsRequired().HasMaxLength(64);

        // enum গুলো DB-তে লেখা (Pending, Question ...) হিসেবে থাকবে
        b.Property(r => r.Type).HasConversion<string>().HasMaxLength(20).IsRequired();
        b.Property(r => r.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        b.Property(r => r.ExamType).HasConversion<string>().HasMaxLength(20);

        // ReviewedBy শুধু একটা Guid কলাম, কোনো foreign key বা navigation নেই
        b.Property(r => r.ReviewedBy);

        // SRS ৫.১: ব্রাউজের filter-এর জন্য
        b.HasIndex(r => new { r.CourseId, r.Status, r.Type, r.Year });

        // SRS ৫.১: ডুপ্লিকেট খোঁজার জন্য (unique নয়, কারণ Rejected-এর পর আবার দেওয়া যেতে পারে)
        b.HasIndex(r => r.Sha256);

        // Course 1 → অনেক Resource
        b.HasOne(r => r.Course)
            .WithMany(c => c.Resources)
            .HasForeignKey(r => r.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        // Resource 1 → অনেক ResourceTag
        b.HasMany(r => r.ResourceTags)
            .WithOne(rt => rt.Resource)
            .HasForeignKey(rt => rt.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> b)
    {
        b.ToTable("tags");

        b.Property(t => t.Name).IsRequired().HasMaxLength(50);

        // Name আগেই lower-case হয়ে আসে, তাই unique index দিলেই "Final"/"final" এক হয়
        b.HasIndex(t => t.Name).IsUnique();

        b.HasMany(t => t.ResourceTags)
            .WithOne(rt => rt.Tag)
            .HasForeignKey(rt => rt.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ResourceTagConfiguration : IEntityTypeConfiguration<ResourceTag>
{
    public void Configure(EntityTypeBuilder<ResourceTag> b)
    {
        b.ToTable("resource_tags");

        // composite key: একই কনটেন্টে একই ট্যাগ দুবার বসবে না
        b.HasKey(rt => new { rt.ResourceId, rt.TagId });
    }
}
