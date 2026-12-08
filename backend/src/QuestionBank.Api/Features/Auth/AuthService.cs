using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestionBank.Api.Common.Auth;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Infrastructure.Persistence;

namespace QuestionBank.Api.Features.Auth;

public sealed class AuthService(
    AppDbContext db,
    IPasswordHasher<User> hasher,
    ITokenService tokens,
    IMapper mapper)
{
    private readonly AppDbContext _db = db;
    private readonly IPasswordHasher<User> _hasher = hasher;
    private readonly ITokenService _tokens = tokens;
    private readonly IMapper _mapper = mapper;

    /// <summary>AUTH-02: নতুন শিক্ষার্থীর নিবন্ধন। সবসময় Student role।</summary>
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        // ইমেইল সবসময় lower-case রাখা হয়, যাতে "A@x.com" আর "a@x.com" এক হয়
        var email = request.Email.Trim().ToLowerInvariant();
        var rollNo = request.RollNo.Trim();

        if (await _db.Users.AnyAsync(u => u.Email == email, ct))
            throw new ConflictException("এই ইমেইল দিয়ে আগেই নিবন্ধন করা হয়েছে।");

        if (await _db.Users.AnyAsync(u => u.RollNo == rollNo, ct))
            throw new ConflictException("এই রোল নম্বর দিয়ে আগেই নিবন্ধন করা হয়েছে।");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            RollNo = rollNo,
            Batch = request.Batch.Trim(),
            Role = UserRole.Student,
            IsActive = true
        };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // একই মুহূর্তে দুজন একই ইমেইল/রোল দিলে unique index আটকায়
            throw new ConflictException("এই ইমেইল বা রোল নম্বর দিয়ে আগেই নিবন্ধন করা হয়েছে।");
        }

        return BuildResponse(user);
    }

    /// <summary>AUTH-01: ইমেইল অথবা রোল নম্বর আর পাসওয়ার্ড দিয়ে লগইন।</summary>
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var identifier = request.Identifier.Trim();
        var emailKey = identifier.ToLowerInvariant();

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == emailKey || u.RollNo == identifier, ct);

        // user না পেলে আর পাসওয়ার্ড ভুল হলে একই বার্তা, যাতে কেউ বুঝতে না পারে কোনটা ভুল
        const string invalid = "ইমেইল/রোল নম্বর অথবা পাসওয়ার্ড ভুল।";
        if (user is null)
            throw new UnauthorizedException(invalid);

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException(invalid);

        if (!user.IsActive)
            throw new ForbiddenException("আপনার অ্যাকাউন্ট বন্ধ আছে।");

        return BuildResponse(user);
    }

    private AuthResponse BuildResponse(User user)
    {
        var (token, expiresAt) = _tokens.CreateToken(user);
        return new AuthResponse(token, expiresAt, _mapper.Map<AuthUserDto>(user));
    }
}
