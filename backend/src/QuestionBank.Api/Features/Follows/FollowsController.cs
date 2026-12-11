using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;
using QuestionBank.Api.Common.Paging;

namespace QuestionBank.Api.Features.Follows;

[ApiController]
[Route("api/v1/courses")]
[Authorize(Roles = Roles.Student)]
public sealed class FollowsController(FollowService follows) : ControllerBase
{
    private readonly FollowService _follows = follows;

    /// <summary>
    /// FOL-01: একটি course follow করা।
    /// PUT /api/v1/courses/{id}/follow
    /// </summary>
    [HttpPut("{id:guid}/follow")]
    public async Task<IActionResult> Follow(
        Guid id,
        CancellationToken ct)
    {
        await _follows.FollowAsync(
            id,
            User.GetUserId(),
            ct);

        return NoContent();
    }

    /// <summary>
    /// FOL-01: একটি course unfollow করা।
    /// DELETE /api/v1/courses/{id}/follow
    /// </summary>
    [HttpDelete("{id:guid}/follow")]
    public async Task<IActionResult> Unfollow(
        Guid id,
        CancellationToken ct)
    {
        await _follows.UnfollowAsync(
            id,
            User.GetUserId(),
            ct);

        return NoContent();
    }

    /// <summary>
    /// FOL-01: বর্তমান Student-এর followed courses।
    /// GET /api/v1/courses/followed
    /// </summary>
    [HttpGet("followed")]
    public async Task<IActionResult> GetFollowed(
        CancellationToken ct)
    {
        var result = await _follows.GetFollowedAsync(
            User.GetUserId(),
            ct);

        return Ok(result);
    }

    /// <summary>
    /// FOL-01: Follow করা courses-এর newest approved resources।
    /// GET /api/v1/courses/followed/feed
    /// </summary>
    [HttpGet("followed/feed")]
    public async Task<IActionResult> GetFeed(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _follows.GetFeedAsync(
            User.GetUserId(),
            page,
            pageSize,
            ct);

        return Ok(result);
    }
}
