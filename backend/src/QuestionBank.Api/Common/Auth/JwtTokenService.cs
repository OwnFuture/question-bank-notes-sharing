using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Common.Auth;

public sealed class JwtTokenService(IOptions<JwtOptions> options, IClock clock) : ITokenService
{
    private readonly JwtOptions _options = options.Value;
    private readonly IClock _clock = clock;

    public (string Token, DateTime ExpiresAt) CreateToken(User user)
    {
        var now = _clock.UtcNow;
        var expiresAt = now.AddHours(_options.ExpiryHours);

        // JWT-র ভেতরের তথ্য (claims)। Role-এ "Student"/"Moderator"/"Admin" যায়,
        // যা Roles.cs-এর string-এর সাথে মেলে (AUTH-01)।
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler().WriteToken(jwt);
        return (token, expiresAt);
    }
}
