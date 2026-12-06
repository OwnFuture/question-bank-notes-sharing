using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> b)
    {
        b.ToTable("notifications");
        // TODO: lengths, required fields, enum conversions, relationships and the indexes from SRS 5.1.
    }
}

// TODO: VoteConfiguration, DownloadLogConfiguration, CourseFollowConfiguration, ModeratorCourseConfiguration
//       (composite keys — see the comments in Domain/Entities).
