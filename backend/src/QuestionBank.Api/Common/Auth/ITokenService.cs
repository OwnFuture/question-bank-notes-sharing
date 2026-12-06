using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Common.Auth;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}
