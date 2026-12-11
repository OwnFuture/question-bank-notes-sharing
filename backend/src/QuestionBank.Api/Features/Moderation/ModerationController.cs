using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;
using QuestionBank.Api.Common.Paging;

namespace QuestionBank.Api.Features.Moderation;

[ApiController]
[Route("api/v1/moderation")]
[Authorize(Roles = $"{Roles.Moderator},{Roles.Admin}")]
public sealed class ModerationController(IModerationService moderation) : ControllerBase
{
    private readonly IModerationService _moderation = moderation;

    /// <summary>
    /// MOD-01: নিজের দায়িত্বের কোর্সের Pending queue, পুরনোটা আগে।
    /// Admin সব কোর্সের Pending queue দেখতে পারবে।
    /// </summary>
    [HttpGet("queue")]
    [ProducesResponseType(typeof(PagedResult<QueueItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<QueueItemDto>>> GetQueue(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _moderation.GetQueueAsync(
            User.GetUserId(),
            User.IsAdmin(),
            page,
            pageSize,
            ct);

        return Ok(result);
    }

    /// <summary>
    /// MOD-02: Pending কনটেন্ট অনুমোদন।
    /// একই request-এ notification তৈরি হবে।
    /// </summary>
    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType(typeof(ReviewResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReviewResultDto>> Approve(
        Guid id,
        CancellationToken ct)
    {
        var result = await _moderation.ApproveAsync(
            id,
            User.GetUserId(),
            User.IsAdmin(),
            ct);

        return Ok(result);
    }

    /// <summary>
    /// MOD-02: কারণসহ Pending কনটেন্ট বাতিল।
    /// </summary>
    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(typeof(ReviewResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReviewResultDto>> Reject(
        Guid id,
        [FromBody] RejectRequest request,
        CancellationToken ct)
    {
        var result = await _moderation.RejectAsync(
            id,
            request.Reason,
            User.GetUserId(),
            User.IsAdmin(),
            ct);

        return Ok(result);
    }

    /// <summary>
    /// MOD-03: কনটেন্টের তথ্য সংশোধন।
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ReviewResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReviewResultDto>> Update(
        Guid id,
        [FromBody] UpdateResourceRequest request,
        CancellationToken ct)
    {
        var result = await _moderation.UpdateAsync(
            id,
            request,
            User.GetUserId(),
            User.IsAdmin(),
            ct);

        return Ok(result);
    }
}
