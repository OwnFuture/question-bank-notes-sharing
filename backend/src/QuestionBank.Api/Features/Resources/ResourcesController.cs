using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;
using QuestionBank.Api.Common.Paging;

namespace QuestionBank.Api.Features.Resources;

[ApiController]
[Route("api/v1/resources")]
[Authorize]
public sealed class ResourcesController(ResourceService resources) : ControllerBase
{
    private readonly ResourceService _resources = resources;

    /// <summary>UP-01: ফাইলসহ আপলোড (multipart/form-data, সর্বোচ্চ ২০ MB)। অবস্থা সবসময় Pending।</summary>
    [HttpPost]
    [Authorize(Roles = Roles.AnyUser)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UploadResultDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UploadResultDto>> Upload([FromForm] UploadResourceRequest request, CancellationToken ct)
    {
        var result = await _resources.UploadAsync(request, User.GetUserId(), ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>UP-04: আমার আপলোড, অবস্থা ও বাতিলের কারণসহ।</summary>
    [HttpGet("mine")]
    [Authorize(Roles = Roles.AnyUser)]
    [ProducesResponseType(typeof(PagedResult<MyResourceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<MyResourceDto>>> GetMine(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _resources.GetMineAsync(User.GetUserId(), page, pageSize, ct));

    /// <summary>BR-11: নিজের Pending মুছে ফেলা, অথবা Moderator/Admin-এর soft delete।</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.AnyUser)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _resources.DeleteAsync(id, User.GetUserId(), User.IsAdmin(), User.IsInRole(Roles.Moderator), ct);
        return NoContent();
    }

    // বাকি দুটো পরের ধাপে:
    // TODO GET (root)   — BRW-01 / BRW-02: ব্রাউজ ও search
    // TODO GET {id:guid} — BRW-03: বিস্তারিত
}
