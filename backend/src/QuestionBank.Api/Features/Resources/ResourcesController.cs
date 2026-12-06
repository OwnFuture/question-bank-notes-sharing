using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Resources;

[ApiController]
[Route("api/v1/resources")]
[Authorize]
public sealed class ResourcesController(ResourceService resources) : ControllerBase
{
    private readonly ResourceService _resources = resources;

    // Endpoints to implement (SRS section 6):
    // TODO POST   (root) — UP-01: upload a file with its details (multipart/form-data). Max 20 MB.
    // TODO GET    (root) — BRW-01 / BRW-02: browse and search approved resources.
    // TODO GET    mine — UP-04: my uploads and their status.
    // TODO GET    {id:guid} — BRW-03: details of one resource.
    // TODO DELETE {id:guid} — BR-11: delete (soft).
}
