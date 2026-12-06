using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Votes;

[ApiController]
[Route("api/v1")]
[Authorize]
public sealed class VotesController(VoteService votes) : ControllerBase
{
    private readonly VoteService _votes = votes;

    // Endpoints to implement (SRS section 6):
    // TODO PUT    resources/{id:guid}/vote — VOTE-01: upvote toggle.
    // TODO GET    courses/{id:guid}/popular — VOTE-02: the course's most popular resources (cached).
}
