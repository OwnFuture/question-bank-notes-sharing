using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;
using QuestionBank.Api.Common.Paging;

namespace QuestionBank.Api.Features.Admin;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = Roles.Admin)]
public sealed class AdminController(AdminService admin) : ControllerBase
{
    private readonly AdminService _admin = admin;

    /// <summary>
    /// Admin-এর জন্য user search।
    /// </summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(PagedResult<AdminUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<AdminUserDto>>> SearchUsers(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _admin.SearchUsersAsync(
            q,
            page,
            pageSize,
            ct);

        return Ok(result);
    }

    /// <summary>
    /// সব Moderator এবং তাদের assigned courses।
    /// </summary>
    [HttpGet("moderators")]
    [ProducesResponseType(typeof(IReadOnlyList<ModeratorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ModeratorDto>>> GetModerators(
        CancellationToken ct = default)
    {
        var result = await _admin.GetModeratorsAsync(ct);

        return Ok(result);
    }

    /// <summary>
    /// একটি Moderator-এর সম্পূর্ণ course assignment update।
    /// </summary>
    [HttpPut("moderators/{userId:guid}/courses")]
    [ProducesResponseType(typeof(ModeratorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModeratorDto>> SetModeratorCourses(
        Guid userId,
        [FromBody] SetModeratorCoursesRequest request,
        CancellationToken ct = default)
    {
        var result = await _admin.SetModeratorCoursesAsync(
            userId,
            request,
            ct);

        return Ok(result);
    }
}
