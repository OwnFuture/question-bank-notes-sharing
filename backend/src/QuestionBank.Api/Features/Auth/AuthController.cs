using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QuestionBank.Api.Features.Auth;

[ApiController]
[Route("api/v1/auth")]
[AllowAnonymous]
public sealed class AuthController(AuthService auth) : ControllerBase
{
    private readonly AuthService _auth = auth;

    // Endpoints to implement (SRS section 6):
    // TODO POST   register — AUTH-02: register as a student.
    // TODO POST   login — AUTH-01: login with email or roll number.
}
