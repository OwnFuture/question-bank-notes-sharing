using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Follows;

[ApiController]
[Route("api/v1/courses")]
[Authorize]
public sealed class FollowsController(FollowService follows) : ControllerBase
{
    private readonly FollowService _follows = follows;

    // Endpoints to implement (SRS section 6):
    // TODO PUT    {id:guid}/follow — FOL-01: follow a course.
    // TODO DELETE {id:guid}/follow — FOL-01: unfollow.
    // TODO GET    followed — FOL-01: courses I follow.
    // TODO GET    followed/feed — Home: newest approved resources from my courses.
}
