using AutoMapper;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Features.Auth;

public sealed class AuthMapping : Profile
{
    public AuthMapping()
    {
        // User entity -> frontend-কে ফেরত দেওয়া তথ্য (PasswordHash যায় না)
        CreateMap<User, AuthUserDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));
    }
}
