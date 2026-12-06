using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Catalog;

[ApiController]
[Route("api/v1")]
[Authorize]
public sealed class CatalogController(CatalogService catalog) : ControllerBase
{
    private readonly CatalogService _catalog = catalog;

    // Endpoints to implement (SRS section 6):
    // TODO GET    catalog — CAT-02: all semesters and courses (cached).
    // TODO GET    courses/{id:guid} — Course page header: counts and whether I follow it.
    // TODO POST   admin/courses — CAT-01: add a course.
    // TODO PUT    admin/courses/{id:guid} — CAT-01: edit a course.
    // TODO POST   admin/semesters — CAT-01: add a semester.
    // TODO PUT    admin/semesters/{id:guid} — CAT-01: edit a semester.
}
