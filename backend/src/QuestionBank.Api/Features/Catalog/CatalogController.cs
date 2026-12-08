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

    /// <summary>CAT-02: সব সেমিস্টার ও কোর্স (Redis cache থেকে)।</summary>
    [HttpGet("catalog")]
    [ProducesResponseType(typeof(List<SemesterNodeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SemesterNodeDto>>> GetCatalog(CancellationToken ct)
        => Ok(await _catalog.GetCatalogAsync(ct));

    /// <summary>কোর্স পাতার header: সংখ্যা ও আমি follow করি কিনা।</summary>
    [HttpGet("courses/{id:guid}")]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDetailDto>> GetCourse(Guid id, CancellationToken ct)
        => Ok(await _catalog.GetCourseAsync(id, User.GetUserId(), ct));

    /// <summary>CAT-01: নতুন কোর্স যোগ।</summary>
    [HttpPost("admin/courses")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(CourseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CourseDto>> CreateCourse(CreateCourseRequest request, CancellationToken ct)
    {
        var course = await _catalog.CreateCourseAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, course);
    }

    /// <summary>CAT-01: কোর্স edit।</summary>
    [HttpPut("admin/courses/{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(CourseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CourseDto>> UpdateCourse(Guid id, UpdateCourseRequest request, CancellationToken ct)
        => Ok(await _catalog.UpdateCourseAsync(id, request, ct));

    /// <summary>CAT-01: নতুন সেমিস্টার যোগ।</summary>
    [HttpPost("admin/semesters")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(SemesterDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SemesterDto>> CreateSemester(CreateSemesterRequest request, CancellationToken ct)
    {
        var semester = await _catalog.CreateSemesterAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, semester);
    }

    /// <summary>CAT-01: সেমিস্টার edit।</summary>
    [HttpPut("admin/semesters/{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(SemesterDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SemesterDto>> UpdateSemester(Guid id, UpdateSemesterRequest request, CancellationToken ct)
        => Ok(await _catalog.UpdateSemesterAsync(id, request, ct));
}
