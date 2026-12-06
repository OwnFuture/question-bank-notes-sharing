using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Infrastructure.Persistence.Configurations;

public class SemesterConfiguration : IEntityTypeConfiguration<Semester>
{
    public void Configure(EntityTypeBuilder<Semester> b)
    {
        b.ToTable("semesters");
        // TODO: lengths, required fields, enum conversions, relationships and the indexes from SRS 5.1.
    }
}

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> b)
    {
        b.ToTable("courses");
        // TODO: lengths, required fields, enum conversions, relationships and the indexes from SRS 5.1.
    }
}
