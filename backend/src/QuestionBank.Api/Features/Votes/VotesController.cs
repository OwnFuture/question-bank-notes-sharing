using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;
using QuestionBank.Api.Common.Paging;

namespace QuestionBank.Api.Features.Votes;

[ApiController]
[Route("api/v1")]
[Authorize]
public sealed class VotesController(VoteService votes) : ControllerBase
{
    private readonly VoteService _votes = votes;

    /// <summary>
    /// VOTE-01, BR-07: Student-এর upvote toggle।
    /// </summary>
    [HttpPut("resources/{id:guid}/vote")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(VoteToggleResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VoteToggleResultDto>> ToggleVote(
        Guid id,
        CancellationToken ct)
    {
        var result = await _votes.ToggleVoteAsync(
            id,
            User.GetUserId(),
            ct);

        return Ok(result);
    }

    /// <summary>
    /// VOTE-02, BR-09: Course-এর জনপ্রিয় resources।
    /// </summary>
    [HttpGet("courses/{id:guid}/popular")]
    [Authorize(Roles = Roles.AnyUser)]
    [ProducesResponseType(
        typeof(PagedResult<PopularResourceDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<PopularResourceDto>>> GetPopular(
        Guid id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _votes.GetPopularAsync(
            id,
            page,
            pageSize,
            ct);

        return Ok(result);
    }
}
