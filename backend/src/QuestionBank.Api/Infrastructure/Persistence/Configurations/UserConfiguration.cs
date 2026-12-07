using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("users");

        b.Property(u => u.Name).IsRequired().HasMaxLength(150);
        b.Property(u => u.Email).IsRequired().HasMaxLength(256);
        b.Property(u => u.RollNo).IsRequired().HasMaxLength(30);
        b.Property(u => u.Batch).IsRequired().HasMaxLength(20);
        b.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
        b.Property(u => u.IsActive).IsRequired();

        // Role enum DB-তে লেখা (Student/Moderator/Admin) হিসেবে থাকবে, সংখ্যা হিসেবে নয়
        b.Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        // লগইন ইমেইল বা রোল নম্বর দিয়ে হয় (AUTH-01), তাই দুটোই unique
        b.HasIndex(u => u.Email).IsUnique();
        b.HasIndex(u => u.RollNo).IsUnique();

        // User 1 → অনেক Resource (আপলোডকারী)
        b.HasMany<Resource>()
            .WithOne(r => r.Uploader)
            .HasForeignKey(r => r.UploaderId)
            .OnDelete(DeleteBehavior.Restrict);

        // User ↔ Course (Moderator-এর কোর্স)
        b.HasMany(u => u.ModeratedCourses)
            .WithOne(m => m.User)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // User ↔ Course (follow)
        b.HasMany(u => u.Follows)
            .WithOne(f => f.User)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
