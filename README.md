# Question Bank & Notes Sharing — Starter

**টিম:** MD. Faim Faisal (2043) · MD. Sanzid Mostofa (2056)
**SRS:** `Question_Bank_Notes_Sharing_SRS_v1.1.pdf` — সব requirement, নিয়ম আর মূল্যায়ন সেখানে লেখা।

এই প্রজেক্টে সব ফাইল, ফোল্ডার আর configuration তৈরি করা আছে। তোমাদের কাজ ভেতরের logic লেখা।

## চালানো

```bash
docker compose up -d                                       # Postgres :55432 + Redis :56379
cd backend && dotnet run --project src/QuestionBank.Api    # http://localhost:5090/swagger
cd frontend && npm install && npm start                    # http://localhost:4300
```

## কাঠামো: feature-based (vertical slice)

প্রতিটা ফিচারের সবকিছু এক ফোল্ডারে: `Features/<Feature>/` এ Controller, Service, DTOs, Validators।
Angular-এও একই ভাবে: `features/<feature>/` এ page, service, model আর নিজের `*.routes.ts`।

| Faim | Sanzid |
|---|---|
| `Features/Auth`, `Features/Catalog`, `Features/Resources` | `Features/Moderation`, `Features/Admin`, `Features/Downloads`, `Features/Votes`, `Features/Follows`, `Features/Notifications` |

দুজনের সংযোগস্থল: `Features/Moderation/IModerationService.cs` — দিন ২-এর মধ্যে method-গুলো ঠিক করো।

## যা তৈরি আছে

- `Program.cs`: DI, EF Core + PostgreSQL, JWT validation, CORS, Swagger, FluentValidation, AutoMapper, ProblemDetails, Redis, ২০ MB upload limit
- `Common/`: error → ProblemDetails, `ValidationFilter`, `Roles`, `User.GetUserId()`, `IClock`, `PagedResult`, `BaseEntity`
- `Infrastructure/`: `ICacheService` + `CacheKeys`, `IFileStorage` + `StorageOptions`
- Angular: routing, layout/menu, Material, PWA, `shared/` (labels, error message, blob download)

## যা তোমাদের লিখতে হবে (`TODO` খুঁজলেই পাবে)

Entity property ও join entity (Vote, DownloadLog, CourseFollow, ModeratorCourse, ResourceTag), EF configuration ও migration, প্রতিটা ফিচারের service/DTO/validator/controller, `FileSignature`, `LocalFileStorage`, `RedisCacheService`, `JwtTokenService`, seeder, টেস্ট, আর Angular-এর page, service, model, guard, interceptor।

## কাজের নিয়ম

- `main`-এ সরাসরি push নয়; branch: `feature/UP-02-file-signature`
- PR আর commit-এ requirement ID লেখো
- প্রতিটা PR অন্যজন review করবে
