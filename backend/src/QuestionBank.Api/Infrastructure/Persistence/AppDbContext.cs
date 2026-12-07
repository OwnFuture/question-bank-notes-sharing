using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Domain;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Notification> Notifications => Set<Notification>();

    // join entity ও composite key-ওয়ালা entity (নিজের Id নেই)
    public DbSet<ResourceTag> ResourceTags => Set<ResourceTag>();
    public DbSet<Vote> Votes => Set<Vote>();
    public DbSet<DownloadLog> DownloadLogs => Set<DownloadLog>();
    public DbSet<CourseFollow> CourseFollows => Set<CourseFollow>();
    public DbSet<ModeratorCourse> ModeratorCourses => Set<ModeratorCourse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added) entry.Entity.CreatedAt = now;
            else if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = now;
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
