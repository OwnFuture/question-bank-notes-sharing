using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Moderation;

[ApiController]
[Route("api/v1/moderation")]
[Authorize(Roles = $"{Roles.Moderator},{Roles.Admin}")]
public sealed class ModerationController(IModerationService moderation) : ControllerBase
{
    private readonly IModerationService _moderation = moderation;

    // Endpoints to implement (SRS section 6):
    // TODO GET    queue — MOD-01: my pending queue, oldest first.
    // TODO POST   {id:guid}/approve — MOD-02: approve.
    // TODO POST   {id:guid}/reject — MOD-02: reject with a reason.
    // TODO PUT    {id:guid} — MOD-03: correct the details.
}
