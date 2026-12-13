using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Infrastructure.Storage;

namespace QuestionBank.Api.Infrastructure.Persistence.Seed;

/// <summary>
/// Development seed data.
/// Never use these credentials or sample accounts in production.
/// </summary>
public static class DbSeeder
{
    public const string DefaultPassword = "Pass@1234";

    private const string SeedPrefix = "[DEV-SEED]";

    private static readonly string[] SemesterNames =
    [
        "1st Semester",
        "2nd Semester",
        "3rd Semester",
        "4th Semester",
        "5th Semester",
        "6th Semester",
        "7th Semester",
        "8th Semester"
    ];

    private static readonly (string Code, string Title)[] CourseCatalog =
    [
        ("CSE-101", "Programming Fundamentals"),
        ("CSE-102", "Computer Fundamentals"),
        ("CSE-103", "Mathematics I"),
        ("CSE-104", "Physics I"),
        ("CSE-105", "English"),

        ("CSE-201", "Object Oriented Programming"),
        ("CSE-202", "Data Structures"),
        ("CSE-203", "Mathematics II"),
        ("CSE-204", "Digital Logic Design"),
        ("CSE-205", "Statistics"),

        ("CSE-301", "Algorithms"),
        ("CSE-302", "Database Systems"),
        ("CSE-303", "Computer Architecture"),
        ("CSE-304", "Discrete Mathematics"),
        ("CSE-305", "Software Engineering"),

        ("CSE-401", "Operating Systems"),
        ("CSE-402", "Computer Networks"),
        ("CSE-403", "Theory of Computation"),
        ("CSE-404", "Web Engineering"),
        ("CSE-405", "Numerical Methods"),

        ("CSE-501", "Artificial Intelligence"),
        ("CSE-502", "Compiler Design"),
        ("CSE-503", "Software Testing"),
        ("CSE-504", "Microprocessors"),
        ("CSE-505", "Information Systems"),

        ("CSE-601", "Machine Learning"),
        ("CSE-602", "Cyber Security"),
        ("CSE-603", "Distributed Systems"),
        ("CSE-604", "Mobile Application Development"),
        ("CSE-605", "Data Mining"),

        ("CSE-701", "Deep Learning"),
        ("CSE-702", "Cloud Computing"),
        ("CSE-703", "Computer Graphics"),
        ("CSE-704", "Information Retrieval"),
        ("CSE-705", "Research Methodology"),

        ("CSE-801", "Natural Language Processing"),
        ("CSE-802", "Computer Vision"),
        ("CSE-803", "Software Project Management"),
        ("CSE-804", "Human Computer Interaction"),
        ("CSE-805", "Final Year Project")
    ];

