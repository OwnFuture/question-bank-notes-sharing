using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Infrastructure.Persistence.Configurations;

public class SemesterConfiguration : IEntityTypeConfiguration<Semester>
{
    public void Configure(EntityTypeBuilder<Semester> b)
    {
        b.ToTable("semesters");

        b.Property(s => s.Number).IsRequired();
        b.Property(s => s.Name).IsRequired().HasMaxLength(100);

        // একই নম্বরের দুটো সেমিস্টার থাকতে পারবে না (১–৮ প্রতিটা একবার)
        b.HasIndex(s => s.Number).IsUnique();

        // Semester 1 → অনেক Course
        b.HasMany(s => s.Courses)
            .WithOne(c => c.Semester)
            .HasForeignKey(c => c.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> b)
    {
        b.ToTable("courses");

        b.Property(c => c.Code).IsRequired().HasMaxLength(20);
        b.Property(c => c.Title).IsRequired().HasMaxLength(200);

        // কোর্স কোড unique (SRS ৫)
        b.HasIndex(c => c.Code).IsUnique();

        // সেমিস্টার ধরে কোর্সের তালিকা দ্রুত আনার জন্য
        b.HasIndex(c => c.SemesterId);
    }
}
