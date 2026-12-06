using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Common.Auth;

namespace QuestionBank.Api.Features.Admin;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = Roles.Admin)]
public sealed class AdminController(AdminService admin) : ControllerBase
{
    private readonly AdminService _admin = admin;

    // Endpoints to implement (SRS section 6):
    // TODO GET    users — User search (to pick a moderator).
    // TODO GET    moderators — All moderators and their courses.
    // TODO PUT    moderators/{userId:guid}/courses — MOD-04: set which courses a moderator reviews.
}
