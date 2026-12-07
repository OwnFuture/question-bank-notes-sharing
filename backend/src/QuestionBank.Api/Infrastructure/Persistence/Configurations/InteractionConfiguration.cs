using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Infrastructure.Persistence.Configurations;

public class VoteConfiguration : IEntityTypeConfiguration<Vote>
{
    public void Configure(EntityTypeBuilder<Vote> b)
    {
        b.ToTable("votes");

        // একজনের একটা কনটেন্টে একটাই vote (BR-07)
        b.HasKey(v => new { v.UserId, v.ResourceId });

        b.HasOne(v => v.User)
            .WithMany()
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(v => v.Resource)
            .WithMany(r => r.Votes)
            .HasForeignKey(v => v.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        // একটা কনটেন্টের মোট vote গোনার জন্য
        b.HasIndex(v => v.ResourceId);
    }
}

public class DownloadLogConfiguration : IEntityTypeConfiguration<DownloadLog>
{
    public void Configure(EntityTypeBuilder<DownloadLog> b)
    {
        b.ToTable("download_logs");

        // একই user, একই ফাইল, একই দিনে একবারই গোনা হবে (BR-08)
        b.HasKey(d => new { d.UserId, d.ResourceId, d.Date });

        b.HasOne(d => d.User)
            .WithMany()
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(d => d.Resource)
            .WithMany(r => r.DownloadLogs)
            .HasForeignKey(d => d.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        // "গত ৩০ দিনের ডাউনলোড" (BR-09) দ্রুত গোনার জন্য
        b.HasIndex(d => new { d.ResourceId, d.Date });
    }
}

public class CourseFollowConfiguration : IEntityTypeConfiguration<CourseFollow>
{
    public void Configure(EntityTypeBuilder<CourseFollow> b)
    {
        b.ToTable("course_follows");

        b.HasKey(f => new { f.UserId, f.CourseId });

        // User দিক UserConfiguration-এ বাঁধা আছে
        b.HasOne(f => f.Course)
            .WithMany(c => c.Followers)
            .HasForeignKey(f => f.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        // কোর্সের সব follower খোঁজার জন্য (notification পাঠাতে লাগে)
        b.HasIndex(f => f.CourseId);
    }
}

public class ModeratorCourseConfiguration : IEntityTypeConfiguration<ModeratorCourse>
{
    public void Configure(EntityTypeBuilder<ModeratorCourse> b)
    {
        b.ToTable("moderator_courses");

        b.HasKey(m => new { m.UserId, m.CourseId });

        // User দিক UserConfiguration-এ বাঁধা আছে
        b.HasOne(m => m.Course)
            .WithMany(c => c.Moderators)
            .HasForeignKey(m => m.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> b)
    {
        b.ToTable("notifications");

        b.Property(n => n.Title).IsRequired().HasMaxLength(200);
        b.Property(n => n.Body).IsRequired().HasMaxLength(1000);
        b.Property(n => n.DedupKey).IsRequired().HasMaxLength(200);
        b.Property(n => n.IsRead).IsRequired();

        // একই notification retry করলে দুবার তৈরি হবে না (SRS ৮.৩)
        b.HasIndex(n => n.DedupKey).IsUnique();

        // "আমার notification, নতুন আগে" তালিকার জন্য
        b.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt });

        b.HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // কনটেন্ট মুছে গেলেও notification থাকবে, শুধু ResourceId খালি হবে
        b.HasOne(n => n.Resource)
            .WithMany()
            .HasForeignKey(n => n.ResourceId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
