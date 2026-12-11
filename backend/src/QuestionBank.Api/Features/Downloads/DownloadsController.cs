using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Downloads;

[ApiController]
[Route("api/v1/resources")]
[Authorize]
public sealed class DownloadsController(DownloadService downloads) : ControllerBase
{
    private readonly DownloadService _downloads = downloads;

    /// <summary>
    /// DL-01, BR-02, BR-08:
    /// Authenticated user-এর জন্য original filename সহ resource download।
    /// একই user একই দিনে একই resource download করলে count একবারই হবে।
    /// </summary>
    [HttpGet("{id:guid}/download")]
    [Authorize(Roles = Roles.AnyUser)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(
        Guid id,
        CancellationToken ct)
    {
        var result = await _downloads.DownloadAsync(
            id,
            User.GetUserId(),
            ct);

        return File(
            result.Content,
            result.ContentType,
            result.FileName);
    }
}
