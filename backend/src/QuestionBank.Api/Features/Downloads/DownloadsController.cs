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

    // Endpoints to implement (SRS section 6):
    // TODO GET    {id:guid}/download — DL-01: stream the file with its original name (login required, BR-02).
}
