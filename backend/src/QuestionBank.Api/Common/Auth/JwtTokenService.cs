using Microsoft.Extensions.Options;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Common.Auth;

public sealed class JwtTokenService(IOptions<JwtOptions> options, IClock clock) : ITokenService
{
    private readonly JwtOptions _options = options.Value;
    private readonly IClock _clock = clock;

    public (string Token, DateTime ExpiresAt) CreateToken(User user)
    {
        // TODO (AUTH-01): HMAC-SHA256 JWT with claims NameIdentifier, Name, Email and Role.
        throw new NotImplementedException();
    }
}