    public static async Task SeedAsync(
        AppDbContext db,
        IPasswordHasher<User> hasher,
        IFileStorage storage,
        IClock clock,
        int studentCount,
        int resourceCount,
        CancellationToken ct = default)
    {
        if (studentCount < 0)
            throw new ArgumentOutOfRangeException(nameof(studentCount));

        if (resourceCount < 0)
            throw new ArgumentOutOfRangeException(nameof(resourceCount));

        if (resourceCount > 0 && studentCount == 0)
        {
            throw new InvalidOperationException(
                "StudentCount must be greater than zero when ResourceCount is greater than zero.");
        }

        // 1. Create missing semesters.
        var semesters = await db.Semesters.ToListAsync(ct);

        for (var number = 1; number <= 8; number++)
        {
            if (semesters.Any(s => s.Number == number))
                continue;

            var semester = new Semester
            {
                Number = number,
                Name = SemesterNames[number - 1]
            };

            db.Semesters.Add(semester);
            semesters.Add(semester);
        }

        await db.SaveChangesAsync(ct);

        // 2. Create missing courses.
        var courses = await db.Courses.ToListAsync(ct);

        for (var i = 0; i < CourseCatalog.Length; i++)
        {
            var item = CourseCatalog[i];

            if (courses.Any(c => c.Code == item.Code))
                continue;

            var semesterNumber = (i / 5) + 1;

            var semester = semesters.Single(
                s => s.Number == semesterNumber);

            var course = new Course
            {
                SemesterId = semester.Id,
                Code = item.Code,
                Title = item.Title
            };

            db.Courses.Add(course);
            courses.Add(course);
        }

        await db.SaveChangesAsync(ct);

        // 3. Create Admin account.
        var admin = await EnsureUserAsync(
            db,
            hasher,
            "Development Admin",
            "admin@questionbank.local",
            "DEV-ADMIN-001",
            "Development",
            UserRole.Admin,
            ct);

        // 4. Create Moderator accounts.
        var moderators = new List<User>();

        for (var i = 1; i <= 3; i++)
        {
            var moderator = await EnsureUserAsync(
                db,
                hasher,
                $"Development Moderator {i}",
                $"moderator{i}@questionbank.local",
                $"DEV-MOD-{i:000}",
                "Development",
                UserRole.Moderator,
                ct);

            moderators.Add(moderator);
        }

        // 5. Create Student accounts.
        for (var i = 1; i <= studentCount; i++)
        {
            await EnsureUserAsync(
                db,
                hasher,
                $"Development Student {i}",
                $"student{i:000}@questionbank.local",
                $"DEV-STU-{i:000}",
                "Development",
                UserRole.Student,
                ct);
        }

        // 6. Assign courses to moderators.
        if (moderators.Count > 0)
        {
            for (var i = 0; i < courses.Count; i++)
            {
                var moderator = moderators[i % moderators.Count];
                var course = courses[i];

                var assignmentExists =
                    await db.ModeratorCourses.AnyAsync(
                        mc => mc.UserId == moderator.Id &&
                              mc.CourseId == course.Id,
                        ct);

                if (!assignmentExists)
                {
                    db.ModeratorCourses.Add(new ModeratorCourse
                    {
                        UserId = moderator.Id,
                        CourseId = course.Id
                    });
                }
            }

            await db.SaveChangesAsync(ct);
        }

        // 7. Count existing development sample resources.
        var existingSeedResources = await db.Resources
            .CountAsync(
                r => r.Title.StartsWith(SeedPrefix),
                ct);

        // Do not create additional resources if target is already reached.
        for (var i = existingSeedResources; i < resourceCount; i++)
        {
            var course = courses[i % courses.Count];

            var studentNumber = (i % studentCount) + 1;

            var student = await db.Users.FirstAsync(
                u => u.Email ==
                     $"student{studentNumber:000}@questionbank.local",
                ct);

            var type = (ResourceType)((i % 4) + 1);

            ExamType? examType = type == ResourceType.Question
                ? (ExamType)((i % 3) + 1)
                : null;

            var status = (i % 3) switch
            {
                0 => ResourceStatus.Approved,
                1 => ResourceStatus.Pending,
                _ => ResourceStatus.Rejected
            };

            var title = $"{SeedPrefix} Sample Resource {i + 1:000}";

            var pdfBytes = CreateSamplePdf(title);

            await using var stream = new MemoryStream(pdfBytes);

            var stored = await storage.SaveAsync(
                stream,
                ".pdf",
                ct);

            var resource = new Resource
            {
                CourseId = course.Id,
                UploaderId = student.Id,

                Type = type,
                ExamType = examType,

                Year = clock.UtcNow.Year,
                Title = title,
                Description = "Development-only sample resource.",

                Status = status,

                RejectReason = status == ResourceStatus.Rejected
                    ? "Development sample rejection."
                    : null,

                OriginalName = $"sample-resource-{i + 1:000}.pdf",
                StoredPath = stored.RelativePath,
                ContentType = "application/pdf",
                SizeBytes = stored.SizeBytes,
                Sha256 = stored.Sha256,

                ReviewedBy = status == ResourceStatus.Pending
                    ? null
                    : admin.Id,

                ReviewedAt = status == ResourceStatus.Pending
                    ? null
                    : clock.UtcNow,

                IsDeleted = false
            };

            db.Resources.Add(resource);

            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task<User> EnsureUserAsync(
        AppDbContext db,
        IPasswordHasher<User> hasher,
        string name,
        string email,
        string rollNo,
        string batch,
        UserRole role,
        CancellationToken ct)
    {
        var existing = await db.Users.FirstOrDefaultAsync(
            u => u.Email == email,
            ct);

        if (existing is not null)
        {
            if (existing.Role != role)
            {
                throw new InvalidOperationException(
                    $"Seed account {email} exists with an unexpected role.");
            }

            return existing;
        }

        var user = new User
        {
            Name = name,
            Email = email,
            RollNo = rollNo,
            Batch = batch,
            Role = role,
            IsActive = true
        };

        user.PasswordHash = hasher.HashPassword(
            user,
            DefaultPassword);

        db.Users.Add(user);

        await db.SaveChangesAsync(ct);

        return user;
    }

    private static byte[] CreateSamplePdf(string title)
    {
        var content = $"""
            %PDF-1.4
            % Development sample document
            1 0 obj
            << /Type /Catalog /Pages 2 0 R >>
            endobj
            2 0 obj
            << /Type /Pages /Kids [] /Count 0 >>
            endobj
            % {title}
            %%EOF
            """;

        return Encoding.ASCII.GetBytes(content);
    }
}
